window.caliUi = {
    scrollIntoView(id) {
        const element = document.getElementById(id);
        if (element) {
            element.scrollIntoView({ behavior: "smooth", block: "start" });
            element.focus({ preventScroll: true });
        }
    }
};

document.addEventListener("click", event => {
    const target = event.target instanceof Element
        ? event.target.closest("[data-analytics-event][data-analytics-key]")
        : null;
    if (!target || !window.caliSupabase?.trackEvent) {
        return;
    }

    window.caliSupabase.trackEvent(
        target.dataset.analyticsEvent,
        target.dataset.analyticsKey,
        window.location.pathname
    ).catch(error => console.error("No se pudo registrar la interacción de analítica.", error));
});
