document.addEventListener("DOMContentLoaded", () => {
    const input = document.getElementById("reviewImages");
    const preview = document.getElementById("reviewImagePreview");
    const count = document.getElementById("reviewImageCount");
    const error = document.getElementById("reviewImageError");
    const clear = document.getElementById("clearReviewImages");

    if (!input || !preview || !count || !error || !clear)
        return;

    const allowed = ["image/jpeg", "image/png", "image/webp"];
    const maxSize = 5 * 1024 * 1024;

    let selected = [];
    let urls = [];

    function render() {
        urls.forEach(url => URL.revokeObjectURL(url));
        urls = [];
        preview.replaceChildren();

        const transfer = new DataTransfer();

        selected.forEach((file, index) => {
            transfer.items.add(file);

            const card = document.createElement("div");
            card.className = "upload-preview-card";

            const image = document.createElement("img");
            const url = URL.createObjectURL(file);
            urls.push(url);

            image.src = url;
            image.alt = file.name;

            const remove = document.createElement("button");
            remove.type = "button";
            remove.textContent = "×";
            remove.setAttribute("aria-label", "Xóa ảnh " + file.name);

            remove.addEventListener("click", () => {
                selected.splice(index, 1);
                error.textContent = "";
                render();
            });

            card.append(image, remove);
            preview.appendChild(card);
        });

        input.files = transfer.files;
        count.textContent = `Đã chọn ${selected.length}/5 ảnh`;
        clear.hidden = selected.length === 0;
    }

    input.addEventListener("change", () => {
        error.textContent = "";

        for (const file of Array.from(input.files)) {
            if (!allowed.includes(file.type)) {
                error.textContent = "Chỉ chấp nhận JPG, PNG, WEBP.";
                continue;
            }

            if (file.size <= 0 || file.size > maxSize) {
                error.textContent = "Ảnh không được vượt quá 5 MB.";
                continue;
            }

            if (selected.length >= 5) {
                error.textContent = "Chỉ được chọn tối đa 5 ảnh.";
                break;
            }

            if (!selected.some(x =>
                x.name === file.name &&
                x.size === file.size &&
                x.lastModified === file.lastModified)) {
                selected.push(file);
            }
        }

        render();
    });

    clear.addEventListener("click", () => {
        selected = [];
        error.textContent = "";
        render();
    });
});
