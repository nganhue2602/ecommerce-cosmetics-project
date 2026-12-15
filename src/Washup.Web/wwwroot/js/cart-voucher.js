(function () {
    "use strict";

    const form = document.querySelector("#cart-voucher-form");
    const input = document.querySelector("#cart-voucher-code");
    const message = document.querySelector("#cart-voucher-message");
    const shipping = document.querySelector("#cart-shipping-fee");
    const discount = document.querySelector("#cart-discount");
    const total = document.querySelector("#cart-final-total");

    if (!form || !input || !message ||
        !shipping || !discount || !total) return;

    let appliedCode = "";
    let requestId = 0;

    let checkoutReady = false;
    let validVoucherCode = "";

    const checkoutButton =
        document.querySelector("#checkout-button");

    if (checkoutButton) {
        checkoutButton.addEventListener("click", () => {
            if (!checkoutReady) return;

            window.location.href =
                "/Checkout?code=" +
                encodeURIComponent(validVoucherCode);
        });
    }

    function money(value) {
        return Number(value || 0)
            .toLocaleString("vi-VN") + " ₫";
    }

    async function refreshQuote() {
        const currentId = ++requestId;

        checkoutReady = false;

        if (checkoutButton)
            checkoutButton.disabled = true;

        try {
            const params = new URLSearchParams({
                code: appliedCode
            });

            const response = await fetch(
                "/api/cart/quote?" + params.toString(),
                {
                    credentials: "same-origin",
                    cache: "no-store"
                }
            );

            const data = await response.json();

            if (currentId !== requestId) return;

            if (!response.ok) {
                throw new Error(
                    data.message || "Không thể tính tổng tiền."
                );
            }

            validVoucherCode = data.voucherApplied
                ? appliedCode : "";

            checkoutReady = data.checkoutSupported !== false && data.subtotal > 0 &&
                (!appliedCode || data.voucherApplied);

            if (checkoutButton)
                {
                checkoutButton.disabled = !checkoutReady;

                const count = (window.getCart?.() || [])
                    .filter(x => x.selected !== false).length;

                checkoutButton.textContent =
                    "Tiến hành đặt hàng (" + count + ")";
            }

            shipping.textContent = money(data.shippingFee);
            discount.textContent = money(data.discount);
            total.textContent = money(data.totalAmount);

            message.textContent = data.message || "";

            if (data.checkoutSupported === false &&
                data.shopCount > 1) {
                message.textContent +=
                    " Đang hoàn thiện đặt hàng nhiều tiệm.";
            }

            message.style.color =
                appliedCode && !data.voucherApplied
                    ? "#dc3545"
                    : "#15803d";

            if (data.subtotal === 0) {
                appliedCode = "";
                input.value = "";
            }

        } catch (error) {
            if (currentId !== requestId) return;

            message.textContent = error.message;
            message.style.color = "#dc3545";

            shipping.textContent = "—";
            discount.textContent = "—";
            total.textContent = "—";
        }
    }

    form.addEventListener("submit", event => {
        event.preventDefault();

        appliedCode = input.value.trim().toUpperCase();
        input.value = appliedCode;

        refreshQuote();
    });

    form.addEventListener("reset", () => {
        appliedCode = "";
        refreshQuote();
    });

    document.addEventListener(
        "washup:cart-updated",
        refreshQuote
    );

    document.addEventListener(
        "DOMContentLoaded",
        refreshQuote
    );
})();
