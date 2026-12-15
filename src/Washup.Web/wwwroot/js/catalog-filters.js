/* WASHUP - TN04, TN05, TN06: Search, Filter, Sorting */

(function () {
    'use strict';

    function normalizeText(value) {
        return String(value ?? '')
            .normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '')
            .replace(/đ/g, 'd')
            .replace(/Đ/g, 'D')
            .toLocaleLowerCase('vi')
            .trim();
    }

    function createControl(tag, id, labelText) {
        const field = document.createElement('div');
        field.className = 'catalog-field';

        const label = document.createElement('label');
        label.htmlFor = id;
        label.textContent = labelText;

        const control = document.createElement(tag);
        control.id = id;
        control.className =
            tag === 'select' ? 'catalog-select' : 'catalog-input';

        field.append(label, control);

        return { field, control };
    }

    function addOption(select, value, label) {
        const option = document.createElement('option');
        option.value = value;
        option.textContent = label;
        select.appendChild(option);
    }

    function initCatalogFilters() {
        const grid = document.getElementById('products-list');

        if (!grid || document.getElementById('catalog-toolbar')) {
            return;
        }

        const products = window.catalogServices || [];

        const toolbar = document.createElement('div');
        toolbar.id = 'catalog-toolbar';
        toolbar.className = 'catalog-toolbar';

        // Tìm kiếm
        const search = createControl(
            'input', 'catalog-search', 'Tìm kiếm dịch vụ'
        );

        search.control.type = 'search';

        const requestedKeyword = new URLSearchParams(
            window.location.search
        ).get('q');

        if (requestedKeyword) {
            search.control.value = requestedKeyword;
        }
        search.control.placeholder = 'Ví dụ: giặt, ủi, giày...';

        // Bộ lọc 1: Danh mục
        const category = createControl(
            'select', 'catalog-category', 'Danh mục'
        );

        addOption(category.control, '', 'Tất cả danh mục');

        [...new Set(products.map(p => p.category))]
            .sort((a, b) => a.localeCompare(b, 'vi'))
            .forEach(value => {
                addOption(category.control, value, value);
            });

        // Bộ lọc 2: Khoảng giá
        const price = createControl(
            'select', 'catalog-price', 'Khoảng giá'
        );

        [
            ['', 'Tất cả mức giá'],
            ['under50', 'Dưới 50.000đ'],
            ['50to100', '50.000đ – dưới 100.000đ'],
            ['100plus', 'Từ 100.000đ']
        ].forEach(([value, label]) => {
            addOption(price.control, value, label);
        });

        // Bộ lọc 3: Cửa hàng
        const shop = createControl(
            'select', 'catalog-shop', 'Tiệm giặt'
        );

        addOption(shop.control, '', 'Tất cả tiệm');

        const shops = new Map(
            products.map(p => [String(p.shopId), p.shopName])
        );

        shops.forEach((name, id) => {
            addOption(shop.control, id, name);
        });

        const requestedShop = new URLSearchParams(
            window.location.search
        ).get('shopId');

        if (requestedShop &&
            shops.has(requestedShop)) {
            shop.control.value = requestedShop;
        }

        // Bộ lọc 4: Thời gian xử lý
        const processing = createControl(
            'select', 'catalog-processing', 'Thời gian xử lý'
        );

       addOption(processing.control, '', 'Tất cả thời gian');
addOption(processing.control, '4', 'Trong vòng 4 giờ');
addOption(processing.control, '12', 'Trong vòng 12 giờ');
addOption(processing.control, '24', 'Trong vòng 24 giờ');
addOption(processing.control, '48', 'Trong vòng 48 giờ');
addOption(processing.control, '72', 'Trong vòng 72 giờ');

        const hasProcessingTime = products.some(
            p => p.processingTime != null &&
                 Number.isFinite(Number(p.processingTime))
        );

        if (!hasProcessingTime) {
            processing.control.disabled = true;
            processing.control.options[0].textContent =
                'Chờ cập nhật dữ liệu';
        }

        // Bộ lọc 5: Điểm đánh giá
        const rating = createControl(
            'select', 'catalog-rating', 'Điểm đánh giá'
        );

        [
            ['', 'Tất cả đánh giá'],
            ['5', 'Từ 5 sao'],
            ['4', 'Từ 4 sao'],
            ['3', 'Từ 3 sao'],
            ['2', 'Từ 2 sao'],
            ['1', 'Từ 1 sao']
        ].forEach(([value, label]) => {
            addOption(rating.control, value, label);
        });

        // Sắp xếp
        const sort = createControl(
            'select', 'catalog-sort', 'Sắp xếp'
        );

        [
            ['', 'Thứ tự mặc định'],
            ['asc', 'Giá thấp đến cao'],
            ['desc', 'Giá cao đến thấp'],
            ['rating', 'Điểm đánh giá cao nhất'],
            ['reviews', 'Nhiều đánh giá nhất'],
            ['name', 'Tên dịch vụ A–Z']
        ].forEach(([value, label]) => {
            addOption(sort.control, value, label);
        });

        const resetWrap = document.createElement('div');
        resetWrap.className = 'catalog-reset-wrap';

        const reset = document.createElement('button');
        reset.type = 'button';
        reset.className = 'catalog-reset';
        reset.textContent = 'Xóa bộ lọc';

        resetWrap.appendChild(reset);

        toolbar.append(
            search.field,
            category.field,
            price.field,
            shop.field,
            processing.field,
            rating.field,
            sort.field,
            resetWrap
        );

        grid.before(toolbar);

        const summary = document.createElement('p');
        summary.className = 'catalog-result-count';
        summary.setAttribute('role', 'status');
        summary.setAttribute('aria-live', 'polite');

        grid.before(summary);

        function applyFilters() {
            const keyword = normalizeText(search.control.value);
            const selectedPrice = price.control.value;

            let result = products.filter(product => {
                const matchesSearch =
                    normalizeText(product.name).includes(keyword) ||
                    normalizeText(product.description).includes(keyword) || normalizeText(product.shopName).includes(keyword);

                const matchesCategory =
                    !category.control.value ||
                    product.category === category.control.value;

                const matchesShop =
                    !shop.control.value ||
                    String(product.shopId) === shop.control.value;

                let matchesPrice = true;

                if (selectedPrice === 'under50') {
                    matchesPrice = product.price < 50000;
                } else if (selectedPrice === '50to100') {
                    matchesPrice =
                        product.price >= 50000 &&
                        product.price < 100000;
                } else if (selectedPrice === '100plus') {
                    matchesPrice = product.price >= 100000;
                }

                const matchesRating =
                    !rating.control.value ||
                    (product.rating !== null &&
                     product.rating >= Number(rating.control.value));

                const matchesProcessing =
                    !processing.control.value ||
                    (product.processingTime != null &&
                     Number(product.processingTime) <=
                        Number(processing.control.value));

                return matchesSearch &&
                    matchesCategory &&
                    matchesShop &&
                    matchesPrice &&
                    matchesRating &&
                    matchesProcessing;
            });

            switch (sort.control.value) {
                case 'asc':
                    result.sort((a, b) => a.price - b.price);
                    break;

                case 'desc':
                    result.sort((a, b) => b.price - a.price);
                    break;

                case 'rating':
                    result.sort((a, b) =>
                        (b.rating ?? -1) - (a.rating ?? -1));
                    break;

                case 'reviews':
                    result.sort((a, b) =>
                        b.reviewCount - a.reviewCount);
                    break;

                case 'name':
                    result.sort((a, b) =>
                        a.name.localeCompare(b.name, 'vi'));
                    break;
            }

            renderProducts(result);

            summary.textContent =
                'Hiển thị ' + result.length +
                ' / ' + products.length + ' dịch vụ';
        }

        search.control.addEventListener('input', applyFilters);

        [
            category, price, shop, processing, rating, sort
        ].forEach(item => {
            item.control.addEventListener('change', applyFilters);
        });

        reset.addEventListener('click', function () {
            [
                search, category, price, shop,
                processing, rating, sort
            ].forEach(item => {
                item.control.value = '';
            });

            applyFilters();
            search.control.focus();
        });

        applyFilters();
    }

    document.addEventListener(
        'washup:catalog-ready',
        initCatalogFilters
    );
})();
