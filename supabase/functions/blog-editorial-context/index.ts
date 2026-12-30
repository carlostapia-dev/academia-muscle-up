import { createClient } from "https://esm.sh/@supabase/supabase-js@2";

function jsonResponse(body: unknown, status = 200): Response {
    return new Response(JSON.stringify(body), {
        status,
        headers: { "Content-Type": "application/json" },
    });
}

Deno.serve(async (request: Request) => {
    if (request.method !== "POST") {
        return jsonResponse({ error: "Método no permitido." }, 405);
    }

    const expectedSecret = Deno.env.get("BLOG_WEBHOOK_SECRET");
    if (!expectedSecret || request.headers.get("x-blog-webhook-secret") !== expectedSecret) {
        return jsonResponse({ error: "No autorizado." }, 401);
    }

    const supabaseUrl = Deno.env.get("SUPABASE_URL");
    const supabaseKey = Deno.env.get("BLOG_WEBHOOK_SUPABASE_KEY") || Deno.env.get("blogwebhook");
    if (!supabaseUrl || !supabaseKey) {
        console.error("Editorial context Supabase environment is incomplete.");
        return jsonResponse({ error: "El servicio editorial no está configurado." }, 500);
    }

    const supabase = createClient(supabaseUrl, supabaseKey, {
        auth: { persistSession: false, autoRefreshToken: false },
    });
    const { data, error } = await supabase
        .from("blog_editorial_feedback")
        .select("feedback, created_at")
        .order("created_at", { ascending: false })
        .limit(20);

    if (error) {
        console.error("Editorial context query failed:", error.code || "unknown");
        return jsonResponse({ error: "No se pudo cargar el contexto editorial." }, 500);
    }

    return jsonResponse({
        feedback: data.map((item) => item.feedback),
        guidelines: [
            "Usar español claro y práctico, con recomendaciones prudentes y aplicables.",
            "Priorizar fuentes primarias, revisiones sistemáticas y organizaciones reconocidas.",
            "No inventar estudios, resultados, citas ni enlaces; cada fuente debe respaldar una afirmación concreta.",
            "No diagnosticar lesiones ni presentar consejos de entrenamiento como tratamiento médico.",
        ],
    });
});
