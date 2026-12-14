(function () {
    const list = document.getElementById("market-shop-list");
    if (!list) return;

    function element(tag, className, text) {
        const node = document.createElement(tag);

        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;

        return node;
    }

    async function loadShops() {
        try {
            const response = await fetch("/api/shops", {
                cache: "no-store"
            });

            if (!response.ok) throw new Error();

            const shops = await response.json();

            list.replaceChildren();

            shops.slice(0, 6).forEach(shop => {
                const card = element(
                    "article", "market-shop-card"
                );

                const cover = element(
                    "div",
                    "market-shop-cover",
                    shop.shopName.substring(0, 2).toUpperCase()
                );

                const info = element("div", "market-shop-info");

                const title = element(
                    "h3", "", shop.shopName
                );

                const address = element(
                    "p", "", shop.address || "Chưa cập nhật"
                );

                const count = element(
                    "p", "", shop.serviceCount + " dịch vụ"
                );

                const link = element(
                    "a", "", "Khám phá gian hàng →"
                );

                link.href = "/Store/Index/" +
                    encodeURIComponent(shop.shopId);

                info.append(title, address, count, link);
                card.append(cover, info);
                list.appendChild(card);
            });

            if (!shops.length) {
                list.textContent = "Chưa có tiệm đang hoạt động.";
            }

        } catch {
            list.textContent =
                "Không tải được danh sách tiệm. Vui lòng thử lại.";
        }
    }

    loadShops();
})();
