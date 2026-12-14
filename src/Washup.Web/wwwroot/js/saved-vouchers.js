(function () {
    let codes;

    try {
        codes = JSON.parse(
            localStorage.getItem(
                "washup-saved-vouchers"
            ) || "[]"
        );
    } catch {
        return;
    }

    if (!Array.isArray(codes) || !codes.length)
        return;

    const main = document.querySelector("main");

    if (!main) return;

    const panel = document.createElement("section");

    panel.className = "container";
    panel.style.cssText =
        "padding:20px;margin-block:20px;" +
        "background:#f5f8fd;border-radius:14px;";

    const title = document.createElement("h3");

    title.textContent = "Voucher đã lưu";

    panel.appendChild(title);

    const row = document.createElement("div");

    row.style.cssText =
        "display:flex;flex-wrap:wrap;" +
        "gap:10px;margin-top:14px;";

    codes.forEach(code => {

        const button = document.createElement("button");

        button.type = "button";
        button.className = "btn btn-secondary";
        button.textContent = code + " · Sao chép";

        button.addEventListener("click", async () => {

            try {
                await navigator.clipboard.writeText(code);

                button.textContent =
                    code + " · Đã sao chép";

            } catch {
                window.prompt("Sao chép mã voucher:", code);
            }
        });

        row.appendChild(button);
    });

    panel.appendChild(row);
    main.prepend(panel);
})();
