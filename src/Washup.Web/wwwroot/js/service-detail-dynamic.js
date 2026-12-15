/* WASHUP - TN07, TN08, TN09 */

document.addEventListener('DOMContentLoaded', async function () {

    const current = document.getElementById('current-service-data');
    if (!current) return;

    const serviceId = Number(current.dataset.id);
    const storageKey = 'washup_recently_viewed';

    if (!Number.isInteger(serviceId) || serviceId <= 0) return;

    // Ket noi Cart API cua Ngan Hue
    const cartButton = document.getElementById('detail-add-cart');

    if (cartButton) {
        cartButton.addEventListener('click', async function () {

            if (typeof window.addToCart !== 'function') {
                alert('Giỏ hàng chưa sẵn sàng.');
                return;
            }

            cartButton.disabled = true;
            cartButton.textContent = 'Đang thêm...';

            try {
                await window.addToCart(serviceId);
            } catch (error) {
                alert(error.message);
            } finally {
                cartButton.disabled = false;
                cartButton.textContent = '+ Thêm vào giỏ hàng';
            }
        });
    }

    // Luu lich su ServiceId tren trinh duyet
    let history = [];

    try {
        const stored = JSON.parse(
            localStorage.getItem(storageKey) || '[]'
        );

        if (Array.isArray(stored)) {
            history = stored.map(Number).filter(
                id => Number.isInteger(id) && id > 0
            );
        }
    } catch {
        history = [];
    }

    history = [
        serviceId,
        ...history.filter(id => id !== serviceId)
    ].slice(0, 8);

    try {
        localStorage.setItem(storageKey, JSON.stringify(history));
    } catch {
        // Website van hoat dong neu localStorage bi chan.
    }

    // Hinh anh minh hoa tam thoi
    const images = {
        'giat say quan ao':
            '/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg',
        'giat hap':
            'https://images.unsplash.com/photo-1598033129183-c4f50c736f10?auto=format&fit=crop&w=700&q=80',
        've sinh giay':
            'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=700&q=80'
    };

    function normalize(value) {
        return String(value || '')
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .toLowerCase()
            .trim();
    }

    try {
        const response = await fetch('/api/catalog/services', {
            cache: 'no-store'
        });

        if (!response.ok) {
            throw new Error('Không tải được dữ liệu dịch vụ.');
        }

        const services = await response.json();

        if (!Array.isArray(services)) return;

        const selected = services.find(
            service => Number(service.id) === serviceId
        );

        const image = document.getElementById('detail-service-image');

        if (selected && image) {
            const name = normalize(selected.name);

            const key = Object.keys(images).find(
                value => name === value ||
                    name.startsWith(value + ' ')
            );

            image.onerror = function () {
                image.onerror = null;
                image.src =
                    '/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg';
            };

            image.src = selected.imageUrl ||
                images[key] ||
                '/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg';
        }

        // Lay gia hien tai tu API, khong luu gia cu trong localStorage
        const recent = history
            .filter(id => id !== serviceId)
            .map(id => services.find(
                service => Number(service.id) === id
            ))
            .filter(Boolean)
            .slice(0, 4);

        const section = document.getElementById(
            'recently-viewed-section'
        );

        const list = document.getElementById(
            'recently-viewed-list'
        );

        if (!section || !list) return;

        list.replaceChildren();

        recent.forEach(service => {

            const card = document.createElement('a');
            card.className = 'detail-related-card';
            card.href = '/Services/Detail/' +
                encodeURIComponent(service.id);

            const name = document.createElement('strong');
            name.textContent = service.name;

            const shop = document.createElement('span');
            shop.textContent = service.shopName;

            const price = document.createElement('b');
            price.textContent = new Intl.NumberFormat('vi-VN', {
                style: 'currency',
                currency: 'VND'
            }).format(service.price);

            const link = document.createElement('span');
            link.textContent = 'Xem lại dịch vụ →';

            card.append(name, shop, price, link);
            list.appendChild(card);
        });

        section.hidden = recent.length === 0;

    } catch (error) {
        console.error('WASHUP Recently viewed:', error);
    }
});
