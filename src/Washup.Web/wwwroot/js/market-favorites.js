(function () {
    const list = document.getElementById(
        "market-favorite-list"
    );

    const status = document.getElementById(
        "market-favorite-status"
    );

    if (!list || !status) return;

    function element(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    }

    async function loadFavorites() {
        try {
            const responses = await Promise.all([
                fetch("/api/shops", {cache:"no-store"}),
                fetch("/api/catalog/services", {cache:"no-store"})
            ]);

            if (responses.some(r => !r.ok)) {
                throw new Error();
            }

            const [shops, services] = await Promise.all(
                responses.map(r => r.json())
            );

            const ranked = shops.map(shop => {
                const items = services.filter(s =>
                    Number(s.shopId) === Number(shop.shopId) &&
                    s.rating != null &&
                    Number(s.reviewCount) > 0
                );

                const reviews = items.reduce(
                    (sum, s) =>
                        sum + Number(s.reviewCount), 0
                );

                const total = items.reduce(
                    (sum, s) =>
                        sum + Number(s.rating) *
                        Number(s.reviewCount), 0
                );

                return {
                    ...shop,
                    reviews,
                    rating: reviews ? total / reviews : 0
                };
            })
            .filter(s => s.reviews > 0)
            .sort((a,b) =>
                b.rating - a.rating ||
                b.reviews - a.reviews ||
                a.shopId - b.shopId
            )
            .slice(0,3);

            list.replaceChildren();

            ranked.forEach((shop,index) => {
                const card = element(
                    "article","market-shop-card"
                );

                const cover = element(
                    "div","market-shop-cover",
                    shop.shopName.substring(0,2).toUpperCase()
                );

                const info = element(
                    "div","market-shop-info"
                );

                const rank = element(
                    "span","market-kicker",
                    "TOP 0" + (index + 1)
                );

                const title = element(
                    "h3","",shop.shopName
                );

                const rating = element(
                    "p","market-shop-rating",
                    "★ " + shop.rating.toFixed(2) +
                    "/5 (" + shop.reviews + " đánh giá)"
                );

                const address = element(
                    "p","",shop.address
                );

                const link = element(
                    "a","","Khám phá gian hàng →"
                );

                link.href = "/Store/Index/" +
                    encodeURIComponent(shop.shopId);

                info.append(rank,title,rating,address,link);
                card.append(cover,info);
                list.appendChild(card);
            });

            status.hidden = ranked.length > 0;

            if (!ranked.length) {
                status.textContent =
                    "Chưa có dữ liệu đánh giá tiệm giặt.";
            }
        } catch {
            status.hidden = false;
            status.textContent =
                "Không tải được bảng xếp hạng tiệm giặt.";
        }
    }

    loadFavorites();
})();
