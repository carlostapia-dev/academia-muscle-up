alter table public.blog_articles
    add column if not exists sources jsonb not null default '[]'::jsonb,
    add column if not exists slack_channel_id text,
    add column if not exists slack_message_ts text;

alter table public.blog_articles
    drop constraint if exists blog_articles_sources_check;

alter table public.blog_articles
    add constraint blog_articles_sources_check
    check (
        case
            when jsonb_typeof(sources) = 'array'
                then jsonb_array_length(sources) between 0 and 8
            else false
        end
    );

grant update on public.blog_articles to service_role;

create table if not exists public.blog_editorial_feedback (
    id uuid primary key default gen_random_uuid(),
    article_id uuid not null references public.blog_articles(id) on delete cascade,
    feedback text not null check (char_length(feedback) between 5 and 2000),
    created_at timestamptz not null default now()
);

create index if not exists blog_editorial_feedback_created_at_idx
    on public.blog_editorial_feedback (created_at desc);

alter table public.blog_editorial_feedback enable row level security;
revoke all on public.blog_editorial_feedback from public, anon, authenticated;
grant all on public.blog_editorial_feedback to service_role;
