import { createClient } from "https://esm.sh/@supabase/supabase-js@2";
import {
    buildBlogReviewBlocks,
    type BlogArticleForSlack,
    type BlogSection,
    type BlogSource,
} from "../_shared/blog-slack.ts";

const corsHeaders = {
    "Access-Control-Allow-Headers": "content-type, x-blog-webhook-secret",
    "Access-Control-Allow-Methods": "POST, OPTIONS",
};

function jsonResponse(body: unknown, status = 200): Response {
    return new Response(JSON.stringify(body), {
        status,
        headers: { ...corsHeaders, "Content-Type": "application/json" },
    });
}

function readString(value: unknown, name: string, min: number, max: number): string {
    if (typeof value !== "string") {
        throw new Error(`${name} debe ser texto.`);
    }

    const result = value.trim();
    if (result.length < min || result.length > max) {
        throw new Error(`${name} debe tener entre ${min} y ${max} caracteres.`);
    }
    return result;
}

function validateSections(value: unknown): BlogSection[] {
    if (!Array.isArray(value) || value.length < 2 || value.length > 8) {
        throw new Error("sections debe contener entre 2 y 8 secciones.");
    }

    return value.map((section, index) => {
        if (!section || typeof section !== "object" || Array.isArray(section)) {
            throw new Error(`La sección ${index + 1} no es válida.`);
        }
        const record = section as Record<string, unknown>;
        if (Object.keys(record).some((key) => key !== "title" && key !== "content")) {
            throw new Error(`La sección ${index + 1} contiene campos no permitidos.`);
        }
        return {
            title: readString(record.title, `título de sección ${index + 1}`, 3, 120),
            content: readString(record.content, `contenido de sección ${index + 1}`, 20, 2500),
        };
    });
}

function validateSources(value: unknown): BlogSource[] {
    if (!Array.isArray(value) || value.length < 2 || value.length > 8) {
        throw new Error("sources debe contener entre 2 y 8 fuentes.");
    }

    return value.map((source, index) => {
        if (!source || typeof source !== "object" || Array.isArray(source)) {
            throw new Error(`La fuente ${index + 1} no es válida.`);
        }
        const record = source as Record<string, unknown>;
        const allowed = new Set(["title", "url", "publisher", "year", "claim"]);
        if (Object.keys(record).some((key) => !allowed.has(key))) {
            throw new Error(`La fuente ${index + 1} contiene campos no permitidos.`);
        }

        const url = readString(record.url, `URL de fuente ${index + 1}`, 12, 2000);
        const parsedUrl = new URL(url);
        if (
            parsedUrl.protocol !== "https:"
            || parsedUrl.username
            || parsedUrl.password
            || /[|<>]/.test(url)
        ) {
            throw new Error(`La fuente ${index + 1} debe usar HTTPS.`);
        }
        return {
            title: readString(record.title, `título de fuente ${index + 1}`, 3, 240),
            url: parsedUrl.toString(),
            publisher: readString(record.publisher, `editor de fuente ${index + 1}`, 2, 120),
            year: typeof record.year === "number"
                ? String(record.year)
                : record.year === null || record.year === undefined
                    ? ""
                    : typeof record.year === "string" && !record.year.trim()
                        ? ""
                        : readString(record.year, `año de fuente ${index + 1}`, 2, 20),
            claim: readString(record.claim, `afirmación respaldada por fuente ${index + 1}`, 10, 500),
        };
    });
}

async function postSlackDraft(
    token: string,
    channel: string,
    article: BlogArticleForSlack,
): Promise<{ channel: string; ts: string } | null> {
    const response = await fetch("https://slack.com/api/chat.postMessage", {
        method: "POST",
        headers: {
            Authorization: `Bearer ${token}`,
            "Content-Type": "application/json; charset=utf-8",
        },
        body: JSON.stringify({
            channel,
            text: `Nuevo borrador para revisar: ${article.title}`,
            blocks: buildBlogReviewBlocks(article),
            unfurl_links: false,
            unfurl_media: false,
        }),
    });
    const result = await response.json();
    if (!response.ok || result.ok !== true || typeof result.ts !== "string" || typeof result.channel !== "string") {
        console.error("Slack draft notification failed:", result.error || response.status);
        return null;
    }
    return { channel: result.channel, ts: result.ts };
}

Deno.serve(async (request: Request) => {
    if (request.method === "OPTIONS") {
        return new Response(null, { headers: corsHeaders });
    }
    if (request.method !== "POST") {
        return jsonResponse({ error: "Método no permitido." }, 405);
    }

    const expectedSecret = Deno.env.get("BLOG_WEBHOOK_SECRET");
    if (!expectedSecret || request.headers.get("x-blog-webhook-secret") !== expectedSecret) {
        return jsonResponse({ error: "No autorizado." }, 401);
    }
    if (!request.headers.get("content-type")?.toLowerCase().includes("application/json")) {
        return jsonResponse({ error: "Se requiere Content-Type application/json." }, 415);
    }

    let payload: Record<string, unknown>;
    try {
        const body = await request.text();
        if (new TextEncoder().encode(body).length > 32_768) {
            return jsonResponse({ error: "El artículo supera el tamaño permitido." }, 413);
        }
        const parsed: unknown = JSON.parse(body);
        if (!parsed || typeof parsed !== "object" || Array.isArray(parsed)) {
            return jsonResponse({ error: "El cuerpo debe ser un objeto JSON." }, 400);
        }
        payload = parsed as Record<string, unknown>;
    } catch {
        return jsonResponse({ error: "JSON inválido." }, 400);
    }

    const allowedKeys = new Set(["slug", "title", "category", "summary", "action", "sections", "sources"]);
    if (Object.keys(payload).some((key) => !allowedKeys.has(key))) {
        return jsonResponse({ error: "El artículo contiene campos no permitidos." }, 400);
    }

    let article: BlogArticleForSlack;
    try {
        const slug = readString(payload.slug, "slug", 3, 120).toLowerCase();
        if (!/^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(slug)) {
            throw new Error("slug solo puede contener minúsculas, números y guiones.");
        }
        article = {
            id: "",
            slug,
            title: readString(payload.title, "title", 5, 160),
            category: readString(payload.category, "category", 2, 80),
            summary: readString(payload.summary, "summary", 20, 500),
            action: readString(payload.action, "action", 10, 500),
            sections: validateSections(payload.sections),
            sources: validateSources(payload.sources),
        };
    } catch (error) {
        const message = error instanceof Error ? error.message : "El artículo no es válido.";
        return jsonResponse({ error: message }, 400);
    }

    const supabaseUrl = Deno.env.get("SUPABASE_URL");
    const supabaseKey = Deno.env.get("BLOG_WEBHOOK_SUPABASE_KEY") || Deno.env.get("blogwebhook");
    const slackToken = Deno.env.get("SLACK_BOT_TOKEN");
    const slackChannel = Deno.env.get("SLACK_CHANNEL_ID");
    if (!supabaseUrl || !supabaseKey || !slackToken || !slackChannel) {
        console.error("Blog pipeline environment is incomplete.");
        return jsonResponse({ error: "El flujo editorial no está configurado." }, 500);
    }

    const supabase = createClient(supabaseUrl, supabaseKey, {
        auth: { persistSession: false, autoRefreshToken: false },
    });
    const { data: existing, error: lookupError } = await supabase
        .from("blog_articles")
        .select("id, slug, title, category, summary, action, sections, sources, status, created_at, slack_message_ts")
        .eq("slug", article.slug)
        .maybeSingle();
    if (lookupError) {
        console.error("Blog pipeline lookup failed:", lookupError.code || "unknown");
        return jsonResponse({ error: "No se pudo consultar el artículo." }, 500);
    }
    if (existing?.status === "published") {
        return jsonResponse({ error: "Ese artículo ya fue publicado." }, 409);
    }

    let stored = existing;
    if (stored) {
        if (stored.slack_message_ts) {
            return jsonResponse({ article: stored, notified: true, alreadySent: true });
        }
        const { data, error } = await supabase
            .from("blog_articles")
            .update({
                title: article.title,
                category: article.category,
                summary: article.summary,
                action: article.action,
                sections: article.sections,
                sources: article.sources,
            })
            .eq("id", stored.id)
            .eq("status", "draft")
            .select("id, slug, title, category, summary, action, sections, sources, status, created_at, slack_message_ts")
            .single();
        if (error) {
            console.error("Blog pipeline draft update failed:", error.code || "unknown");
            return jsonResponse({ error: "No se pudo actualizar el borrador." }, 500);
        }
        stored = data;
    } else {
        const { data, error } = await supabase
            .from("blog_articles")
            .insert({
                slug: article.slug,
                title: article.title,
                category: article.category,
                summary: article.summary,
                action: article.action,
                sections: article.sections,
                sources: article.sources,
                status: "draft",
            })
            .select("id, slug, title, category, summary, action, sections, sources, status, created_at, slack_message_ts")
            .single();
        if (error) {
            if (error.code === "23505") {
                return jsonResponse({ error: "Ya existe un artículo con ese slug." }, 409);
            }
            console.error("Blog pipeline insert failed:", error.code || "unknown");
            return jsonResponse({ error: "No se pudo guardar el borrador." }, 500);
        }
        stored = data;
    }

    if (!stored) {
        console.error("Blog pipeline did not receive a stored draft.");
        return jsonResponse({ error: "No se pudo confirmar el borrador guardado." }, 500);
    }

    article.id = stored.id;
    const message = await postSlackDraft(slackToken, slackChannel, article);
    if (!message) {
        return jsonResponse(
            { error: "El borrador se guardó, pero no se pudo notificar a Slack. Reintenta el mismo borrador." },
            502,
        );
    }

    const { data: notifiedArticle, error: notificationError } = await supabase
        .from("blog_articles")
        .update({ slack_channel_id: message.channel, slack_message_ts: message.ts })
        .eq("id", stored.id)
        .eq("status", "draft")
        .select("id, slug, title, status, created_at")
        .single();
    if (notificationError) {
        console.error("Blog pipeline Slack tracking failed:", notificationError.code || "unknown");
        return jsonResponse({ error: "Slack recibió el borrador, pero no se pudo guardar el seguimiento." }, 500);
    }

    return jsonResponse({ article: notifiedArticle, notified: true }, 201);
});
