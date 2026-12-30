import { createClient } from "https://esm.sh/@supabase/supabase-js@2";

const corsHeaders = {
    "Access-Control-Allow-Origin": "*",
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
        payload = JSON.parse(body);
        if (!payload || typeof payload !== "object" || Array.isArray(payload)) {
            return jsonResponse({ error: "El cuerpo debe ser un objeto JSON." }, 400);
        }
    } catch {
        return jsonResponse({ error: "JSON inválido." }, 400);
    }

    const allowedKeys = new Set(["slug", "title", "category", "summary", "action", "sections"]);
    if (Object.keys(payload).some((key) => !allowedKeys.has(key))) {
        return jsonResponse({ error: "El artículo contiene campos no permitidos." }, 400);
    }

    let slug: string;
    let title: string;
    let category: string;
    let summary: string;
    let action: string;
    let sections: Array<{ title: string; content: string }>;

    try {
        slug = readString(payload.slug, "slug", 3, 120).toLowerCase();
        if (!/^[a-z0-9]+(?:-[a-z0-9]+)*$/.test(slug)) {
            throw new Error("slug solo puede contener minúsculas, números y guiones.");
        }
        title = readString(payload.title, "title", 5, 160);
        category = readString(payload.category, "category", 2, 80);
        summary = readString(payload.summary, "summary", 20, 500);
        action = readString(payload.action, "action", 10, 500);

        if (!Array.isArray(payload.sections) || payload.sections.length < 2 || payload.sections.length > 8) {
            throw new Error("sections debe contener entre 2 y 8 secciones.");
        }

        sections = payload.sections.map((section, index) => {
            if (!section || typeof section !== "object" || Array.isArray(section)) {
                throw new Error(`La sección ${index + 1} no es válida.`);
            }
            const value = section as Record<string, unknown>;
            if (Object.keys(value).some((key) => key !== "title" && key !== "content")) {
                throw new Error(`La sección ${index + 1} contiene campos no permitidos.`);
            }
            return {
                title: readString(value.title, `título de sección ${index + 1}`, 3, 120),
                content: readString(value.content, `contenido de sección ${index + 1}`, 20, 3000),
            };
        });
    } catch (error) {
        const message = error instanceof Error ? error.message : "El artículo no es válido.";
        return jsonResponse({ error: message }, 400);
    }

    const supabaseUrl = Deno.env.get("SUPABASE_URL");
    const supabaseSecretKey = Deno.env.get("BLOG_WEBHOOK_SUPABASE_KEY");
    if (!supabaseUrl || !supabaseSecretKey) {
        console.error("Blog webhook Supabase environment is incomplete.");
        return jsonResponse({ error: "El servicio de publicación no está configurado." }, 500);
    }

    const supabase = createClient(supabaseUrl, supabaseSecretKey, {
        auth: { persistSession: false, autoRefreshToken: false },
    });
    const { data, error } = await supabase
        .from("blog_articles")
        .insert({ slug, title, category, summary, action, sections, status: "draft" })
        .select("id, slug, title, status, created_at")
        .single();

    if (error) {
        if (error.code === "23505") {
            return jsonResponse({ error: "Ya existe un artículo con ese slug." }, 409);
        }
        console.error("Blog webhook insert failed:", error.code || "unknown");
        return jsonResponse({ error: "No se pudo guardar el borrador." }, 500);
    }

    return jsonResponse({ article: data }, 201);
});
