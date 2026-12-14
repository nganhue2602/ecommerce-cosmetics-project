(function () {
    const root = document.querySelector(".washup-slider");
    if (!root) return;

    const slides = Array.from(
        root.querySelectorAll(".washup-slide")
    );

    const counter = root.querySelector("[data-slide-counter]");
    const pause = root.querySelector("[data-slide-pause]");

    let current = 0;
    let paused = false;

    function show(index) {
        current = (index + slides.length) % slides.length;

        slides.forEach((slide, i) => {
            slide.hidden = i !== current;
        });

        counter.textContent =
            (current + 1) + " / " + slides.length;
    }

    root.querySelector("[data-slide-prev]")
        .addEventListener("click", () => show(current - 1));

    root.querySelector("[data-slide-next]")
        .addEventListener("click", () => show(current + 1));

    function updatePause() {
        pause.textContent = paused ? "Tiếp tục" : "Tạm dừng";
    }

    pause.addEventListener("click", () => {
        paused = !paused;
        updatePause();
    });

    updatePause();

    setInterval(() => {
        if (!paused && !document.hidden) {
            show(current + 1);
        }
    }, 4000);
})();
