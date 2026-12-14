(function () {
    const home = document.querySelector(".marketplace-home");

    if (!home) return;

    const key = "washup-saved-vouchers";

    function readSaved() {
        try {
            const data = JSON.parse(
                localStorage.getItem(key) || "[]"
            );

            return Array.isArray(data) ? data : [];
        } catch {
            return [];
        }
    }

    function decorateArrows() {
        home.querySelectorAll("a").forEach(link => {

            if (link.querySelector(".market-arrow-icon"))
                return;

            let found = false;

            Array.from(link.childNodes).forEach(node => {
                if (node.nodeType === Node.TEXT_NODE &&
                    /[→↗←]/.test(node.textContent)) {

                    node.textContent = node.textContent
                        .replace(/[→↗←]/g, "")
                        .trim();

                    found = true;
                }
            });

            if (!found) return;

            const arrow = document.createElement("span");

            arrow.className = "market-arrow-icon";
            arrow.setAttribute("aria-hidden", "true");

            arrow.innerHTML =
                '<svg viewBox="0 0 24 24" fill="none" ' +
                'stroke="currentColor" stroke-width="2" ' +
                'stroke-linecap="round" stroke-linejoin="round">' +
                '<path d="M5 12h14M12 5l7 7-7 7"/>' +
                '</svg>';

            link.appendChild(arrow);
        });
    }

    function decorateVouchers() {
        document.querySelectorAll(
            "#home-voucher-list .home-voucher-item"
        ).forEach(card => {

            if (card.querySelector(".market-save-voucher"))
                return;

            const codeElement = card.querySelector("span");

            if (!codeElement) return;

            const code = codeElement.textContent
                .replace(/^Mã:\s*/i, "")
                .trim();

            if (!code) return;

            const button = document.createElement("button");

            button.type = "button";
            button.className = "market-save-voucher";

            function refresh() {
                const saved = readSaved().includes(code);

                button.textContent = saved
                    ? "Đã lưu mã"
                    : "Lưu mã";

                button.classList.toggle("is-saved", saved);

                button.setAttribute(
                    "aria-pressed", String(saved)
                );
            }

            button.addEventListener("click", () => {
                let codes = readSaved();

                if (codes.includes(code)) {
                    codes = codes.filter(x => x !== code);
                } else {
                    codes.push(code);
                }

                try {
                    localStorage.setItem(
                        key, JSON.stringify(codes)
                    );

                    refresh();
                } catch {
                    alert("Không thể lưu mã trên trình duyệt này.");
                }
            });

            refresh();
            card.appendChild(button);
        });
    }

    function update() {
        decorateArrows();
        decorateVouchers();
    }

    const observer = new MutationObserver(update);

    observer.observe(home, {
        childList: true,
        subtree: true
    });

    update();
})();
