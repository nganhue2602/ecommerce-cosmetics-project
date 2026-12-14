(function () {
    const root = document.getElementById("washup-chat");
    if (!root) return;

    const threads = document.getElementById("chat-threads");
    const messages = document.getElementById("chat-messages");
    const name = document.getElementById("chat-name");
    const form = document.getElementById("chat-form");
    const input = document.getElementById("chat-input");
    const send = document.getElementById("chat-send");
    const error = document.getElementById("chat-error");

    const token = form.querySelector(
        '[name="__RequestVerificationToken"]'
    ).value;

    let shopId = Number(root.dataset.shop);
    let customerId = Number(root.dataset.customer);
    let lastId = 0;
    let loading = false;
    let sending = false;
    let version = 0;

    async function get(url) {
        const response = await fetch(url, {
            cache: "no-store"
        });

        if (!response.ok) throw new Error("Request failed");

        return response.json();
    }

    async function post(url, data) {
        const body = new URLSearchParams(data);
        body.set("__RequestVerificationToken", token);

        const response = await fetch(url, {
            method: "POST",
            body
        });

        if (!response.ok) throw new Error("Request failed");
    }

    function addMessage(item) {
        const row = document.createElement("div");

        row.className = "chat-message" +
            (item.mine ? " mine" : "");

        const bubble = document.createElement("div");
        bubble.className = "chat-bubble";
        bubble.textContent = item.text;

        const time = document.createElement("small");

        time.textContent = new Date(
            item.createdAt
        ).toLocaleString("vi-VN");

        row.append(bubble, time);
        messages.appendChild(row);
    }

    async function loadMessages() {
        if (!shopId || !customerId || loading) return;

        loading = true;
        const currentVersion = version;

        try {
            const data = await get(
                "/Chat/Messages?" +
                new URLSearchParams({
                    shopId, customerId, afterId: lastId
                })
            );

            if (currentVersion !== version) return;

            name.textContent = data.name;

            const nearBottom =
                messages.scrollHeight -
                messages.scrollTop -
                messages.clientHeight < 100;

            data.messages.forEach(item => {
                if (item.id > lastId) {
                    addMessage(item);
                    lastId = item.id;
                }
            });

            if (nearBottom || lastId === 0) {
                messages.scrollTop = messages.scrollHeight;
            }

            input.disabled = false;
            send.disabled = sending;

            if (!document.hidden && lastId > 0) {
                await post("/Chat/MarkRead", {
                    shopId, customerId, lastId
                });
            }

            error.textContent = "";
        } catch {
            error.textContent =
                "Không tải được tin nhắn. Vui lòng thử lại.";
        } finally {
            loading = false;
        }
    }

    async function selectThread(item) {
        version++;
        shopId = item.shopId;
        customerId = item.customerId;
        lastId = 0;

        messages.replaceChildren();
        name.textContent = item.name;
        input.value = "";
        input.disabled = true;
        send.disabled = true;

        await loadMessages();
    }

    async function loadThreads() {
        try {
            const items = await get("/Chat/Threads");

            threads.replaceChildren();

            items.forEach(item => {
                const button = document.createElement("button");
                button.type = "button";
                button.className = "chat-thread";

                if (item.shopId === shopId &&
                    item.customerId === customerId) {
                    button.classList.add("active");
                }

                const title = document.createElement("strong");
                title.textContent = item.name;

                const preview = document.createElement("small");
                preview.textContent = item.lastMessage || "";

                button.append(title, preview);

                if (item.unread > 0) {
                    const badge = document.createElement("span");
                    badge.className = "chat-unread";
                    badge.textContent = item.unread;
                    button.appendChild(badge);
                }

                button.addEventListener("click", () =>
                    selectThread(item));

                threads.appendChild(button);
            });

            if (!items.length) {
                threads.textContent =
                    "Chưa có cuộc trò chuyện.";
            }
        } catch {
            error.textContent =
                "Không tải được danh sách trò chuyện.";
        }
    }

    form.addEventListener("submit", async event => {
        event.preventDefault();

        const content = input.value.trim();

        if (!content || sending ||
            !shopId || !customerId) return;

        sending = true;
        send.disabled = true;

        const currentVersion = version;

        try {
            await post("/Chat/Send", {
                shopId, customerId, content
            });

            if (currentVersion === version) {
                input.value = "";
            }

            await loadMessages();
            await loadThreads();

        } catch {
            error.textContent =
                "Không gửi được tin nhắn. Vui lòng thử lại.";
        } finally {
            sending = false;
            send.disabled = input.disabled;
        }
    });

    input.addEventListener("keydown", event => {
        if (event.key === "Enter" &&
            !event.shiftKey &&
            !event.isComposing) {
            event.preventDefault();
            form.requestSubmit();
        }
    });

    loadThreads();
    loadMessages();

    setInterval(async () => {
        if (document.hidden) return;

        await loadMessages();
        await loadThreads();
    }, 2500);
})();
