document.addEventListener("DOMContentLoaded", () => {
    const input = document.getElementById("detail-quantity");
    const total = document.getElementById("detail-estimate");

    if (!input || !total) return;

    const price = Number(total.dataset.price);

    function update() {
        const qty = Math.min(100, Math.max(1,
            Math.floor(Number(input.value) || 1)));

        input.value = qty;

        total.textContent =
            (price * qty).toLocaleString("vi-VN") + " đ";
    }

    document.getElementById("qty-minus")
        .addEventListener("click", () => {
            input.value = Number(input.value) - 1;
            update();
        });

    document.getElementById("qty-plus")
        .addEventListener("click", () => {
            input.value = Number(input.value) + 1;
            update();
        });

    input.addEventListener("change", update);

    update();
});
