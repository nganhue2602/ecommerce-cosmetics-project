(function () {
    const images = {
        "Fresh Laundry Demo": "fresh-laundry.jpg",
        "WASHUP Demo 1": "washup-demo-1.jpg",
        "WASHUP Demo 2": "washup-demo-2.jpg",
        "Blue Bubble Laundry": "blue-bubble.jpg",
        "Cloud Clean": "cloud-clean.jpg",
        "The Laundry House": "laundry-house.jpg"
    };

    function updateShopImages() {
        document.querySelectorAll(
            ".market-shop-card, .market-store-title"
        ).forEach(card => {

            const title = card.querySelector("h3, h1");

            const cover = card.querySelector(
                ".market-shop-cover, .market-store-avatar"
            );

            if (!title || !cover ||
                cover.dataset.imageChecked) return;

            const file = images[title.textContent.trim()];

            if (!file) return;

            cover.dataset.imageChecked = "true";

            const image = new Image();

            image.onload = function () {
                cover.replaceChildren(image);
            };

            image.onerror = function () {
                console.warn("Missing shop image:", file);
            };

            image.alt = "Hình minh họa " +
                title.textContent.trim();

            image.src = "/images/marketplace/" + file;
        });
    }

    new MutationObserver(updateShopImages).observe(
        document.body, {
            childList: true,
            subtree: true
        }
    );

    updateShopImages();
})();
