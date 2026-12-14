(function () {
    const badge = document.getElementById(
        "washup-chat-badge"
    );

    if (!badge) return;

    async function refresh() {
        if (document.hidden) return;

        try {
            const response = await fetch("/Chat/Unread", {
                cache: "no-store"
            });

            if (!response.ok) return;

            const data = await response.json();

            badge.textContent =
                data.count > 99 ? "99+" : data.count;

            badge.hidden = data.count === 0;
        } catch {}
    }

    refresh();
    setInterval(refresh, 5000);
})();
