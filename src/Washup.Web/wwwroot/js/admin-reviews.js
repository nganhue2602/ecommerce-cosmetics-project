document.addEventListener("DOMContentLoaded", () => {
    const search = document.getElementById("adminReviewSearch");
    const count = document.getElementById("adminReviewCount");
    const empty = document.getElementById("adminNoResults");

    const rows = Array.from(
        document.querySelectorAll(".moderation-table tbody tr")
    );

    const normalize = value => value
        .toLowerCase()
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "")
        .replace(/đ/g, "d");

    function filterReviews() {
        const keyword = normalize(search?.value.trim() || "");
        let visible = 0;

        rows.forEach(row => {
            const match = normalize(row.textContent).includes(keyword);
            row.hidden = !match;

            if (match) visible++;
        });

        if (count) {
            count.textContent =
                `${visible}/${rows.length} đánh giá`;
        }

        if (empty) {
            empty.hidden = visible !== 0 || rows.length === 0;
        }
    }

    search?.addEventListener("input", filterReviews);
    filterReviews();

    document.querySelectorAll(".moderation-actions form")
        .forEach(form => {
            form.addEventListener("submit", event => {
                const action =
                    form.querySelector("button")?.textContent.trim();

                if (!window.confirm(
                    `Bạn có chắc muốn ${action?.toLowerCase()} đánh giá này?`
                )) {
                    event.preventDefault();
                }
            });
        });
});
