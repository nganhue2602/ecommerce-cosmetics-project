(function () {
    "use strict";

    const container = document.getElementById(
        "cart-recommendations");

    if (!container) return;

    let services = [];

    function normalizeName(value) {
        return String(value || "")
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .replace(/đ/g, "d")
            .toLowerCase()
            .trim();
    }

    function getImage(service) {
        if (service.imageUrl)
            return service.imageUrl;

        const name = normalizeName(service.serviceName);

        const match = (window.products || []).find(p => {
            const oldName = normalizeName(p.name);

            return oldName && name &&
                (oldName === name ||
                 oldName.startsWith(name + " ") ||
                 name.startsWith(oldName + " "));
        });

        return match?.image ||
            "/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg";
    }

    function create(tag, text, className) {
        const el = document.createElement(tag);
        if (text) el.textContent = text;
        if (className) el.className = className;
        return el;
    }

    function render() {
        const cart = window.getCart?.() || [];
        const ids = new Set(cart.map(x => x.serviceId));
        const shops = new Set(cart.map(x => x.shopId));

        const recommended = services
            .filter(x => !ids.has(x.serviceId))
            .sort((a, b) =>
                Number(shops.has(b.shopId)) -
                Number(shops.has(a.shopId)))
            .slice(0, 4);

        container.replaceChildren();

        recommended.forEach(service => {
            const card = create(
                "article", "", "recommendation-card");

            const icon = create(
                "a", "", "recommendation-image");

            icon.href = "/Services/Detail/" + service.serviceId;

            const image = document.createElement("img");
            image.src = getImage(service);
            image.alt = service.serviceName;
            image.loading = "lazy";

            image.onerror = function () {
                image.onerror = null;
                image.src =
                    "/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg";
            };

            icon.append(image);

            const title = create("h3", service.serviceName);

            const shop = create("p", service.shopName);

            const price = create(
                "strong",
                Number(service.price)
                    .toLocaleString("vi-VN") + " đ"
            );

            const detail = create(
                "a", "Xem chi tiết", "recommendation-link");

            detail.href =
                "/Services/Detail/" + service.serviceId;

            const add = create(
                "button", "+ Thêm vào giỏ", "btn btn-primary");

            add.type = "button";

            add.addEventListener("click", async () => {
                add.disabled = true;

                try {
                    await window.addToCart(service.serviceId, 1);
                } finally {
                    add.disabled = false;
                }
            });

            card.append(icon, title, shop, price, detail, add);

            container.append(card);
        });
    }

    document.addEventListener(
        "washup:cart-updated", render);

    fetch("/api/catalog/services", {
        credentials: "same-origin",
        cache: "no-store"
    })
    .then(response => {
        if (!response.ok) throw new Error();
        return response.json();
    })
    .then(data => {
        services = data.map(x => ({
            serviceId: Number(x.id),
            serviceName: x.name,
            shopId: x.shopId,
            shopName: x.shopName,
            price: x.price,
            imageUrl: x.imageUrl
        }));
        render();
    })
    .catch(() => {
        container.textContent =
            "Chưa tải được dịch vụ gợi ý.";
    });
})();
