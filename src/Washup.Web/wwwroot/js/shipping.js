
// WASHUP - Shipping Module - Quynh Nhu

document.addEventListener("DOMContentLoaded", function () {

    const amountInput = document.getElementById("serviceAmount");
    const servicePrice = document.getElementById("servicePrice");
    const shippingFee = document.getElementById("shippingFee");
    const totalAmount = document.getElementById("totalAmount");
    const promotion = document.getElementById("shippingPromotion");
    const pickupDate = document.getElementById("PickupDate");

    if (!amountInput) return;

    const formatter = new Intl.NumberFormat("vi-VN");

    const voucherInput = document.getElementById("voucherPreview");
    const voucherButton = document.getElementById("applyVoucherPreview");
    const voucherMessage = document.getElementById("voucherMessage");
    const voucherDiscount = document.getElementById("voucherDiscount");

    let activeRequest;
    let appliedCode = "";

    function formatMoney(amount) {
        return formatter.format(amount) + " đ";
    }

    function showUnavailable(message) {
        servicePrice.textContent = "—";
        shippingFee.textContent = "—";
        totalAmount.textContent = "—";
        voucherDiscount.textContent = "—";
        voucherMessage.textContent = "";

        promotion.classList.remove("is-free");
        promotion.textContent = message;
    }

    // Gọi API để tính phí giao nhận
    async function calculateShipping() {

        if (activeRequest) {
            activeRequest.abort();
        }

        const amount = Number(amountInput.value);

        if (!Number.isFinite(amount) ||
            amount <= 0 ||
            amount > 100000000) {

            showUnavailable(
                "Vui lòng nhập giá trị dịch vụ hợp lệ."
            );

            return;
        }

        const request = new AbortController();
        activeRequest = request;

        showUnavailable("Đang tính phí giao nhận...");

        try {

            const query = new URLSearchParams({ serviceAmount: amount });
            if (appliedCode) query.set("voucherCode", appliedCode);

            const response = await fetch(
                "/Shipping/CalculateFee?" + query,
                { signal: request.signal }
            );

            if (!response.ok) {
                throw new Error("Không thể tính phí.");
            }

            const data = await response.json();

            if (request.signal.aborted) return;

            servicePrice.textContent =
                formatMoney(data.serviceAmount);

            shippingFee.textContent =
                data.freeShipping
                    ? "Miễn phí"
                    : formatMoney(data.shippingFee);

            totalAmount.textContent =
                formatMoney(data.totalAmount);

            voucherDiscount.textContent = formatMoney(data.discount);
            voucherMessage.textContent = data.voucherMessage ||
                (data.voucherApplied ? "Đã áp dụng mã " + appliedCode.toUpperCase() + "." : "");

            if (data.freeShipping) {

                promotion.classList.add("is-free");

                promotion.textContent =
                    "Chúc mừng! Đơn hàng của bạn được miễn phí giao nhận.";

            } else {

                promotion.classList.remove("is-free");

                const remaining = 300000 - amount;

                promotion.textContent =
                    "Thêm " + formatMoney(remaining) +
                    " để được miễn phí giao nhận.";
            }

        } catch (error) {

            if (error.name === "AbortError") return;

            showUnavailable(
                "Không thể tính phí. Vui lòng thử lại."
            );
        }
    }

    // Tự động cập nhật phí khi thay đổi giá trị dịch vụ
    amountInput.addEventListener("input", calculateShipping);

    voucherButton.addEventListener("click", () => {
        appliedCode = voucherInput.value.trim();
        calculateShipping();
    });

    voucherInput.addEventListener("input", () => {
        if (!appliedCode) return;
        appliedCode = "";
        calculateShipping();
    });

    voucherInput.addEventListener("keydown", event => {
        if (event.key !== "Enter") return;
        event.preventDefault();
        voucherButton.click();
    });

    // Không cho chọn ngày trong quá khứ
    if (pickupDate) {

        const today = new Intl.DateTimeFormat("en-CA", {
            timeZone: "Asia/Ho_Chi_Minh",
            year: "numeric",
            month: "2-digit",
            day: "2-digit"
        }).formatToParts(new Date());

        const getPart = type =>
            today.find(part => part.type === type).value;

        pickupDate.min =
            getPart("year") + "-" +
            getPart("month") + "-" +
            getPart("day");
    }

    // Tính phí khi vừa mở trang
    calculateShipping();

});
