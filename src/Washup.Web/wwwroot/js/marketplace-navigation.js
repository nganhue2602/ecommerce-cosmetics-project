(function () {
    const paths = [
        {name:"Trang chủ",url:"/",icon:"home"},
        {name:"Tiệm giặt",url:"/shops.html",icon:"store"},
        {name:"Tin nhắn",url:"/Chat",icon:"chat"},
        {name:"Giỏ hàng",url:"/cart.html",icon:"cart"},
        {name:"Tài khoản",url:"/Account/Profile",icon:"user"}
    ];

    const icons = {
        home:'<path d="M3 10l9-7 9 7v11H3zM9 21v-8h6v8"/>',
        store:'<path d="M3 9l2-6h14l2 6M4 9v12h16V9M9 21v-7h6v7M3 9h18"/>',
        chat:'<path d="M21 11a9 9 0 01-9 9H4l2-5a9 9 0 1115-4z"/>',
        cart:'<path d="M2 3h3l3 13h11l3-10H6"/><circle cx="9" cy="21" r="1"/><circle cx="19" cy="21" r="1"/>',
        user:'<circle cx="12" cy="7" r="4"/><path d="M4 21v-2a8 8 0 0116 0v2"/>'
    };

    function icon(name) {
        const span = document.createElement("span");
        span.setAttribute("aria-hidden","true");

        span.innerHTML =
            '<svg viewBox="0 0 24 24" fill="none" ' +
            'stroke="currentColor" stroke-width="1.8" ' +
            'stroke-linecap="round" stroke-linejoin="round">' +
            icons[name] + '</svg>';

        return span;
    }

    const path = location.pathname.toLowerCase();

    if (/^\/(admin|seller|payment)/.test(path))
        return;

    const nav = document.createElement("nav");

    nav.className = "market-mobile-nav";
    nav.setAttribute("aria-label","Điều hướng điện thoại");

    paths.forEach(item => {
        const link = document.createElement("a");
        link.href = item.url;

        if (path === item.url.toLowerCase()) {
            link.classList.add("active");
            link.setAttribute("aria-current","page");
        }

        const label = document.createElement("small");
        label.textContent = item.name;

        link.append(icon(item.icon),label);

        if (item.icon === "chat") {
            const badge = document.createElement("b");
            badge.className = "market-mobile-unread";
            badge.hidden = true;
            link.appendChild(badge);
        }

        nav.appendChild(link);
    });

    document.body.appendChild(nav);
    document.body.classList.add("market-mobile-enabled");

    let floating = document.querySelector(
        ".washup-chat-float"
    );

    if (!floating && path !== "/chat") {
        floating = document.createElement("a");
        floating.href = "/Chat";
        floating.className = "washup-chat-float";
        floating.hidden = true;

        const label = document.createElement("span");
        label.textContent = "Tin nhắn";

        const badge = document.createElement("span");
        badge.className = "market-static-unread";
        badge.hidden = true;

        floating.append(icon("chat"),label,badge);
        document.body.appendChild(floating);
    }

    async function refreshChat() {
        if (document.hidden) return;

        try {
            const response = await fetch("/Chat/Unread", {
                cache:"no-store",
                redirect:"manual"
            });

            if (!response.ok ||
                !response.headers.get("content-type")
                    ?.includes("application/json")) {
                return;
            }

            const data = await response.json();

            if (!Number.isFinite(data.count)) return;

            if (floating) floating.hidden = false;

            document.querySelectorAll(
                "[data-market-chat]"
            ).forEach(x => x.hidden = false);

            document.querySelectorAll(
                ".market-mobile-unread, .market-static-unread"
            ).forEach(badge => {
                badge.textContent =
                    data.count > 99 ? "99+" : data.count;

                badge.hidden = data.count === 0;
            });
        } catch {}
    }

    refreshChat();
    setInterval(refreshChat, 5000);
})();
