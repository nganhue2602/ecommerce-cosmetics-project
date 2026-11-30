document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".helpful-form")
        .forEach(form => {

        form.addEventListener("submit", async event => {
            event.preventDefault();

            const button =
                form.querySelector(".helpful-button");

            const count =
                form.querySelector(".helpful-count");

            const message =
                form.querySelector(".helpful-message");

            button.disabled = true;
            message.textContent = "";

            try {
                const response = await fetch(form.action, {
                    method: "POST",
                    body: new FormData(form),
                    credentials: "same-origin"
                });

                if (response.redirected) {
                    window.location.href = response.url;
                    return;
                }

                if (!response.ok)
                    throw new Error("Không thể cập nhật bình chọn.");

                const data = await response.json();

                count.textContent = data.count;

                button.classList.toggle(
                    "is-voted", data.voted);

                button.setAttribute(
                    "aria-pressed", String(data.voted));

                message.textContent = data.voted
                    ? "Đã bình chọn hữu ích."
                    : "Đã hủy bình chọn.";

            } catch (error) {
                message.textContent =
                    "Không thể cập nhật. Vui lòng thử lại.";
            } finally {
                button.disabled = false;
            }
        });
    });
});
