create table if not exists public.blog_articles (
    id uuid primary key default gen_random_uuid(),
    slug text not null unique
        check (slug ~ '^[a-z0-9]+(-[a-z0-9]+)*$' and char_length(slug) between 3 and 120),
    title text not null check (char_length(title) between 5 and 160),
    category text not null check (char_length(category) between 2 and 80),
    summary text not null check (char_length(summary) between 20 and 500),
    action text not null check (char_length(action) between 10 and 500),
    sections jsonb not null
        check (
            case
                when jsonb_typeof(sections) = 'array'
                    then jsonb_array_length(sections) between 2 and 8
                else false
            end
        ),
    status text not null default 'draft' check (status in ('draft', 'published')),
    published_at timestamptz,
    created_at timestamptz not null default now(),
    updated_at timestamptz not null default now(),
    check (
        (status = 'draft' and published_at is null)
        or (status = 'published' and published_at is not null)
    )
);

create index if not exists blog_articles_published_at_idx
    on public.blog_articles (published_at desc)
    where status = 'published';

alter table public.blog_articles enable row level security;
revoke all on public.blog_articles from public, anon, authenticated;
grant select on public.blog_articles to anon, authenticated;
grant select, insert on public.blog_articles to service_role;

drop policy if exists "Anyone reads published blog articles" on public.blog_articles;
create policy "Anyone reads published blog articles"
    on public.blog_articles for select to anon, authenticated
    using (status = 'published' and published_at <= now());

create or replace function public.set_blog_article_timestamps()
returns trigger
language plpgsql
set search_path = public, pg_temp
as $$
begin
    new.updated_at := now();
    if new.status = 'published' then
        new.published_at := coalesce(new.published_at, now());
    else
        new.published_at := null;
    end if;
    return new;
end;
$$;

drop trigger if exists set_blog_article_timestamps on public.blog_articles;
create trigger set_blog_article_timestamps
    before insert or update on public.blog_articles
    for each row execute function public.set_blog_article_timestamps();
