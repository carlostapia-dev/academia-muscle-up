create table if not exists public.profiles (
    user_id uuid primary key references auth.users (id) on delete cascade,
    email text not null,
    display_name text not null default '',
    primary_goal text check (primary_goal in ('skills', 'strength', 'fitness')),
    experience_level text check (experience_level in ('beginner', 'intermediate', 'advanced')),
    sessions_per_week smallint not null default 3 check (sessions_per_week between 1 and 7),
    equipment jsonb not null default '[]'::jsonb check (jsonb_typeof(equipment) = 'array'),
    marketing_opt_in boolean not null default false,
    accepted_terms boolean not null default false,
    consent_at timestamptz,
    generated_plan jsonb not null default '{}'::jsonb,
    lead_stage text not null default 'registered'
        check (lead_stage in ('registered', 'profile_completed', 'active')),
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now()
);

create table if not exists public.progress_entries (
    id uuid primary key default gen_random_uuid(),
    user_id uuid not null references auth.users (id) on delete cascade,
    skill text not null check (char_length(skill) between 2 and 80),
    measurement_type text not null check (measurement_type in ('repetitions', 'seconds', 'kilograms')),
    value numeric(8, 2) not null check (value > 0),
    unit text not null check (char_length(unit) between 1 and 20),
    notes text not null default '' check (char_length(notes) <= 500),
    created_at timestamptz not null default now()
);

create index if not exists progress_entries_user_created_idx
    on public.progress_entries (user_id, created_at desc);

alter table public.profiles enable row level security;
alter table public.progress_entries enable row level security;

revoke all on public.profiles from anon, authenticated;
grant select on public.profiles to authenticated;
grant update (
    display_name, primary_goal, experience_level, sessions_per_week,
    equipment, marketing_opt_in, accepted_terms, consent_at, generated_plan, updated_at
) on public.profiles to authenticated;

revoke all on public.progress_entries from anon, authenticated;
grant select, insert on public.progress_entries to authenticated;

drop policy if exists "Users read their own profile" on public.profiles;
create policy "Users read their own profile"
    on public.profiles for select to authenticated
    using ((select auth.uid()) = user_id);

drop policy if exists "Users insert their own profile" on public.profiles;
create policy "Users insert their own profile"
    on public.profiles for insert to authenticated
    with check ((select auth.uid()) = user_id);

drop policy if exists "Users update their own profile" on public.profiles;
create policy "Users update their own profile"
    on public.profiles for update to authenticated
    using ((select auth.uid()) = user_id)
    with check ((select auth.uid()) = user_id);

drop policy if exists "Users read their own progress" on public.progress_entries;
create policy "Users read their own progress"
    on public.progress_entries for select to authenticated
    using ((select auth.uid()) = user_id);

drop policy if exists "Users add their own progress" on public.progress_entries;
create policy "Users add their own progress"
    on public.progress_entries for insert to authenticated
    with check ((select auth.uid()) = user_id);

create or replace function public.handle_new_calisthenia_user()
returns trigger
language plpgsql
security definer
set search_path = public, pg_temp
as $$
declare
    metadata jsonb := coalesce(new.raw_user_meta_data, '{}'::jsonb);
    raw_sessions text := coalesce(new.raw_user_meta_data ->> 'sessionsPerWeek', '');
    goal text := new.raw_user_meta_data ->> 'primaryGoal';
    level text := new.raw_user_meta_data ->> 'experienceLevel';
begin
    insert into public.profiles (
        user_id, email, display_name, primary_goal, experience_level,
        sessions_per_week, equipment, marketing_opt_in, accepted_terms,
        consent_at, generated_plan
    )
    values (
        new.id,
        coalesce(new.email, ''),
        left(coalesce(metadata ->> 'displayName', ''), 100),
        case when goal in ('skills', 'strength', 'fitness') then goal else null end,
        case when level in ('beginner', 'intermediate', 'advanced') then level else null end,
        case when raw_sessions ~ '^[1-7]$' then raw_sessions::smallint else 3 end,
        case when jsonb_typeof(metadata -> 'equipment') = 'array' then metadata -> 'equipment' else '[]'::jsonb end,
        metadata ->> 'marketingOptIn' = 'true',
        metadata ->> 'acceptedTerms' = 'true',
        case when metadata ->> 'acceptedTerms' = 'true' then now() else null end,
        case when jsonb_typeof(metadata -> 'generatedPlan') = 'object' then metadata -> 'generatedPlan' else '{}'::jsonb end
    )
    on conflict (user_id) do nothing;
    return new;
end;
$$;

drop trigger if exists on_auth_user_created_calisthenia on auth.users;
create trigger on_auth_user_created_calisthenia
    after insert on auth.users
    for each row execute function public.handle_new_calisthenia_user();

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
        ) then 'active'
        when p.primary_goal is not null and p.accepted_terms then 'profile_completed'
        else 'registered'
    end
    where p.user_id = affected_user;
    return null;
end;
$$;

drop trigger if exists refresh_lead_stage_after_profile_update on public.profiles;
create trigger refresh_lead_stage_after_profile_update
    after update of primary_goal, experience_level, sessions_per_week, accepted_terms
    on public.profiles
    for each row execute function public.refresh_calisthenia_lead_stage();

drop trigger if exists refresh_lead_stage_after_progress on public.progress_entries;
create trigger refresh_lead_stage_after_progress
    after insert on public.progress_entries
    for each row execute function public.refresh_calisthenia_lead_stage();

create or replace view public.calisthenia_funnel_summary as
select
    lead_stage,
    count(*) as profiles,
    count(*) filter (where marketing_opt_in) as opted_in_profiles
from public.profiles
group by lead_stage;

revoke all on public.calisthenia_funnel_summary from anon, authenticated;
