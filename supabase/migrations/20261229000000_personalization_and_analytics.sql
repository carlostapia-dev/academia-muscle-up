alter table public.profiles
    add column if not exists training_situation text not null default '',
    add column if not exists training_style text not null default '',
    add column if not exists training_barrier text not null default '',
    add column if not exists minutes_per_session smallint not null default 45,
    add column if not exists additional_context text not null default '',
    add column if not exists analytics_opt_in boolean not null default false,
    add column if not exists analytics_consent_at timestamptz;

alter table public.profiles
    drop constraint if exists profiles_primary_goal_check;

alter table public.profiles
    add constraint profiles_primary_goal_check
    check (primary_goal is null or primary_goal in ('skills', 'strength', 'fitness', 'mobility'));

alter table public.profiles
    drop constraint if exists profiles_training_situation_check,
    drop constraint if exists profiles_training_style_check,
    drop constraint if exists profiles_training_barrier_check,
    drop constraint if exists profiles_minutes_per_session_check,
    drop constraint if exists profiles_additional_context_check;

alter table public.profiles
    add constraint profiles_training_situation_check
        check (training_situation in ('', 'starting', 'irregular', 'plateau', 'advanced')),
    add constraint profiles_training_style_check
        check (training_style in ('', 'skills', 'technique', 'measurable', 'flexible')),
    add constraint profiles_training_barrier_check
        check (training_barrier in ('', 'time', 'plan', 'technique', 'consistency', 'equipment', 'recovery', 'none')),
    add constraint profiles_minutes_per_session_check
        check (minutes_per_session between 15 and 180),
    add constraint profiles_additional_context_check
        check (char_length(additional_context) <= 500);

grant update (
    display_name, primary_goal, experience_level, sessions_per_week,
    equipment, marketing_opt_in, accepted_terms, consent_at, generated_plan, updated_at,
    training_situation, training_style, training_barrier, minutes_per_session,
    additional_context, analytics_opt_in, analytics_consent_at
) on public.profiles to authenticated;

create or replace function public.handle_new_calisthenia_user()
returns trigger
language plpgsql
security definer
set search_path = public, pg_temp
as $$
declare
    metadata jsonb := coalesce(new.raw_user_meta_data, '{}'::jsonb);
    raw_sessions text := coalesce(new.raw_user_meta_data ->> 'sessionsPerWeek', '');
    raw_minutes text := coalesce(new.raw_user_meta_data ->> 'minutesPerSession', '');
    goal text := new.raw_user_meta_data ->> 'primaryGoal';
    level text := new.raw_user_meta_data ->> 'experienceLevel';
    situation text := new.raw_user_meta_data ->> 'trainingSituation';
    style text := new.raw_user_meta_data ->> 'trainingStyle';
    barrier text := new.raw_user_meta_data ->> 'trainingBarrier';
begin
    insert into public.profiles (
        user_id, email, display_name, primary_goal, experience_level,
        sessions_per_week, equipment, marketing_opt_in, accepted_terms,
        consent_at, generated_plan, training_situation, training_style,
        training_barrier, minutes_per_session, additional_context,
        analytics_opt_in, analytics_consent_at
    )
    values (
        new.id,
        coalesce(new.email, ''),
        left(coalesce(metadata ->> 'displayName', ''), 100),
        case when goal in ('skills', 'strength', 'fitness', 'mobility') then goal else null end,
        case when level in ('beginner', 'intermediate', 'advanced') then level else null end,
        case when raw_sessions ~ '^[1-7]$' then raw_sessions::smallint else 3 end,
        case when jsonb_typeof(metadata -> 'equipment') = 'array' then metadata -> 'equipment' else '[]'::jsonb end,
        metadata ->> 'marketingOptIn' = 'true',
        metadata ->> 'acceptedTerms' = 'true',
        case when metadata ->> 'acceptedTerms' = 'true' then now() else null end,
        case when jsonb_typeof(metadata -> 'generatedPlan') = 'object' then metadata -> 'generatedPlan' else '{}'::jsonb end,
        case when situation in ('starting', 'irregular', 'plateau', 'advanced') then situation else '' end,
        case when style in ('skills', 'technique', 'measurable', 'flexible') then style else '' end,
        case when barrier in ('time', 'plan', 'technique', 'consistency', 'equipment', 'recovery', 'none') then barrier else '' end,
        case when raw_minutes ~ '^(1[5-9]|[2-9][0-9]|1[0-7][0-9]|180)$' then raw_minutes::smallint else 45 end,
        left(coalesce(metadata ->> 'additionalContext', ''), 500),
        metadata ->> 'analyticsOptIn' = 'true',
        case when metadata ->> 'analyticsOptIn' = 'true' then now() else null end
    )
    on conflict (user_id) do nothing;
    return new;
end;
$$;

create table if not exists public.training_sessions (
    id uuid primary key default gen_random_uuid(),
    user_id uuid not null references auth.users (id) on delete cascade,
    routine_id text not null default '' check (char_length(routine_id) <= 100),
    routine_title text not null check (char_length(routine_title) between 1 and 120),
    completed_sets smallint not null check (completed_sets >= 1),
    total_sets smallint not null check (total_sets >= completed_sets),
    duration text not null default '' check (char_length(duration) <= 30),
    exercises jsonb not null default '[]'::jsonb check (jsonb_typeof(exercises) = 'array'),
    created_at timestamptz not null default now()
);

create index if not exists training_sessions_user_created_idx
    on public.training_sessions (user_id, created_at desc);

create or replace function public.refresh_calisthenia_lead_stage()
returns trigger
language plpgsql
security definer
set search_path = public, pg_temp
as $$
declare
    affected_user uuid := coalesce(new.user_id, old.user_id);
begin
    update public.profiles p
    set lead_stage = case
        when exists (
            select 1 from public.progress_entries e where e.user_id = affected_user
        ) or exists (
            select 1 from public.training_sessions s where s.user_id = affected_user
        ) then 'active'
        when p.primary_goal is not null and p.accepted_terms then 'profile_completed'
        else 'registered'
    end
    where p.user_id = affected_user;
    return null;
end;
$$;

drop trigger if exists refresh_lead_stage_after_training_session on public.training_sessions;
create trigger refresh_lead_stage_after_training_session
    after insert on public.training_sessions
    for each row execute function public.refresh_calisthenia_lead_stage();

drop trigger if exists refresh_lead_stage_after_training_session_delete on public.training_sessions;
create trigger refresh_lead_stage_after_training_session_delete
    after delete on public.training_sessions
    for each row execute function public.refresh_calisthenia_lead_stage();

alter table public.training_sessions enable row level security;
revoke all on public.training_sessions from anon, authenticated;
grant select, insert, delete on public.training_sessions to authenticated;

drop policy if exists "Users read their own training sessions" on public.training_sessions;
create policy "Users read their own training sessions"
    on public.training_sessions for select to authenticated
    using ((select auth.uid()) = user_id);

drop policy if exists "Users add their own training sessions" on public.training_sessions;
create policy "Users add their own training sessions"
    on public.training_sessions for insert to authenticated
    with check ((select auth.uid()) = user_id);

drop policy if exists "Users delete their own training sessions" on public.training_sessions;
create policy "Users delete their own training sessions"
    on public.training_sessions for delete to authenticated
    using ((select auth.uid()) = user_id);

create table if not exists public.user_routines (
    id uuid primary key default gen_random_uuid(),
    user_id uuid not null references auth.users (id) on delete cascade,
    routine_id text not null check (char_length(routine_id) between 1 and 100),
    routine_title text not null check (char_length(routine_title) between 1 and 120),
    routine_data jsonb not null check (jsonb_typeof(routine_data) = 'object'),
    created_at timestamptz not null default now(),
    unique (user_id, routine_id)
);

create index if not exists user_routines_user_created_idx
    on public.user_routines (user_id, created_at desc);

alter table public.user_routines enable row level security;
revoke all on public.user_routines from anon, authenticated;
grant select, insert, delete on public.user_routines to authenticated;

drop policy if exists "Users read their own routines" on public.user_routines;
create policy "Users read their own routines"
    on public.user_routines for select to authenticated
    using ((select auth.uid()) = user_id);

drop policy if exists "Users add their own routines" on public.user_routines;
create policy "Users add their own routines"
    on public.user_routines for insert to authenticated
    with check ((select auth.uid()) = user_id);

drop policy if exists "Users delete their own routines" on public.user_routines;
create policy "Users delete their own routines"
    on public.user_routines for delete to authenticated
    using ((select auth.uid()) = user_id);

create table if not exists public.user_app_state (
    user_id uuid not null references auth.users (id) on delete cascade,
    state_key text not null check (state_key ~ '^[a-z0-9._-]{1,60}$'),
    state_value jsonb not null check (jsonb_typeof(state_value) = 'object'),
    updated_at timestamptz not null default now(),
    primary key (user_id, state_key)
);

alter table public.user_app_state enable row level security;
revoke all on public.user_app_state from anon, authenticated;
grant select, insert, update, delete on public.user_app_state to authenticated;

drop policy if exists "Users read their own app state" on public.user_app_state;
create policy "Users read their own app state"
    on public.user_app_state for select to authenticated
    using ((select auth.uid()) = user_id);

drop policy if exists "Users add their own app state" on public.user_app_state;
create policy "Users add their own app state"
    on public.user_app_state for insert to authenticated
    with check ((select auth.uid()) = user_id);

drop policy if exists "Users update their own app state" on public.user_app_state;
create policy "Users update their own app state"
    on public.user_app_state for update to authenticated
    using ((select auth.uid()) = user_id)
    with check ((select auth.uid()) = user_id);

drop policy if exists "Users delete their own app state" on public.user_app_state;
create policy "Users delete their own app state"
    on public.user_app_state for delete to authenticated
    using ((select auth.uid()) = user_id);

create table if not exists public.interaction_events (
    id uuid primary key default gen_random_uuid(),
    user_id uuid not null references auth.users (id) on delete cascade,
    event_type text not null check (event_type in ('page_view', 'navigation_click', 'feature_click')),
    event_key text not null check (event_key in (
        'page.view',
        'nav.home', 'nav.rutinas', 'nav.biomecanica', 'nav.blog',
        'footer.rutinas', 'footer.biomecanica', 'footer.blog', 'footer.profile',
        'feature.article.open', 'feature.explore_menu', 'feature.exercises', 'feature.weekly_plan',
        'feature.progressions', 'feature.skills', 'feature.mobility',
        'feature.street_lifting', 'feature.assessment', 'feature.timer',
        'feature.recovery', 'account.profile', 'account.create', 'account.login',
        'account.submit', 'routine.catalog', 'routine.builder', 'routine.history',
        'routine.select', 'routine.save_session', 'routine.save_custom',
        'routine.clear_history', 'progressions.open'
    )),
    page_path text not null check (
        char_length(page_path) between 1 and 160
        and page_path ~ '^(/[a-z0-9-]+(/[0-9]+)*)?$'
    ),
    created_at timestamptz not null default now()
);

create index if not exists interaction_events_created_idx
    on public.interaction_events (created_at desc);
create index if not exists interaction_events_key_created_idx
    on public.interaction_events (event_key, created_at desc);

alter table public.interaction_events enable row level security;
revoke all on public.interaction_events from anon, authenticated;
grant insert, delete on public.interaction_events to authenticated;

drop policy if exists "Users add consented interaction events" on public.interaction_events;
create policy "Users add consented interaction events"
    on public.interaction_events for insert to authenticated
    with check (
        (select auth.uid()) = user_id
        and exists (
            select 1
            from public.profiles p
            where p.user_id = (select auth.uid())
              and p.analytics_opt_in
        )
    );

drop policy if exists "Users delete their own interaction events" on public.interaction_events;
create policy "Users delete their own interaction events"
    on public.interaction_events for delete to authenticated
    using ((select auth.uid()) = user_id);

create or replace view public.interaction_event_summary as
select
    date_trunc('week', e.created_at)::date as week_start,
    e.event_type,
    e.event_key,
    e.page_path,
    count(*) as event_count,
    count(distinct e.user_id) as users
from public.interaction_events e
join public.profiles p on p.user_id = e.user_id and p.analytics_opt_in
group by 1, 2, 3, 4
having count(distinct e.user_id) >= 5;

create or replace view public.personalization_answer_summary as
select 'situation'::text as question, training_situation as answer, count(*) as responses
from public.profiles
where analytics_opt_in and training_situation <> ''
group by training_situation
having count(*) >= 5
union all
select 'training_style', training_style, count(*)
from public.profiles
where analytics_opt_in and training_style <> ''
group by training_style
having count(*) >= 5
union all
select 'goal', primary_goal, count(*)
from public.profiles
where analytics_opt_in and primary_goal is not null
group by primary_goal
having count(*) >= 5
union all
select 'barrier', training_barrier, count(*)
from public.profiles
where analytics_opt_in and training_barrier <> ''
group by training_barrier
having count(*) >= 5
union all
select 'sessions_per_week', sessions_per_week::text, count(*)
from public.profiles
where analytics_opt_in
group by sessions_per_week
having count(*) >= 5
union all
select 'minutes_per_session', minutes_per_session::text, count(*)
from public.profiles
where analytics_opt_in
group by minutes_per_session
having count(*) >= 5;

create or replace view public.training_session_summary as
select
    date_trunc('week', s.created_at)::date as week_start,
    s.routine_id,
    count(*) as sessions,
    count(distinct s.user_id) as users,
    round(avg(s.completed_sets::numeric / s.total_sets), 2) as average_completion
from public.training_sessions s
join public.profiles p on p.user_id = s.user_id and p.analytics_opt_in
group by 1, 2
having count(distinct s.user_id) >= 5;

create or replace view public.user_routine_summary as
select
    'custom_routine'::text as routine_type,
    count(*) as routines,
    count(distinct r.user_id) as users
from public.user_routines r
join public.profiles p on p.user_id = r.user_id and p.analytics_opt_in
having count(distinct r.user_id) >= 5;

create or replace view public.calisthenia_funnel_summary as
select
    lead_stage,
    count(*) as profiles,
    count(*) filter (where marketing_opt_in) as opted_in_profiles
from public.profiles
group by lead_stage
having count(*) >= 5;

revoke all on public.interaction_event_summary from public, anon, authenticated;
revoke all on public.personalization_answer_summary from public, anon, authenticated;
revoke all on public.training_session_summary from public, anon, authenticated;
revoke all on public.user_routine_summary from public, anon, authenticated;
revoke all on public.calisthenia_funnel_summary from public, anon, authenticated;
grant select on public.interaction_event_summary to service_role;
grant select on public.personalization_answer_summary to service_role;
grant select on public.training_session_summary to service_role;
grant select on public.user_routine_summary to service_role;
grant select on public.calisthenia_funnel_summary to service_role;
