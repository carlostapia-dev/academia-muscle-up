window.caliSupabase = (() => {
    const config = window.caliSupabaseConfig || {};
    const sessionKey = "cali_supabase_session";
    const analyticsConsentKey = "cali_analytics_opt_in";
    const appStateSaveQueues = new Map();
    const allowedAnalyticsKeys = new Set([
        "page.view",
        "nav.home", "nav.rutinas", "nav.biomecanica", "nav.blog",
        "footer.rutinas", "footer.biomecanica", "footer.blog", "footer.profile",
        "feature.article.open", "feature.explore_menu", "feature.exercises", "feature.weekly_plan",
        "feature.progressions", "feature.skills", "feature.mobility",
        "feature.street_lifting", "feature.assessment", "feature.timer",
        "feature.recovery", "account.profile", "account.create", "account.login",
        "account.submit", "routine.catalog", "routine.builder", "routine.history",
        "routine.select", "routine.save_session", "routine.save_custom",
        "routine.clear_history", "progressions.open"
    ]);
    const apiKey = config.anonKey;
    const baseUrl = (config.url || "").replace(/\/+$/, "");

    function ensureConfigured() {
        if (!baseUrl || !apiKey) {
            throw new Error("Falta configurar la URL y la clave pública anon de Supabase.");
        }
    }

    async function readResponse(response) {
        const text = await response.text();
        let payload = null;
        if (text) {
            try {
                payload = JSON.parse(text);
            } catch {
                payload = { message: text };
            }
        }

        if (!response.ok) {
            const message = payload?.msg || payload?.message || payload?.error_description || payload?.error || `Error HTTP ${response.status}`;
            throw new Error(message);
        }

        return payload;
    }

    function saveSession(payload) {
        const session = {
            access_token: payload.access_token,
            refresh_token: payload.refresh_token,
            expires_at: payload.expires_at || Math.floor(Date.now() / 1000) + (payload.expires_in || 3600),
            user: payload.user
        };
        localStorage.setItem(sessionKey, JSON.stringify(session));
        return session;
    }

    function readStoredSession() {
        const value = localStorage.getItem(sessionKey);
        return value ? JSON.parse(value) : null;
    }

    async function authRequest(path, body) {
        ensureConfigured();
        const response = await fetch(`${baseUrl}/auth/v1/${path}`, {
            method: "POST",
            headers: {
                "apikey": apiKey,
                "Content-Type": "application/json"
            },
            body: JSON.stringify(body)
        });
        return await readResponse(response);
    }

    async function validSession() {
        ensureConfigured();
        const session = readStoredSession();
        if (!session) {
            throw new Error("Inicia sesión para continuar.");
        }

        if (session.expires_at > Math.floor(Date.now() / 1000) + 60) {
            return session;
        }

        const refreshed = await authRequest("token?grant_type=refresh_token", {
            refresh_token: session.refresh_token
        });
        return saveSession(refreshed);
    }

    async function restRequest(path, options = {}) {
        ensureConfigured();
        const session = await validSession();
        const response = await fetch(`${baseUrl}/rest/v1/${path}`, {
            method: options.method || "GET",
            headers: {
                "apikey": apiKey,
                "Authorization": `Bearer ${session.access_token}`,
                "Content-Type": "application/json",
                "Prefer": options.prefer || "return=representation"
            },
            body: options.body === undefined ? undefined : JSON.stringify(options.body)
        });
        return await readResponse(response);
    }

    return {
        isConfigured() {
            return Boolean(baseUrl && apiKey);
        },

        async loadPublishedBlogArticles() {
            if (!baseUrl || !apiKey) return [];
            const query = new URLSearchParams({
                select: "slug,title,category,summary,action,sections,sources,published_at",
                status: "eq.published",
                published_at: `lte.${new Date().toISOString()}`,
                order: "published_at.desc",
                limit: "50"
            });
            const response = await fetch(`${baseUrl}/rest/v1/blog_articles?${query}`, {
                headers: {
                    "apikey": apiKey,
                    "Authorization": `Bearer ${apiKey}`
                }
            });
            const rows = await readResponse(response);
            return rows.map((row) => {
                const sections = Array.isArray(row.sections) ? row.sections : [];
                const wordCount = sections
                    .map((section) => `${section.title || ""} ${section.content || ""}`)
                    .join(" ")
                    .trim()
                    .split(/\s+/)
                    .filter(Boolean)
                    .length;
                return {
                    slug: row.slug,
                    title: row.title,
                    category: row.category,
                    summary: row.summary,
                    action: row.action,
                    readTime: `${Math.max(1, Math.ceil(wordCount / 180))} min`,
                    sections,
                    sources: Array.isArray(row.sources) ? row.sources : []
                };
            });
        },

        async getSessionInfo() {
            if (!baseUrl || !apiKey) return null;
            const session = readStoredSession();
            if (!session) return null;
            const current = await validSession();
            return {
                userId: current.user.id,
                email: current.user.email
            };
        },

        async signUp(email, password, metadata, returnTo) {
            const redirectUrl = new URL("/registro", window.location.origin);
            if (returnTo) {
                redirectUrl.searchParams.set("returnTo", returnTo);
            }
            const redirectTo = redirectUrl.toString();
            const payload = await authRequest(`signup?redirect_to=${encodeURIComponent(redirectTo)}`, {
                email,
                password,
                data: metadata
            });
            if (payload.access_token) {
                saveSession(payload);
                return { requiresEmailConfirmation: false, email: payload.user?.email || email };
            }
            return { requiresEmailConfirmation: true, email: payload.user?.email || email };
        },

        async resendSignupConfirmation(email, returnTo) {
            const redirectUrl = new URL("/registro", window.location.origin);
            if (returnTo) {
                redirectUrl.searchParams.set("returnTo", returnTo);
            }
            await authRequest("resend", {
                type: "signup",
                email,
                options: { emailRedirectTo: redirectUrl.toString() }
            });
        },

        async signIn(email, password) {
            const payload = await authRequest("token?grant_type=password", { email, password });
            const session = saveSession(payload);
            return { userId: session.user.id, email: session.user.email };
        },

        async signOut() {
            const session = await validSession();
            const response = await fetch(`${baseUrl}/auth/v1/logout`, {
                method: "POST",
                headers: {
                    "apikey": apiKey,
                    "Authorization": `Bearer ${session.access_token}`
                }
            });
            await readResponse(response);
            localStorage.removeItem(`${analyticsConsentKey}:${session.user.id}`);
            localStorage.removeItem(sessionKey);
        },

        async saveProfile(profile) {
            const session = await validSession();
            const row = {
                display_name: profile.displayName,
                primary_goal: profile.primaryGoal,
                experience_level: profile.experienceLevel,
                sessions_per_week: profile.sessionsPerWeek,
                equipment: profile.equipment,
                marketing_opt_in: profile.marketingOptIn,
                accepted_terms: profile.acceptedTerms,
                consent_at: profile.consentAt,
                generated_plan: profile.generatedPlan,
                training_situation: profile.trainingSituation,
                training_style: profile.trainingStyle,
                training_barrier: profile.trainingBarrier,
                minutes_per_session: profile.minutesPerSession,
                additional_context: profile.additionalContext,
                analytics_opt_in: profile.analyticsOptIn === true,
                analytics_consent_at: profile.analyticsOptIn === true
                    ? (profile.analyticsConsentAt || new Date().toISOString())
                    : null,
                updated_at: new Date().toISOString()
            };
            const result = await restRequest(`profiles?user_id=eq.${encodeURIComponent(session.user.id)}`, {
                method: "PATCH",
                body: row,
                prefer: "return=representation"
            });
            if (!result.length) {
                throw new Error("No se encontró el perfil de esta cuenta. Intenta cerrar sesión y volver a entrar.");
            }
            localStorage.setItem(`${analyticsConsentKey}:${session.user.id}`, String(result[0].analytics_opt_in === true));
            if (result[0].analytics_opt_in !== true) {
                await restRequest(`interaction_events?user_id=eq.${encodeURIComponent(session.user.id)}`, {
                    method: "DELETE",
                    prefer: "return=minimal"
                });
            }
            return result[0];
        },

        async loadProfile() {
            const session = await validSession();
            const rows = await restRequest(`profiles?select=*&user_id=eq.${encodeURIComponent(session.user.id)}&limit=1`);
            if (!rows.length) {
                throw new Error("No se encontró el perfil de esta cuenta. Verifica que la migración de Supabase esté aplicada.");
            }
            localStorage.setItem(`${analyticsConsentKey}:${session.user.id}`, String(rows[0].analytics_opt_in === true));
            return rows[0];
        },

        async addProgress(entry) {
            const session = await validSession();
            const rows = await restRequest("progress_entries", {
                method: "POST",
                body: {
                    user_id: session.user.id,
                    skill: entry.skill,
                    measurement_type: entry.measurementType,
                    value: entry.value,
                    unit: entry.unit,
                    notes: entry.notes
                }
            });
            return rows[0];
        },

        async loadProgress() {
            const session = await validSession();
            return await restRequest(`progress_entries?select=id,skill,measurement_type,value,unit,notes,created_at&user_id=eq.${encodeURIComponent(session.user.id)}&order=created_at.desc&limit=50`);
        },

        async saveTrainingSession(entry) {
            const session = await validSession();
            const rows = await restRequest("training_sessions", {
                method: "POST",
                body: {
                    user_id: session.user.id,
                    routine_id: entry.routineId || "",
                    routine_title: entry.routineTitle,
                    completed_sets: entry.completedSets,
                    total_sets: entry.totalSets,
                    duration: entry.duration || "",
                    exercises: Array.isArray(entry.exercises) ? entry.exercises : []
                }
            });
            const row = rows[0];
            return {
                id: row.id,
                routineId: row.routine_id,
                routineTitle: row.routine_title,
                completedSets: row.completed_sets,
                totalSets: row.total_sets,
                duration: row.duration,
                exercises: row.exercises,
                createdAt: row.created_at
            };
        },

        async loadTrainingSessions() {
            const session = await validSession();
            const rows = await restRequest(
                `training_sessions?select=id,routine_id,routine_title,completed_sets,total_sets,duration,exercises,created_at&user_id=eq.${encodeURIComponent(session.user.id)}&order=created_at.desc&limit=200`
            );
            return rows.map(row => ({
                id: row.id,
                routineId: row.routine_id,
                routineTitle: row.routine_title,
                completedSets: row.completed_sets,
                totalSets: row.total_sets,
                duration: row.duration,
                exercises: row.exercises,
                createdAt: row.created_at
            }));
        },

        async deleteTrainingSessions() {
            const session = await validSession();
            await restRequest(`training_sessions?user_id=eq.${encodeURIComponent(session.user.id)}`, {
                method: "DELETE",
                prefer: "return=minimal"
            });
        },

        async saveCustomRoutine(routine) {
            const session = await validSession();
            const rows = await restRequest("user_routines", {
                method: "POST",
                body: {
                    user_id: session.user.id,
                    routine_id: routine.id,
                    routine_title: routine.title,
                    routine_data: routine
                }
            });
            return rows[0];
        },

        async loadCustomRoutines() {
            const session = await validSession();
            const rows = await restRequest(
                `user_routines?select=routine_data&user_id=eq.${encodeURIComponent(session.user.id)}&order=created_at.desc&limit=100`
            );
            return rows.map(row => row.routine_data);
        },

        async loadAppState(stateKey) {
            if (!/^[a-z0-9._-]{1,60}$/.test(stateKey || "")) {
                throw new Error("Clave de datos de cuenta no válida.");
            }
            const session = await validSession();
            const rows = await restRequest(
                `user_app_state?select=state_value&user_id=eq.${encodeURIComponent(session.user.id)}&state_key=eq.${encodeURIComponent(stateKey)}&limit=1`
            );
            return rows.length ? rows[0].state_value : null;
        },

        async saveAppState(stateKey, stateValue) {
            if (!/^[a-z0-9._-]{1,60}$/.test(stateKey || "")
                || !stateValue
                || typeof stateValue !== "object"
                || Array.isArray(stateValue)) {
                throw new Error("Los datos de cuenta no tienen un formato válido.");
            }
            const session = await validSession();
            const queueKey = `${session.user.id}:${stateKey}`;
            const previousWrite = appStateSaveQueues.get(queueKey) || Promise.resolve();
            const currentWrite = previousWrite.catch(() => {}).then(() => restRequest(
                "user_app_state?on_conflict=user_id,state_key",
                {
                    method: "POST",
                    body: {
                        user_id: session.user.id,
                        state_key: stateKey,
                        state_value: stateValue,
                        updated_at: new Date().toISOString()
                    },
                    prefer: "resolution=merge-duplicates,return=minimal"
                }
            ));
            appStateSaveQueues.set(queueKey, currentWrite);
            try {
                await currentWrite;
            } finally {
                if (appStateSaveQueues.get(queueKey) === currentWrite) {
                    appStateSaveQueues.delete(queueKey);
                }
            }
        },

        async trackEvent(eventType, eventKey, pagePath) {
            if (!baseUrl || !apiKey || !readStoredSession()) {
                return false;
            }
            if (!["page_view", "navigation_click", "feature_click"].includes(eventType)) {
                throw new Error("Tipo de evento de analítica no permitido.");
            }
            if (!allowedAnalyticsKeys.has(eventKey)) {
                throw new Error("Clave de evento de analítica no válida.");
            }

            const session = await validSession();
            const consentKey = `${analyticsConsentKey}:${session.user.id}`;
            let analyticsOptIn = localStorage.getItem(consentKey);
            if (analyticsOptIn === null) {
                const profiles = await restRequest(
                    `profiles?select=analytics_opt_in&user_id=eq.${encodeURIComponent(session.user.id)}&limit=1`
                );
                analyticsOptIn = String(profiles[0]?.analytics_opt_in === true);
                localStorage.setItem(consentKey, analyticsOptIn);
            }
            if (analyticsOptIn !== "true") {
                return false;
            }

            const normalizedPath = String(pagePath || "/").split(/[?#]/, 1)[0].toLowerCase();
            if (normalizedPath.length > 160 || !/^\/(?:[a-z0-9-]+(?:\/[0-9]+)*)?$/.test(normalizedPath)) {
                throw new Error("Ruta de analítica no válida.");
            }
            await restRequest("interaction_events", {
                method: "POST",
                body: {
                    user_id: session.user.id,
                    event_type: eventType,
                    event_key: eventKey,
                    page_path: normalizedPath
                },
                prefer: "return=minimal"
            });
            return true;
        }
    };
})();
