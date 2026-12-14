(function () {
    "use strict";

    let cart = [];
    let subtotal = 0;
    let queue = Promise.resolve();

    const aliases = {
        "giat-say": ["Giặt sấy quần áo"],
        "giat-hap": ["Giặt hấp", "Giặt hấp quần áo"],
        "ve-sinh-giay": ["Vệ sinh giày", "Vệ sinh giày thể thao"]
    };

    function formatMoney(amount) {
        return Number(amount || 0).toLocaleString("vi-VN") + " ₫";
    }

    function normalize(value) {
        return String(value || "").normalize("NFC").trim().toLowerCase();
    }

    function getCart() {
        return cart.map(item => ({ ...item }));
    }

    async function api(path = "", body = null) {
        const options = {
            credentials: "same-origin",
            cache: "no-store"
        };

        if (body !== null) {
            const tokenResponse = await fetch("/api/cart/token", options);

            if (!tokenResponse.ok)
                throw new Error("Không thể lấy mã bảo mật.");

            const tokenData = await tokenResponse.json();

            options.method = "POST";
            options.headers = {
                "Content-Type": "application/json",
                "RequestVerificationToken": tokenData.token
            };

            options.body = JSON.stringify(body);
        }

        const response = await fetch("/api/cart" + path, options);

        if (!response.ok) {
            const error = await response.json().catch(() => ({}));

            throw new Error(error.message || "Không thể cập nhật giỏ hàng.");
        }

        return response.json();
    }

    function applyCart(data) {
        cart = data.items.map(item => {
            const products = window.products || [];

            const product = products.find(p =>
                normalize(p.name) === normalize(item.serviceName) ||
                (aliases[p.id] || []).some(n =>
                    normalize(n) === normalize(item.serviceName))
            );

            return {
                ...item,
                id: item.serviceId,
                name: item.serviceName,
                price: item.unitPrice,
                image: product?.image || "/images/washup-logo-full.png"
            };
        });

        subtotal = cart
            .filter(x => x.selected !== false)
            .reduce((sum, x) => sum + Number(x.totalPrice), 0);
        renderCartPage();

        document.dispatchEvent(new CustomEvent("washup:cart-updated", {
            detail: data
        }));
    }

    function updateCartBadge() {
        const count = cart.length;

        document.querySelectorAll(
            "#cart-badge, .cart-badge, .cart-count"
        ).forEach(badge => {
            badge.textContent = count;
        });
    }

    function cell(row, value) {
        const td = row.insertCell();
        td.textContent = value;
        return td;
    }

    function button(text, className, handler) {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.textContent = text;
        btn.className = className;
        btn.addEventListener("click", handler);
        return btn;
    }

    function renderCartPage() {
        updateCartBadge();

        const tbody = document.querySelector("#cart-items");
        if (!tbody) return;

        const wrapper = document.querySelector("#cart-content-wrapper");
        const empty = document.querySelector("#empty-cart-message");

        if (wrapper)
            wrapper.style.display = cart.length ? "block" : "none";

        if (empty)
            empty.style.display = cart.length ? "none" : "block";

        tbody.replaceChildren();

        cart.forEach((item, index) => {
            const row = tbody.insertRow();

            const selectCell = row.insertCell();
            selectCell.className = "cart-select-cell";

            const checkbox = document.createElement("input");
            checkbox.type = "checkbox";
            checkbox.checked = item.selected !== false;
            checkbox.setAttribute(
                "aria-label", "Chọn " + item.name);

            row.classList.toggle(
                "cart-unselected", !checkbox.checked);

            checkbox.addEventListener("change", () => {
                const ids = cart
                    .filter(x => x.serviceId === item.serviceId
                        ? checkbox.checked
                        : x.selected !== false)
                    .map(x => x.serviceId);

                selectItems(ids);
            });

            selectCell.appendChild(checkbox);

            const imageCell = row.insertCell();
            const image = document.createElement("img");

            image.src = item.image;
            image.alt = item.name;
            image.style.cssText =
                "width:55px;height:55px;object-fit:cover;border-radius:6px";

            imageCell.appendChild(image);

            const nameCell = cell(row, item.name);

            const shop = document.createElement("small");
            shop.textContent = item.shopName;
            shop.style.cssText = "display:block;color:#64748b;margin-top:5px";

            nameCell.appendChild(shop);

            cell(row, formatMoney(item.unitPrice));

            const qtyCell = row.insertCell();

            const minus = button("-", "qty-btn",
                () => updateQuantity(index, -1));

            const plus = button("+", "qty-btn",
                () => updateQuantity(index, 1));

            const qty = document.createElement("span");
            qty.textContent = " " + item.quantity + " ";

            qtyCell.append(minus, qty, plus);

            cell(row, formatMoney(item.totalPrice));

            row.insertCell().appendChild(
                button("Xóa", "btn-remove",
                    () => removeCartItem(index))
            );
        });

        const total = document.querySelector("#total-price")
            || document.querySelector("#cart-total");

        const selectedCount = cart.filter(
            x => x.selected !== false).length;

        const countLabel = document.querySelector(
            "#cart-selected-count");

        if (countLabel)
            countLabel.textContent =
                "Đã chọn " + selectedCount +
                "/" + cart.length + " dịch vụ";

        const selectAll = document.querySelector(
            "#cart-select-all");

        if (selectAll) {
            selectAll.checked =
                cart.length > 0 &&
                selectedCount === cart.length;

            selectAll.indeterminate =
                selectedCount > 0 &&
                selectedCount < cart.length;

            selectAll.onchange = () => {
                selectItems(selectAll.checked
                    ? cart.map(x => x.serviceId)
                    : []);
            };
        }

        if (total)
            total.textContent = formatMoney(subtotal);
    }

    function selectItems(ids) {
        const controls = document.querySelectorAll(
            "#cart-table input, #cart-table button, #checkout-button");

        controls.forEach(x => x.disabled = true);

        return run(async () => {
            try {
                applyCart(await api("/select", ids));
            } catch (error) {
                renderCartPage();
                throw error;
            } finally {
                document.querySelectorAll(
                    "#cart-table input, #cart-table button"
                ).forEach(x => x.disabled = false);
            }
        });
    }

    function run(action) {
        queue = queue.then(action).catch(error => {
            alert(error.message);
        });

        return queue;
    }

    async function resolveService(productId) {
        const services = await api("/services");

        if (/^\d+$/.test(String(productId))) {
            return services.find(s =>
                s.serviceId === Number(productId));
        }

        const product = (window.products || []).find(p =>
            String(p.id) === String(productId));

        const names = [
            ...(aliases[productId] || []),
            product?.name
        ].filter(Boolean).map(normalize);

        const matches = services.filter(s =>
            names.includes(normalize(s.serviceName)));

        if (matches.length !== 1) {
            throw new Error(
                "Dịch vụ chưa có dữ liệu hoặc cần chọn tiệm cung cấp."
            );
        }

        return matches[0];
    }

    function addToCart(productId, quantity = 1) {
        return run(async () => {
            const service = await resolveService(productId);

            if (!service)
                throw new Error("Dịch vụ chưa có trong hệ thống.");

            applyCart(await api("/add", {
                serviceId: service.serviceId,
                quantity: Number(quantity)
            }));

            alert("Đã thêm " + service.serviceName + " vào giỏ hàng!");
        });
    }

    function updateQuantity(index, delta) {
        const id = cart[index]?.serviceId;

        return run(async () => {
            const item = cart.find(x => x.serviceId === id);
            if (!item) return;

            const quantity = Math.round(
                (item.quantity + delta) * 100
            ) / 100;

            if (quantity <= 0) {
                applyCart(await api("/remove", {
                    serviceId: id
                }));
            } else {
                applyCart(await api("/update", {
                    serviceId: id,
                    quantity: quantity
                }));
            }
        });
    }

    function removeCartItem(index) {
        const id = cart[index]?.serviceId;

        return run(async () => {
            if (!id) return;

            applyCart(await api("/remove", {
                serviceId: id
            }));
        });
    }

    window.getCart = getCart;
    window.loadCart = getCart;
    window.addToCart = addToCart;
    window.updateCartBadge = updateCartBadge;
    window.renderCartPage = renderCartPage;
    window.renderCart = renderCartPage;
    window.updateQuantity = updateQuantity;
    window.changeQuantity = updateQuantity;
    window.removeCartItem = removeCartItem;
    window.removeItem = removeCartItem;
    window.formatMoney = formatMoney;

    document.addEventListener("DOMContentLoaded", () => {
        run(async () => applyCart(await api()));
    });
})();
