export interface BlogSource {
    title: string;
    url: string;
    publisher: string;
    year: string;
    claim: string;
}

export interface BlogSection {
    title: string;
    content: string;
}

export interface BlogArticleForSlack {
    id: string;
    slug: string;
    title: string;
    category: string;
    summary: string;
    action: string;
    sections: BlogSection[];
    sources: BlogSource[];
}

function escapeSlackText(value: string): string {
    return value.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
}

export function buildBlogReviewBlocks(
    article: BlogArticleForSlack,
    statusMessage?: string,
    keepActions = false,
): Array<Record<string, unknown>> {
    const blocks: Array<Record<string, unknown>> = [
        {
            type: "section",
            text: {
                type: "mrkdwn",
                text: `*Nuevo borrador: ${escapeSlackText(article.title)}*\nCategoría: ${escapeSlackText(article.category)}`,
            },
        },
        {
            type: "section",
            text: { type: "mrkdwn", text: `*Resumen*\n${escapeSlackText(article.summary)}` },
        },
    ];

    for (const section of article.sections) {
        blocks.push({
            type: "section",
            text: {
                type: "mrkdwn",
                text: `*${escapeSlackText(section.title)}*\n${escapeSlackText(section.content)}`,
            },
        });
    }

    blocks.push({
        type: "section",
        text: { type: "mrkdwn", text: `*Clave práctica*\n${escapeSlackText(article.action)}` },
    });

    if (article.sources.length > 0) {
        blocks.push({
            type: "section",
            text: { type: "mrkdwn", text: "*Fuentes para revisar*" },
        });
        for (const source of article.sources) {
            const year = source.year ? ` (${escapeSlackText(source.year)})` : "";
            blocks.push({
                type: "section",
                text: {
                    type: "mrkdwn",
                    text: `• <${source.url}|${escapeSlackText(source.title)}> — ${escapeSlackText(source.publisher)}${year}\n  _Apoya:_ ${escapeSlackText(source.claim)}`,
                },
            });
        }
    }

    if (statusMessage) {
        blocks.push({
            type: "section",
            text: { type: "mrkdwn", text: statusMessage },
        });
    }

    if (!statusMessage || keepActions) {
        blocks.push({
            type: "actions",
            elements: [
                {
                    type: "button",
                    action_id: "approve_blog_article",
                    text: { type: "plain_text", text: "Aprobar y publicar" },
                    style: "primary",
                    value: article.id,
                    confirm: {
                        title: { type: "plain_text", text: "¿Publicar este artículo?" },
                        text: { type: "mrkdwn", text: "El artículo será visible públicamente en el blog." },
                        confirm: { type: "plain_text", text: "Publicar" },
                        deny: { type: "plain_text", text: "Volver" },
                    },
                },
                {
                    type: "button",
                    action_id: "request_blog_changes",
                    text: { type: "plain_text", text: "Pedir cambios" },
                    value: article.id,
                },
            ],
        });
    }

    return blocks;
}
