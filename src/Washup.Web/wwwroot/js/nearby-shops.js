(function () {
    "use strict";

    const list = document.getElementById("nearby-list");
    const status = document.getElementById("nearby-status");
    const locate = document.getElementById("nearby-locate");
    const radius = document.getElementById("nearby-radius");

    if (!list || !status || !locate || !radius) return;

    let shops = [];
    let userLocation = null;
    let map = null;
    let markers = null;
    let userMarker = null;

    function hasCoordinates(shop) {
        return Number.isFinite(shop.latitude) &&
               Number.isFinite(shop.longitude) &&
               Math.abs(shop.latitude) <= 90 &&
               Math.abs(shop.longitude) <= 180;
    }

    function distanceKm(lat1, lon1, lat2, lon2) {
        const rad = n => n * Math.PI / 180;
        const dLat = rad(lat2 - lat1);
        const dLon = rad(lon2 - lon1);

        const a =
            Math.sin(dLat / 2) ** 2 +
            Math.cos(rad(lat1)) *
            Math.cos(rad(lat2)) *
            Math.sin(dLon / 2) ** 2;

        return 6371 * 2 *
            Math.asin(Math.sqrt(Math.min(1, a)));
    }

    function element(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text != null) node.textContent = text;
        return node;
    }

    function initMap() {
        if (typeof L === "undefined") {
            document.getElementById("nearby-map").textContent =
                "Bản đồ chưa tải được. Bạn vẫn có thể xem danh sách tiệm.";
            return;
        }

        map = L.map("nearby-map").setView(
            [10.7769, 106.7009], 12
        );

        L.tileLayer(
            "https://tile.openstreetmap.org/{z}/{x}/{y}.png",
            {
                maxZoom: 19,
                attribution:
                    '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
            }
        ).addTo(map);

        markers = L.layerGroup().addTo(map);
    }

    function render() {
        let results = shops.map(shop => ({
            ...shop,
            distance: userLocation && hasCoordinates(shop)
                ? distanceKm(
                    userLocation.latitude,
                    userLocation.longitude,
                    shop.latitude,
                    shop.longitude
                )
                : null
        }));

        if (userLocation) {
            results.sort((a, b) =>
                (a.distance ?? Infinity) -
                (b.distance ?? Infinity)
            );

            if (radius.value) {
                results = results.filter(shop =>
                    shop.distance !== null &&
                    shop.distance <= Number(radius.value)
                );
            }
        }

        list.replaceChildren();

        if (markers) markers.clearLayers();

        const bounds = [];

        if (userLocation) {
            bounds.push([
                userLocation.latitude,
                userLocation.longitude
            ]);
        }

        if (!results.length) {
            list.append(element(
                "div", "nearby-empty",
                "Không tìm thấy tiệm phù hợp. Hãy thử tăng bán kính tìm kiếm."
            ));
        }

        results.forEach(shop => {
            const card = element("article", "nearby-card");

            const distanceLabel = shop.distance !== null
                ? shop.distance.toFixed(1) + " km"
                : hasCoordinates(shop)
                    ? "Có vị trí bản đồ"
                    : "Chưa cập nhật tọa độ";

            card.append(
                element("span", "nearby-distance", distanceLabel),
                element("h3", "", shop.shopName),
                element("p", "", shop.address),
                element("p", "", shop.description || ""),
                element("p", "", shop.serviceCount + " dịch vụ")
            );

            const actions = element("div", "nearby-card-actions");

            const link = element(
                "a", "btn btn-primary", "Xem dịch vụ"
            );

            link.href = "/products.html?shopId=" +
                encodeURIComponent(shop.shopId);

            actions.append(link);

            if (map && hasCoordinates(shop)) {
                const position = [
                    shop.latitude,
                    shop.longitude
                ];

                const marker = L.marker(position)
                    .addTo(markers);

                const popup = element("div");
                popup.append(
                    element("strong", "", shop.shopName),
                    element("p", "", shop.address)
                );

                marker.bindPopup(popup);

                bounds.push(position);

                const button = element(
                    "button",
                    "btn btn-secondary",
                    "Xem vị trí"
                );

                button.type = "button";

                button.addEventListener("click", () => {
                    map.setView(position, 15);
                    marker.openPopup();
                    map.getContainer().scrollIntoView({
                        behavior: "smooth",
                        block: "nearest"
                    });
                });

                actions.append(button);
            }

            card.append(actions);
            list.append(card);
        });

        if (map && bounds.length) {
            map.fitBounds(bounds, {
                padding: [35, 35],
                maxZoom: 15
            });
        }

        status.textContent = userLocation
            ? "Tìm thấy " + results.length +
              " tiệm. Khoảng cách tính theo đường chim bay."
            : "Có " + results.length +
              " tiệm. Bật định vị để tìm tiệm gần bạn.";
    }

    locate.addEventListener("click", () => {
        if (!navigator.geolocation) {
            status.textContent =
                "Trình duyệt không hỗ trợ định vị.";
            return;
        }

        locate.disabled = true;
        status.textContent = "Đang xác định vị trí của bạn...";

        navigator.geolocation.getCurrentPosition(
            position => {
                userLocation = {
                    latitude: position.coords.latitude,
                    longitude: position.coords.longitude
                };

                if (map) {
                    if (userMarker) map.removeLayer(userMarker);

                    userMarker = L.circleMarker(
                        [
                            userLocation.latitude,
                            userLocation.longitude
                        ],
                        {
                            radius: 9,
                            color: "#ffffff",
                            fillColor: "#2563eb",
                            fillOpacity: 1,
                            weight: 3
                        }
                    ).addTo(map).bindPopup("Vị trí của bạn");
                }

                radius.disabled = false;
                locate.disabled = false;
                render();
            },
            error => {
                locate.disabled = false;

                status.textContent = error.code === 1
                    ? "Bạn chưa cho phép định vị. Vẫn có thể xem tất cả tiệm."
                    : "Không xác định được vị trí. Vui lòng thử lại.";
            },
            {
                enableHighAccuracy: true,
                timeout: 15000,
                maximumAge: 60000
            }
        );
    });

    radius.addEventListener("change", render);

    async function load() {
        initMap();

        try {
            const response = await fetch("/api/shops");

            if (!response.ok) {
                throw new Error("Cannot load shops");
            }

            shops = await response.json();
            render();
        } catch {
            status.textContent =
                "Không tải được danh sách tiệm. Vui lòng tải lại trang.";
        }
    }

    load();
})();
