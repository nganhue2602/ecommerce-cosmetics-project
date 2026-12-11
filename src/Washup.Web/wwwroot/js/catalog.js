/* WASHUP - TN03, TN08: Catalog Database Integration */

window.catalogServices = [];

function createCatalogCard(product) {
    const card = document.createElement('article');
    card.className = 'product-card';

    const imageLink = document.createElement('a');
    imageLink.className = 'product-image-link';
    imageLink.href = '/Services/Detail/' + encodeURIComponent(product.id);

    const img = document.createElement('img');
    img.src = product.image;
    img.alt = product.name;
    img.loading = 'lazy';
    img.onerror = function () {
        img.onerror = null;
        img.src = '/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg';
    };
    imageLink.appendChild(img);

    const info = document.createElement('div');
    info.className = 'product-info';

    const category = document.createElement('span');
    category.className = 'product-category';
    category.textContent = product.category || 'Chưa phân loại';

    const title = document.createElement('h3');
    title.textContent = product.name;

    const shop = document.createElement('p');
    shop.className = 'product-shop';

    const strong = document.createElement('strong');
    strong.textContent = 'Tiệm cung cấp: ';
    shop.append(strong, document.createTextNode(product.shopName));

    const rating = document.createElement('p');
    rating.className = 'catalog-rating';
    rating.textContent = product.rating !== null
        ? '★ ' + product.rating.toFixed(2) + '/5 (' +
            product.reviewCount + ' đánh giá)'
        : 'Chưa có đánh giá';

    const description = document.createElement('p');
    description.className = 'product-description';
    description.textContent = product.description;

    const processing = document.createElement('p');
    processing.className = 'catalog-processing';
    processing.textContent = product.processingTime != null
        ? 'Thời gian xử lý: ' + product.processingTime + ' giờ'
        : 'Thời gian xử lý: Chưa cập nhật';

    const bottom = document.createElement('div');
    bottom.className = 'product-bottom';

    const price = document.createElement('p');
    price.className = 'product-price';
    price.textContent = formatCurrency(product.price);

    if (product.unit) {
        const unit = document.createElement('span');
        unit.textContent = ' / ' + product.unit;
        price.appendChild(unit);
    }

    const actions = document.createElement('div');
    actions.className = 'product-actions-group';

    const addButton = document.createElement('button');
    addButton.type = 'button';
    addButton.className = 'btn-add-cart-card';
    addButton.textContent = '+ Thêm giỏ';

    addButton.addEventListener('click', async function () {
        if (typeof window.addToCart !== 'function') {
            alert('Giỏ hàng chưa sẵn sàng.');
            return;
        }

        addButton.disabled = true;
        addButton.textContent = 'Đang thêm...';

        try {
            await window.addToCart(product.id);
        } catch (error) {
            alert(error.message);
        } finally {
            addButton.disabled = false;
            addButton.textContent = '+ Thêm giỏ';
        }
    });

    const detail = document.createElement('a');
    detail.className = 'product-link';
    detail.href = imageLink.href;
    detail.textContent = 'Xem chi tiết →';

    actions.append(addButton, detail);
    bottom.append(price, actions);

    info.append(
        category,
        title,
        shop,
        rating,
        description,
        processing,
        bottom
    );

    card.append(imageLink, info);
    return card;
}

function renderProducts(list) {
    const grid = document.getElementById('products-list');
    const empty = document.getElementById('products-empty');

    if (!grid) return;

    grid.replaceChildren();

    list.forEach(product => {
        grid.appendChild(createCatalogCard(product));
    });

    if (empty) {
        empty.textContent = 'Hiện chưa có dịch vụ phù hợp.';
        empty.hidden = list.length !== 0;
    }
}

function normalizeCatalogName(value) {
    return String(value || '')
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .replace(/đ/g, 'd')
        .toLowerCase()
        .trim();
}

function getIllustration(service, legacyProducts) {
    if (service.imageUrl) return service.imageUrl;

    const name = normalizeCatalogName(service.name);

    const matched = legacyProducts.find(p => {
        const oldName = normalizeCatalogName(p.name);
        return oldName && name &&
            (oldName === name ||
             oldName.startsWith(name + ' ') ||
             name.startsWith(oldName + ' '));
    });

    return matched?.image ||
        '/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg';
}
// Chuan hoa thoi gian xu ly thanh so gio
function parseProcessingTime(value) {
    if (value == null) return null;

    const text = String(value).trim().toLowerCase();

    const match = text.match(
        /^(\d+(?:[.,]\d+)?)\s*(?:giờ|gio|h)?$/u
    );

    if (!match) return null;

    const hours = Number(match[1].replace(',', '.'));

    return Number.isFinite(hours) && hours > 0
        ? hours
        : null;
}
async function initializeCatalog() {
    const grid = document.getElementById('products-list');
    const empty = document.getElementById('products-empty');
    const featured = document.querySelector(
        '#best-sellers .products-grid-featured'
    );

    if (!grid) return;

    const legacyProducts = window.products || [];

    if (featured) featured.replaceChildren();

    if (empty) {
        empty.hidden = false;
        empty.textContent = 'Đang tải dịch vụ từ hệ thống...';
    }

    grid.replaceChildren();

    try {
        const response = await fetch('/api/catalog/services', {
            cache: 'no-store'
        });

        if (!response.ok) {
            throw new Error('Không thể tải danh sách dịch vụ.');
        }

        const data = await response.json();

        if (!Array.isArray(data)) {
            throw new Error('Dữ liệu dịch vụ không hợp lệ.');
        }

        window.catalogServices = data.map(service => ({
            id: Number(service.id),
            name: service.name,
            price: Number(service.price),
            description: service.description || '',
            shopId: service.shopId,
            shopName: service.shopName,
            category: service.category || 'Chưa phân loại',
            image: getIllustration(service, legacyProducts),
            unit: service.unit || null,
            processingTime: parseProcessingTime(service.processingTime),
            rating: service.rating == null
                ? null : Number(service.rating),
            reviewCount: Number(service.reviewCount || 0)
        }));

        renderProducts(window.catalogServices);

        if (featured) {
            const featuredServices = [...window.catalogServices]
                .sort((a, b) =>
                    (b.rating ?? -1) - (a.rating ?? -1) ||
                    b.reviewCount - a.reviewCount
                )
                .slice(0, 4);

            featuredServices.forEach(product => {
                featured.appendChild(createCatalogCard(product));
            });
        }

        const notes = document.querySelectorAll(
            '#best-sellers .products-note, #all-services .products-note'
        );

        notes.forEach(note => {
            if (note.id !== 'products-empty') {
                note.textContent =
                    'Giá và thông tin dịch vụ được lấy từ hệ thống. ' +
                    'Hình ảnh có thể là hình minh họa.';
            }
        });

        document.dispatchEvent(new CustomEvent(
            'washup:catalog-ready'
        ));

    } catch (error) {
        console.error('Catalog API:', error);

        if (empty) {
            empty.hidden = false;
            empty.textContent =
                'Không tải được dữ liệu. Vui lòng tải lại trang.';
        }
    }
}

document.addEventListener('DOMContentLoaded', initializeCatalog);
