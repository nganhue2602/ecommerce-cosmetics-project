/* WASHUP - TN02: Dynamic Homepage */

(function () {

    'use strict';

    const fallbackImage =
        '/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg';

    const illustrations = {
        'giat say quan ao': fallbackImage,

        'giat hap':
            'https://images.unsplash.com/photo-1598033129183-c4f50c736f10?auto=format&fit=crop&w=700&q=80',

        'giat chan men':
            'https://images.unsplash.com/photo-1631049307264-da0ec9d70304?auto=format&fit=crop&w=700&q=80',

        've sinh giay':
            'https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=700&q=80'
    };

    function normalize(value) {
        return String(value || '')
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .replace(/Đ/g, 'D')
            .toLowerCase()
            .trim();
    }

    function formatPrice(price) {
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND'
        }).format(price);
    }

    function getImage(service) {

        if (service.imageUrl) {
            return service.imageUrl;
        }

        const name = normalize(service.name);

        const key = Object.keys(illustrations).find(
            item => name === item ||
                name.startsWith(item + ' ')
        );

        return illustrations[key] || fallbackImage;
    }

    function createElement(tag, className, text) {

        const element = document.createElement(tag);

        if (className) {
            element.className = className;
        }

        if (text !== undefined) {
            element.textContent = text;
        }

        return element;
    }

    function createServiceCard(service) {

        const card = createElement(
            'article',
            'product-card'
        );

        const detailUrl = '/Services/Detail/' +
            encodeURIComponent(service.id);

        const imageLink = createElement(
            'a',
            'product-image-link'
        );

        imageLink.href = detailUrl;

        const image = document.createElement('img');

        image.src = getImage(service);
        image.alt = service.name;
        image.loading = 'lazy';

        image.onerror = function () {
            image.onerror = null;
            image.src = fallbackImage;
        };

        imageLink.appendChild(image);

        const info = createElement(
            'div',
            'product-info'
        );

        const category = createElement(
            'span',
            'product-category',
            service.category || 'Chưa phân loại'
        );

        const title = createElement(
            'h3',
            '',
            service.name
        );

        const shop = createElement(
            'p',
            'product-shop'
        );

        const shopLabel = createElement(
            'strong',
            '',
            'Tiệm cung cấp: '
        );

        shop.append(
            shopLabel,
            document.createTextNode(
                service.shopName || 'Chưa cập nhật'
            )
        );

        const rating = createElement(
            'p',
            'home-rating',
            service.rating == null
                ? 'Chưa có đánh giá'
                : '★ ' +
                    Number(service.rating).toFixed(2) +
                    '/5 (' +
                    Number(service.reviewCount || 0) +
                    ' đánh giá)'
        );

        const description = createElement(
            'p',
            'product-description',
            service.description || ''
        );

        info.append(
            category,
            title,
            shop,
            rating,
            description
        );

        if (service.processingTime != null &&
            String(service.processingTime).trim() !== '') {

            const time = String(
                service.processingTime
            ).trim();

            const displayTime = /^\d+(\.\d+)?$/.test(time)
                ? time + ' giờ'
                : time;

            info.appendChild(
                createElement(
                    'p',
                    'home-service-meta',
                    'Thời gian xử lý: ' + displayTime
                )
            );
        }

        const bottom = createElement(
            'div',
            'product-bottom'
        );

        const price = createElement(
            'p',
            'product-price',
            formatPrice(service.price)
        );

        if (service.unit) {
            price.appendChild(
                createElement(
                    'span',
                    '',
                    ' / ' + service.unit
                )
            );
        }

        const actions = createElement(
            'div',
            'home-card-actions'
        );

        const addButton = createElement(
            'button',
            'home-add-cart',
            '+ Thêm giỏ'
        );

        addButton.type = 'button';

        addButton.addEventListener(
            'click',
            async function () {

                if (typeof window.addToCart !== 'function') {
                    alert('Giỏ hàng chưa sẵn sàng.');
                    return;
                }

                addButton.disabled = true;
                addButton.textContent = 'Đang thêm...';

                try {

                    await window.addToCart(
                        Number(service.id)
                    );

                } catch (error) {

                    alert(error.message);

                } finally {

                    addButton.disabled = false;
                    addButton.textContent = '+ Thêm giỏ';

                }

            }
        );

        const detail = createElement(
            'a',
            'product-link',
            'Xem chi tiết →'
        );

        detail.href = detailUrl;

        actions.append(addButton, detail);

        bottom.append(price, actions);

        info.appendChild(bottom);

        card.append(imageLink, info);

        return card;
    }

    function renderServices(
        listId,
        statusId,
        services,
        emptyMessage
    ) {

        const list = document.getElementById(listId);
        const status = document.getElementById(statusId);

        if (!list || !status) return;

        list.replaceChildren();

        services.forEach(service => {

            list.appendChild(
                createServiceCard(service)
            );

        });

        status.hidden = services.length > 0;

        if (services.length === 0) {
            status.textContent = emptyMessage;
        }

    }
async function loadHomePromotions() {

    const list = document.getElementById(
        'home-voucher-list'
    );

    if (!list) return;

    try {

        const response = await fetch(
            '/api/catalog/promotions',
            { cache: 'no-store' }
        );

        if (!response.ok) {
            throw new Error('Cannot load promotions');
        }

        const vouchers = await response.json();

        list.replaceChildren();

        if (!vouchers.length) {
            list.textContent =
                'Hiện chưa có mã ưu đãi khả dụng.';
            return;
        }

        vouchers.forEach(voucher => {

            const item = createElement(
                'div',
                'home-voucher-item'
            );

            let discount;

            switch (voucher.discountType) {

                case 'Percentage':
                    discount = 'Giảm ' +
                        voucher.discountValue + '%';
                    break;

                case 'FixedAmount':
                    discount = 'Giảm ' +
                        formatPrice(voucher.discountValue);
                    break;

                case 'FreeShipping':
                    discount = 'Ưu đãi phí vận chuyển';
                    break;

                default:
                    discount = voucher.name;
            }

            const title = createElement(
                'strong',
                '',
                discount
            );

            const code = createElement(
                'span',
                '',
                'Mã: ' + voucher.code
            );

            const condition = createElement(
                'small',
                '',
                'Đơn tối thiểu: ' +
                formatPrice(voucher.minOrderAmount)
            );

            item.append(title, code, condition);

            if (voucher.maxDiscountAmount > 0) {
                item.appendChild(
                    createElement(
                        'small',
                        '',
                        'Giảm tối đa: ' +
                        formatPrice(voucher.maxDiscountAmount)
                    )
                );
            }

            const expiry = new Date(voucher.endDate);

            item.appendChild(
                createElement(
                    'small',
                    '',
                    'Hạn dùng: ' +
                    expiry.toLocaleDateString('vi-VN')
                )
            );

            list.appendChild(item);

        });

    } catch (error) {

        console.error('WASHUP Promotions:', error);

        list.textContent =
            'Chưa thể tải ưu đãi. Vui lòng thử lại sau.';

    }
}

    async function initializeHome() {
loadHomePromotions();
        try {

            const response = await fetch(
                '/api/catalog/services',
                { cache: 'no-store' }
            );

            if (!response.ok) {
                throw new Error(
                    'Không thể tải danh sách dịch vụ.'
                );
            }

            const services = await response.json();

            if (!Array.isArray(services)) {
                throw new Error(
                    'Dữ liệu dịch vụ không hợp lệ.'
                );
            }

            // Dich vu noi bat: chon toi da 3 dich vu
            // theo so luot danh gia da duyet.

            const featured = [...services]
                .sort((a, b) =>
                    Number(b.reviewCount || 0) -
                    Number(a.reviewCount || 0) ||
                    (b.rating ?? -1) - (a.rating ?? -1)
                )
                .slice(0, 10);

            // Dich vu danh gia cao: chi chon dich vu
            // co diem trung binh tu 4 sao tro len.
const bestSelling = [...services]
    .sort((a, b) =>
        Number(b.soldCount || 0) -
        Number(a.soldCount || 0) ||
        Number(b.reviewCount || 0) -
        Number(a.reviewCount || 0) ||
        Number(b.rating || 0) -
        Number(a.rating || 0)
    )
    .slice(0, 10);

renderServices(
    'home-selling-list',
    'home-selling-status',
    bestSelling,
    'Chưa có dữ liệu bán hàng.'
);
            const topRated = services
                .filter(service =>
                    service.rating != null &&
                    Number(service.rating) >= 4 &&
                    Number(service.reviewCount) > 0
                )
                .sort((a, b) =>
                    Number(b.rating) - Number(a.rating) ||
                    Number(b.reviewCount) -
                    Number(a.reviewCount)
                )
                .slice(0, 10);

            renderServices(
                'home-featured-list',
                'home-featured-status',
                featured,
                'Hiện chưa có dịch vụ nổi bật.'
            );

            renderServices(
                'home-rated-list',
                'home-rated-status',
                topRated,
                'Hiện chưa có dịch vụ đạt từ 4 sao.'
            );

        } catch (error) {

            console.error('WASHUP Home:', error);

            [
    'home-featured-status',
    'home-rated-status',
    'home-selling-status'
].forEach(id => {

                const status =
                    document.getElementById(id);

                if (status) {
                    status.hidden = false;
                    status.textContent =
                        'Không tải được dữ liệu. ' +
                        'Vui lòng tải lại trang.';
                }

            });

        }

    }

    if (document.readyState === 'loading') {

        document.addEventListener(
            'DOMContentLoaded',
            initializeHome
        );

    } else {

        initializeHome();

    }

})();
