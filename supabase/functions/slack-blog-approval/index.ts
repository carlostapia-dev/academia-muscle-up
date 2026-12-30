import { createClient } from "https://esm.sh/@supabase/supabase-js@2";
import {
    buildBlogReviewBlocks,
    type BlogArticleForSlack,
    type BlogSection,
    type BlogSource,
} from "../_shared/blog-slack.ts";

interface SlackPayload {
    type?: string;
    user?: { id?: string };
    channel?: { id?: string };
    message?: { ts?: string; text?: string };
    trigger_id?: string;
    actions?: Array<{ action_id?: string; value?: string }>;
    view?: {
        callback_id?: string;
        private_metadata?: string;
        state?: {
            values?: Record<string, Record<string, { value?: string }>>;
        };
    };
}

interface StoredArticle extends BlogArticleForSlack {
    status: string;
    slack_channel_id: string | null;
    slack_message_ts: string | null;
}

function jsonResponse(body: unknown, status = 200): Response {
    return new Response(JSON.stringify(body), {
        status,
        headers: { "Content-Type": "application/json" },
    });
}

function hex(bytes: Uint8Array): string {
    return Array.from(bytes, (byte) => byte.toString(16).padStart(2, "0")).join("");
}

function constantTimeEqual(left: string, right: string): boolean {
    if (left.length !== right.length) {
        return false;
    }
    let difference = 0;
    for (let index = 0; index < left.length; index++) {
        difference |= left.charCodeAt(index) ^ right.charCodeAt(index);
    }
    return difference === 0;
}

async function isValidSlackRequest(request: Request, body: string, signingSecret: string): Promise<boolean> {
    const timestamp = request.headers.get("x-slack-request-timestamp") || "";
    const signature = request.headers.get("x-slack-signature") || "";
    const timestampNumber = Number(timestamp);
    if (!Number.isInteger(timestampNumber) || Math.abs(Date.now() / 1000 - timestampNumber) > 300) {
        return false;
    }

    const key = await crypto.subtle.importKey(
        "raw",
        new TextEncoder().encode(signingSecret),
        { name: "HMAC", hash: "SHA-256" },
        false,
        ["sign"],
    );
    const digest = new Uint8Array(
        await crypto.subtle.sign("HMAC", key, new TextEncoder().encode(`v0:${timestamp}:${body}`)),
    );
    return constantTimeEqual(signature, `v0=${hex(digest)}`);
}

function slackText(body: string): Response {
    return new Response(body, {
        headers: { "Content-Type": "text/plain; charset=utf-8" },
    });
}

async function callSlack(
    token: string,
    method: string,
    parameters: Record<string, unknown>,
): Promise<Record<string, unknown> | null> {
    const response = await fetch(`https://slack.com/api/${method}`, {
        method: "POST",
        headers: {
            Authorization: `Bearer ${token}`,
            "Content-Type": "application/json; charset=utf-8",
        },
        body: JSON.stringify(parameters),
    });
    const result = await response.json();
    if (!response.ok || result.ok !== true) {
        console.error(`Slack ${method} failed:`, result.error || response.status);
        return null;
    }
    return result;
}

function statusBlocks(article: StoredArticle, message: string, keepActions = false): Array<Record<string, unknown>> {
    return buildBlogReviewBlocks(article, message, keepActions);
}

Deno.serve(async (request: Request) => {
    if (request.method !== "POST") {
        return slackText("Method not allowed");
    }

    const signingSecret = Deno.env.get("SLACK_SIGNING_SECRET");
    if (!signingSecret) {
        console.error("Slack signing secret is missing.");
        return slackText("Integration not configured");
    }

    const body = await request.text();
    if (new TextEncoder().encode(body).length > 65_536) {
        return slackText("Payload too large");
    }
    if (!await isValidSlackRequest(request, body, signingSecret)) {
        return slackText("Invalid Slack signature");
    }

    let payload: SlackPayload;
    try {
        const encodedPayload = new URLSearchParams(body).get("payload");
        if (!encodedPayload) {
            return slackText("Missing payload");
        }
        payload = JSON.parse(encodedPayload) as SlackPayload;
    } catch {
        return slackText("Invalid payload");
    }

    const approverId = Deno.env.get("SLACK_APPROVER_USER_ID");
    const userId = payload.user?.id;
    if (!approverId || !userId || userId !== approverId) {
        if (payload.type === "view_submission") {
            return jsonResponse({ response_action: "clear" });
        }
        return jsonResponse({ response_type: "ephemeral", text: "No tienes permiso para esta acción." });
    }

    const supabaseUrl = Deno.env.get("SUPABASE_URL");
    const supabaseKey = Deno.env.get("BLOG_WEBHOOK_SUPABASE_KEY") || Deno.env.get("blogwebhook");
    const slackToken = Deno.env.get("SLACK_BOT_TOKEN");
    if (!supabaseUrl || !supabaseKey || !slackToken) {
        console.error("Slack approval environment is incomplete.");
        return slackText("Integration not configured");
    }

    const supabase = createClient(supabaseUrl, supabaseKey, {
        auth: { persistSession: false, autoRefreshToken: false },
    });

    if (payload.type === "block_actions") {
        const action = payload.actions?.[0];
        const articleId = action?.value;
        const triggerId = payload.trigger_id;
        if (!articleId || !/^[0-9a-f-]{36}$/i.test(articleId)) {
            return jsonResponse({ response_type: "ephemeral", text: "El borrador indicado no es válido." });
        }

        const { data: article, error } = await supabase
            .from("blog_articles")
            .select("id, slug, title, category, summary, action, sections, sources, status, slack_channel_id, slack_message_ts")
            .eq("id", articleId)
            .maybeSingle();
        if (error || !article) {
            console.error("Slack article lookup failed:", error?.code || "not_found");
            return jsonResponse({ response_type: "ephemeral", text: "No se encontró el borrador." });
        }

        const channelId = payload.channel?.id;
        const messageTs = payload.message?.ts;
        if (article.slack_channel_id !== channelId || article.slack_message_ts !== messageTs) {
            return jsonResponse({ response_type: "ephemeral", text: "Este mensaje ya no corresponde al borrador." });
        }

        if (action.action_id === "request_blog_changes") {
            if (!triggerId) {
                return jsonResponse({ response_type: "ephemeral", text: "Slack no entregó un identificador de acción válido." });
            }
            const opened = await callSlack(slackToken, "views.open", {
                trigger_id: triggerId,
                view: {
                    type: "modal",
                    callback_id: "blog_change_request",
                    private_metadata: JSON.stringify({ article_id: articleId }),
                    title: { type: "plain_text", text: "Pedir cambios" },
                    submit: { type: "plain_text", text: "Guardar feedback" },
                    close: { type: "plain_text", text: "Cancelar" },
                    blocks: [
                        {
                            type: "input",
                            block_id: "feedback_block",
                            label: { type: "plain_text", text: "¿Qué debe ajustar el agente?" },
                            hint: {
                                type: "plain_text",
                                text: "Escribe solo feedback editorial. Se incluirá como contexto en borradores futuros.",
                            },
                            element: {
                                type: "plain_text_input",
                                action_id: "feedback_input",
                                multiline: true,
                                max_length: 2000,
                                placeholder: { type: "plain_text", text: "Ej.: citar revisiones sistemáticas y explicar los términos técnicos." },
                            },
                        },
                    ],
                },
            });
            return opened
                ? jsonResponse({})
                : jsonResponse({ response_type: "ephemeral", text: "No se pudo abrir el formulario de feedback." });
        }

        if (action.action_id !== "approve_blog_article") {
            return jsonResponse({ response_type: "ephemeral", text: "Acción no reconocida." });
        }

        const { data: published, error: publishError } = await supabase
            .from("blog_articles")
            .update({ status: "published" })
            .eq("id", articleId)
            .eq("status", "draft")
            .select("id, slug, title, category, summary, action, sections, sources, status, slack_channel_id, slack_message_ts")
            .maybeSingle();
        if (publishError) {
            console.error("Slack article publish failed:", publishError.code || "unknown");
            return jsonResponse({ response_type: "ephemeral", text: "No se pudo publicar el artículo." });
        }

        if (!published && article.status !== "published") {
            return jsonResponse({ response_type: "ephemeral", text: "El borrador ya no está disponible para publicar." });
        }

        const current = (published || article) as StoredArticle;
        const publishedLink = `https://lab1-steel-omega.vercel.app/blog/${encodeURIComponent(current.slug)}`;
        const updated = await callSlack(slackToken, "chat.update", {
            channel: current.slack_channel_id,
            ts: current.slack_message_ts,
            text: `Artículo publicado: ${current.title}`,
            blocks: statusBlocks(current, `✅ Publicado. <${publishedLink}|Ver artículo>`),
        });
        if (!updated) {
            return jsonResponse({ response_type: "ephemeral", text: "El artículo se publicó, pero no se pudo actualizar este mensaje de Slack." });
        }
        return jsonResponse({ response_type: "ephemeral", text: "Artículo publicado en el blog." });
    }

    if (payload.type === "view_submission" && payload.view?.callback_id === "blog_change_request") {
        let metadata: { article_id?: string };
        try {
            metadata = JSON.parse(payload.view.private_metadata || "{}") as { article_id?: string };
        } catch {
            return jsonResponse({ response_action: "clear" });
        }

        const articleId = metadata.article_id;
        const feedback = payload.view.state?.values?.feedback_block?.feedback_input?.value?.trim();
        if (!articleId || !/^[0-9a-f-]{36}$/i.test(articleId) || !feedback || feedback.length < 5 || feedback.length > 2000) {
            return jsonResponse({
                response_action: "errors",
                errors: { feedback_block: "Escribe entre 5 y 2000 caracteres de feedback editorial." },
            });
        }

        const { data: article, error: lookupError } = await supabase
            .from("blog_articles")
            .select("id, slug, title, category, summary, action, sections, sources, status, slack_channel_id, slack_message_ts")
            .eq("id", articleId)
            .maybeSingle();
        if (lookupError || !article || article.status !== "draft" || !article.slack_channel_id || !article.slack_message_ts) {
            console.error("Slack feedback article lookup failed:", lookupError?.code || "not_found");
            return jsonResponse({
                response_action: "errors",
                errors: { feedback_block: "El borrador ya no está disponible para recibir cambios." },
            });
        }

        const { error: feedbackError } = await supabase
            .from("blog_editorial_feedback")
            .insert({ article_id: articleId, feedback });
        if (feedbackError) {
            console.error("Slack editorial feedback insert failed:", feedbackError.code || "unknown");
            return jsonResponse({
                response_action: "errors",
                errors: { feedback_block: "No se pudo guardar el feedback. Inténtalo nuevamente." },
            });
        }

        const current = article as StoredArticle;
        const updated = await callSlack(slackToken, "chat.update", {
            channel: current.slack_channel_id,
            ts: current.slack_message_ts,
            text: `Cambios solicitados: ${current.title}`,
            blocks: statusBlocks(
                current,
                "📝 Cambios solicitados. El feedback se guardó para orientar borradores futuros; todavía puedes aprobar este borrador.",
                true,
            ),
        });
        if (!updated) {
            console.error("Feedback was stored, but the Slack message could not be updated.");
        }
        return jsonResponse({ response_action: "clear" });
    }

    return jsonResponse({ response_type: "ephemeral", text: "Evento no reconocido." });
});
