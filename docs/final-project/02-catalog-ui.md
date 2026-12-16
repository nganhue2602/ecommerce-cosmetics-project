# 02. Module Homepage, Catalog, Service Detail & UI/UX

**Thành viên:** Trần Thảo Nguyên

**MSSV:** 31241026813

**Phạm vi công việc:** TN01–TN11

**Nhánh thực hiện:** `thao-nguyen/catalog-filter`

**Pull Request:** [#95 - Complete TN01-TN11 Home, Catalog and Service Detail](https://github.com/nganhue2602/ecommerce-cosmetics-project/pull/95)

---

## 1. Mục tiêu

Trong quá trình hoàn thiện đồ án cuối kỳ WASHUP, tôi phụ trách phát triển và tích hợp giao diện khách hàng, trang chủ, danh mục dịch vụ, chức năng tìm kiếm, bộ lọc, sắp xếp và trang chi tiết dịch vụ.

Mục tiêu chính là chuyển đổi giao diện sử dụng dữ liệu minh họa sang giao diện tích hợp dữ liệu từ cơ sở dữ liệu SQLite thông qua ASP.NET Core MVC và Web API, đồng thời nâng cao trải nghiệm người dùng trong quá trình khám phá và lựa chọn dịch vụ.

Các công việc tập trung thực hiện gồm:

- Hoàn thiện giao diện và hệ thống điều hướng của website.
- Phát triển trang chủ với dữ liệu dịch vụ và voucher động.
- Tích hợp Catalog với cơ sở dữ liệu thông qua API.
- Xây dựng chức năng tìm kiếm không phân biệt dấu tiếng Việt.
- Tích hợp năm thuộc tính lọc và chức năng sắp xếp dịch vụ.
- Hoàn thiện trang chi tiết dựa trên ServiceId thực tế.
- Đồng bộ thao tác thêm dịch vụ vào giỏ hàng với phân hệ Cart.
- Phát triển khu vực dịch vụ liên quan và lịch sử đã xem.
- Cải thiện Responsive và các hiệu ứng tương tác UI/UX.
- Bổ sung dữ liệu SeedData phục vụ kiểm thử và trình diễn.

---

## 2. Chức năng

### 2.1. Thiết kế giao diện và điều hướng

Giao diện WASHUP được xây dựng theo hệ màu xanh navy, xanh dương và nền sáng, phù hợp với đặc điểm của nền tảng dịch vụ giặt ủi.

Các trang chức năng được tổ chức theo cấu trúc giao diện thống nhất, sử dụng HTML, CSS, JavaScript và Razor View.

Hệ thống điều hướng hỗ trợ truy cập các khu vực Trang chủ, Tiệm giặt, Dịch vụ, Giới thiệu, Tài khoản và Giỏ hàng.

Trong phiên bản tích hợp chung, nhóm tiếp tục bổ sung thanh điều hướng dành cho thiết bị di động và các liên kết đến những phân hệ liên quan.

### 2.2. Phát triển trang chủ (Homepage)

Trang chủ được phát triển theo hướng hiển thị dữ liệu động thay vì sử dụng danh sách dịch vụ cố định.

Tệp `home-dynamic.js` tiếp nhận dữ liệu từ:

- `GET /api/catalog/services`
- `GET /api/catalog/promotions`

Khu vực dịch vụ nổi bật sử dụng số lượt đánh giá đã duyệt và điểm đánh giá trung bình để xác định thứ tự hiển thị.

Khu vực dịch vụ phổ biến sử dụng `soldCount`, được tổng hợp từ số lượng dịch vụ trong các đơn hàng có trạng thái Completed.

Khu vực WASHUP SAVINGS hiển thị các voucher đang đáp ứng điều kiện truy xuất của Catalog API, bao gồm mã ưu đãi, giá trị giảm giá, điều kiện đơn hàng và thời gian hiệu lực.

API giới hạn tối đa ba voucher và sắp xếp theo thời điểm kết thúc.

Việc kiểm tra voucher khi áp dụng cho đơn hàng cụ thể được thực hiện tại phân hệ Cart và Promotion.

### 2.3. Tích hợp danh sách dịch vụ (Catalog)

Chức năng Catalog được triển khai tại `wwwroot/products.html`, kết hợp với `catalog.js` và `catalog-filters.js`.

`CatalogApiController` sử dụng Entity Framework Core để truy xuất các dịch vụ đang hoạt động thuộc những cửa hàng đang hoạt động.

Dữ liệu được trả về dưới định dạng JSON, bao gồm các trường:

| Trường dữ liệu | Ý nghĩa |
|---|---|
| id | Mã định danh dịch vụ |
| name | Tên dịch vụ |
| description | Mô tả dịch vụ |
| price | Giá dịch vụ |
| imageUrl | Đường dẫn hình ảnh |
| unit | Đơn vị tính |
| processingTime | Thời gian xử lý |
| shopId | Mã cửa hàng |
| shopName | Tên cửa hàng |
| categoryId | Mã danh mục |
| category | Tên danh mục |
| rating | Điểm đánh giá trung bình |
| reviewCount | Số lượt đánh giá Approved |
| soldCount | Tổng số lượng trong các đơn hàng Completed |

JavaScript tiếp nhận và chuẩn hóa dữ liệu, lưu trong `window.catalogServices`, sau đó tạo các thẻ dịch vụ động.

Hệ thống ưu tiên hình ảnh từ thuộc tính ImageUrl và sử dụng hình ảnh dự phòng khi cần thiết.

Các liên kết xem chi tiết và thêm vào giỏ hàng sử dụng ServiceId thực tế từ cơ sở dữ liệu.

### 2.4. Tìm kiếm dịch vụ

Chức năng tìm kiếm được triển khai trong `catalog-filters.js`.

Hàm `normalizeText()` thực hiện:

- Chuẩn hóa chuỗi Unicode.
- Loại bỏ dấu tiếng Việt.
- Chuyển đổi ký tự đ và Đ.
- Chuyển chữ về dạng viết thường.
- Loại bỏ khoảng trắng ở đầu và cuối chuỗi.

Nhờ đó, khách hàng có thể tìm kiếm bằng từ khóa như `giặt sấy` hoặc `giat say`.

Phiên bản tích hợp hiện tại hỗ trợ đối chiếu từ khóa theo tên dịch vụ, mô tả và tên cửa hàng.

Kết quả được cập nhật theo sự kiện input mà không cần tải lại toàn bộ trang.

### 2.5. Bộ lọc đa tiêu chí

Hệ thống hỗ trợ năm thuộc tính lọc:

| STT | Bộ lọc | Nguyên tắc xử lý |
|---|---|---|
| 1 | Danh mục | Đối chiếu danh mục dịch vụ |
| 2 | Khoảng giá | Dưới 50.000đ; 50.000đ đến dưới 100.000đ; từ 100.000đ |
| 3 | Tiệm giặt | Đối chiếu ShopId |
| 4 | Thời gian xử lý | Không vượt quá 4, 12, 24, 48 hoặc 72 giờ |
| 5 | Điểm đánh giá | Điểm trung bình bằng hoặc cao hơn mức sao được chọn |

Các điều kiện được kết hợp bằng toán tử logic AND:

```javascript
return matchesSearch &&
    matchesCategory &&
    matchesShop &&
    matchesPrice &&
    matchesRating &&
    matchesProcessing;
```

Hệ thống hiển thị số lượng dịch vụ phù hợp trên tổng số dịch vụ trong tập dữ liệu.

Khi không có kết quả, giao diện hiển thị thông báo tương ứng.

Nút xóa bộ lọc đưa các điều kiện về trạng thái mặc định.

Đối với ProcessingTime, hàm `parseProcessingTime()` được sử dụng để chuẩn hóa các định dạng như `24`, `24h`, `24 giờ` thành giá trị số giờ.

Những dữ liệu không hợp lệ được chuyển về null và không được sử dụng như một giá trị thời gian giả định.

### 2.6. Sắp xếp dịch vụ

Chức năng sắp xếp được áp dụng trên tập kết quả sau khi lọc.

Các phương án gồm:

- Thứ tự mặc định.
- Giá thấp đến cao.
- Giá cao đến thấp.
- Điểm đánh giá cao nhất.
- Nhiều lượt đánh giá nhất.
- Tên dịch vụ A–Z.

Việc sắp xếp chỉ thay đổi thứ tự hiển thị trên giao diện, không chỉnh sửa dữ liệu gốc trong cơ sở dữ liệu.

### 2.7. Trang chi tiết dịch vụ

Trang chi tiết được triển khai thông qua ASP.NET Core MVC với đường dẫn:

`/Services/Detail/{id}`

Controller tiếp nhận ServiceId và truy xuất dữ liệu tương ứng từ cơ sở dữ liệu.

Thông tin được chuyển đến `ServiceDetailViewModel` và hiển thị tại:

`Views/Services/Detail.cshtml`

Giao diện trình bày hình ảnh, tên, mô tả, giá, đơn vị tính, thời gian xử lý, cửa hàng cung cấp và đánh giá của khách hàng.

Các đánh giá công khai được liên kết với dịch vụ và sử dụng trạng thái Approved.

Trang chi tiết được kết nối với chức năng giỏ hàng của nhóm thông qua `window.addToCart()`.

Phiên bản tích hợp chung còn hỗ trợ lựa chọn số lượng và tính tạm tính dịch vụ trước khi thêm vào giỏ hàng.

### 2.8. Dịch vụ liên quan và lịch sử đã xem

Khu vực dịch vụ liên quan hỗ trợ khách hàng tham khảo tối đa bốn dịch vụ khác, không bao gồm dịch vụ đang xem.

Chức năng lịch sử đã xem được triển khai tại:

`wwwroot/js/service-detail-dynamic.js`

Hệ thống sử dụng localStorage với khóa:

`washup_recently_viewed`

Mỗi lần truy cập trang chi tiết, ServiceId được đưa lên đầu danh sách và loại bỏ mã trùng lặp của dịch vụ hiện tại.

Danh sách lưu trữ được giới hạn tối đa tám mã dịch vụ.

Khi hiển thị, hệ thống đối chiếu mã đã lưu với dữ liệu Catalog API hiện hành và lựa chọn tối đa bốn dịch vụ đã xem trước đó.

Cách xử lý này hạn chế tình trạng hiển thị giá hoặc thông tin dịch vụ đã cũ.

### 2.9. Responsive và UI/UX

Giao diện được xây dựng bằng CSS Grid, Flexbox và Media Query để thích ứng với nhiều kích thước màn hình.

Các hiệu ứng tương tác gồm:

- Nâng thẻ dịch vụ khi rê chuột.
- Phóng nhẹ hình ảnh dịch vụ.
- Phản hồi khi nhấn nút.
- Hiển thị trạng thái đang tải dữ liệu.
- Hiển thị trạng thái đang thêm vào giỏ hàng.
- Cập nhật số lượng kết quả tìm kiếm và lọc.
- Thông báo khi không có kết quả hoặc truy xuất dữ liệu thất bại.

Trong phiên bản mã nguồn tích hợp, Catalog sử dụng bố cục:

| Chiều rộng màn hình | Số cột dịch vụ |
|---|---:|
| Trên 1200px | 5 |
| Từ trên 900px đến 1200px | 4 |
| Từ trên 600px đến 900px | 3 |
| Từ 600px trở xuống | 2 |

### 2.10. Bổ sung dữ liệu SeedData

Trong phạm vi PR #95, dữ liệu mẫu được mở rộng gồm tám dịch vụ và bảy danh mục.

Dữ liệu phục vụ kiểm thử các chức năng tìm kiếm, lọc, sắp xếp, hiển thị chi tiết và tích hợp giỏ hàng.

Quá trình bổ sung SeedData được thực hiện trên cấu trúc Model đã được nhóm thống nhất, hạn chế tạo lại dịch vụ đã tồn tại và duy trì liên kết ServiceId với dữ liệu Order và Review.

Không đưa file cơ sở dữ liệu `washup.db` lên GitHub.

---

## 3. File đã sửa

Các tệp dưới đây được xác nhận trong phạm vi Pull Request #95.

| STT | File | Nội dung thực hiện |
|---|---|---|
| 1 | `src/Washup.Web/Controllers/CatalogApiController.cs` | Xây dựng API dịch vụ và ưu đãi |
| 2 | `src/Washup.Web/Data/SeedData.cs` | Bổ sung dữ liệu mẫu |
| 3 | `src/Washup.Web/Views/Home/Index.cshtml` | Phát triển giao diện trang chủ |
| 4 | `src/Washup.Web/Views/Services/Detail.cshtml` | Hoàn thiện giao diện chi tiết |
| 5 | `src/Washup.Web/wwwroot/css/catalog-filters.css` | Thiết kế bộ lọc và Responsive |
| 6 | `src/Washup.Web/wwwroot/css/home-dynamic.css` | Thiết kế các khu vực động trên trang chủ |
| 7 | `src/Washup.Web/wwwroot/css/service-detail-dynamic.css` | Thiết kế giao diện chi tiết dịch vụ |
| 8 | `src/Washup.Web/wwwroot/js/catalog-filters.js` | Xử lý tìm kiếm, lọc và sắp xếp |
| 9 | `src/Washup.Web/wwwroot/js/catalog.js` | Truy xuất API và hiển thị danh sách |
| 10 | `src/Washup.Web/wwwroot/js/home-dynamic.js` | Hiển thị dịch vụ và voucher động |
| 11 | `src/Washup.Web/wwwroot/js/service-detail-dynamic.js` | Xử lý lịch sử đã xem và tích hợp Catalog |

Các thành phần khác như ServicesController, Model Service, ServiceDetailViewModel, Cart API và giao diện điều hướng chung được sử dụng hoặc tích hợp cùng những phân hệ do các thành viên khác phụ trách.

---

## 4. Quy trình xử lý

### 4.1. Quy trình hiển thị và tra cứu dịch vụ

```mermaid
flowchart TD
    A[Khách hàng truy cập Catalog] --> B[Gửi GET /api/catalog/services]
    B --> C[CatalogApiController]
    C --> D[Truy xuất cơ sở dữ liệu]
    D --> E[Trả dữ liệu JSON]
    E --> F[catalog.js hiển thị dịch vụ]
    F --> G[Tìm kiếm, lọc và sắp xếp]
    G --> H{Có kết quả phù hợp?}
    H -- Không --> I[Thông báo không có kết quả]
    I --> G
    H -- Có --> J[Hiển thị danh sách phù hợp]
    J --> K[Chọn dịch vụ]
    K --> L[Trang chi tiết theo ServiceId]
    L --> M[Thêm vào giỏ hàng]
```

### 4.2. Quy trình xử lý dữ liệu Catalog

1. Trình duyệt gửi yêu cầu GET đến Catalog API.
2. Backend truy xuất dịch vụ và dữ liệu liên quan.
3. Các đánh giá Approved được tổng hợp theo ServiceId.
4. API trả về dữ liệu JSON.
5. JavaScript chuẩn hóa dữ liệu và tạo các thẻ dịch vụ.
6. Sự kiện `washup:catalog-ready` kích hoạt bộ lọc.
7. Người dùng thay đổi từ khóa hoặc điều kiện tra cứu.
8. Giao diện hiển thị tập kết quả phù hợp.

### 4.3. Quy trình truy cập trang chi tiết

1. Khách hàng lựa chọn dịch vụ từ trang chủ hoặc Catalog.
2. Hệ thống truyền ServiceId thông qua URL.
3. ServicesController truy xuất dịch vụ và đánh giá liên quan.
4. Dữ liệu được chuyển đến Razor View.
5. Giao diện hiển thị thông tin chi tiết.
6. JavaScript cập nhật lịch sử đã xem.
7. Nếu khách hàng lựa chọn sử dụng dịch vụ, giao diện chuyển ServiceId đến phân hệ Cart.

### 4.4. Quy trình liên kết với giỏ hàng

Các thẻ dịch vụ sử dụng hàm dùng chung:

```javascript
await window.addToCart(product.id);
```

Giao diện không xây dựng một cơ chế lưu trữ giỏ hàng độc lập.

Việc quản lý giỏ hàng, kiểm tra dữ liệu và xác định giá trị đơn hàng thuộc phân hệ Cart và Checkout được nhóm tích hợp.

---

## 5. Hướng dẫn kiểm thử

### 5.1. Chuẩn bị môi trường

Đồng bộ mã nguồn theo quy trình quản lý nhánh của nhóm.

Chạy ứng dụng từ thư mục gốc của dự án:

```bash
dotnet run --project src/Washup.Web --urls http://localhost:5050
```

Đường dẫn kiểm thử:

- Homepage: http://localhost:5050/
- Catalog: http://localhost:5050/products.html
- Shops: http://localhost:5050/shops.html
- Cart: http://localhost:5050/cart.html
- Catalog API: http://localhost:5050/api/catalog/services
- Promotion API: http://localhost:5050/api/catalog/promotions

Website triển khai:

https://ecommerce-cosmetics-project-production.up.railway.app/

### 5.2. Kiểm thử tìm kiếm, lọc và sắp xếp

| Mã | Thao tác kiểm thử | Kết quả mong đợi |
|---|---|---|
| TN-TC01 | Nhập từ khóa giặt sấy | Hiển thị dịch vụ phù hợp |
| TN-TC02 | Nhập từ khóa giat say | Tìm kiếm được dữ liệu không dấu |
| TN-TC03 | Lọc theo danh mục | Chỉ hiển thị dịch vụ thuộc danh mục đã chọn |
| TN-TC04 | Lọc theo khoảng giá | Dịch vụ đáp ứng đúng khoảng giá |
| TN-TC05 | Lọc theo tiệm giặt | Chỉ hiển thị dịch vụ của tiệm được chọn |
| TN-TC06 | Lọc thời gian không quá 24 giờ | Chỉ hiển thị dịch vụ có thời gian hợp lệ không quá 24 giờ |
| TN-TC07 | Lọc từ 4 sao | Chỉ hiển thị dịch vụ có điểm trung bình đạt yêu cầu |
| TN-TC08 | Kết hợp nhiều điều kiện | Dịch vụ đáp ứng đồng thời các tiêu chí |
| TN-TC09 | Sắp xếp giá tăng dần | Giá được hiển thị từ thấp đến cao |
| TN-TC10 | Sắp xếp giá giảm dần | Giá được hiển thị từ cao đến thấp |
| TN-TC11 | Nhập từ khóa không tồn tại | Hiển thị thông báo không có kết quả |
| TN-TC12 | Xóa bộ lọc | Khôi phục trạng thái mặc định |

### 5.3. Kiểm thử trang chi tiết và tích hợp giỏ hàng

| Mã | Thao tác kiểm thử | Kết quả mong đợi |
|---|---|---|
| TN-TC13 | Chọn xem chi tiết dịch vụ | Mở đúng dịch vụ theo ServiceId |
| TN-TC14 | Đối chiếu dữ liệu Catalog và Detail | Tên, giá và cửa hàng tương ứng với cùng một dịch vụ |
| TN-TC15 | Thêm dịch vụ vào giỏ hàng | Chuyển ServiceId đến phân hệ Cart |
| TN-TC16 | Xem nhiều dịch vụ khác nhau | Hiển thị lịch sử dịch vụ đã xem |
| TN-TC17 | Tải lại trang chi tiết | Lịch sử đã xem được duy trì trên trình duyệt |
| TN-TC18 | Kiểm tra dịch vụ liên quan | Không bao gồm dịch vụ đang xem |

### 5.4. Kiểm thử Responsive

Sử dụng Developer Tools của trình duyệt để kiểm tra các kích thước:

| Thiết bị | Kích thước |
|---|---|
| Desktop | 1366 × 768px |
| Tablet | 768 × 1024px |
| Mobile | 390 × 844px |

Các nội dung cần kiểm tra gồm bố cục thẻ dịch vụ, khả năng sử dụng bộ lọc, điều hướng, hình ảnh và nút thao tác.

### 5.5. Kết quả kiểm thử trong phạm vi PR #95

Theo nội dung bàn giao của Pull Request #95:

- Dự án đã build thành công.
- Đã thực hiện kiểm thử Homepage, Catalog, Detail, Cart và Review.
- Đã kiểm thử tìm kiếm, bộ lọc và sắp xếp.
- Đã kiểm tra Responsive trên Desktop, Tablet và Mobile.
- Đã kiểm thử SeedData trên cơ sở dữ liệu hiện có và cơ sở dữ liệu mới.

Các bảng kiểm thử phía trên mô tả kịch bản và kết quả mong đợi. Kết quả kiểm thử chi tiết của phiên bản tích hợp cuối cùng được tổng hợp trong tài liệu QA và minh chứng của nhóm.

---

## 6. Kết quả và hạn chế

### 6.1. Kết quả đạt được

- Hoàn thiện phạm vi công việc TN01–TN11.
- Tích hợp danh mục và thông tin dịch vụ từ cơ sở dữ liệu.
- Phát triển trang chủ hiển thị dịch vụ và voucher động.
- Xây dựng tìm kiếm không dấu, năm bộ lọc và chức năng sắp xếp.
- Tích hợp trang chi tiết với ServiceId thực tế.
- Kết nối các thao tác thêm dịch vụ vào giỏ hàng với phân hệ Cart.
- Phát triển chức năng lịch sử đã xem.
- Cải thiện Responsive và trải nghiệm tương tác.
- Bổ sung dữ liệu mẫu phục vụ kiểm thử.
- Pull Request #95 đã được merge vào nhánh main.

### 6.2. Hạn chế và nội dung cần lưu ý

Tìm kiếm và bộ lọc hiện được xử lý trên tập dữ liệu tải về trình duyệt. Khi số lượng dịch vụ tăng lên đáng kể, hệ thống có thể cần bổ sung tìm kiếm, lọc và phân trang tại Backend.

Lịch sử đã xem sử dụng localStorage nên chưa đồng bộ giữa nhiều thiết bị hoặc tài khoản.

Khu vực dịch vụ liên quan sử dụng cơ chế lựa chọn các dịch vụ khác, chưa triển khai thuật toán đề xuất cá nhân hóa.

Một số hình ảnh vẫn có thể sử dụng nguồn minh họa dự phòng.

Việc hiển thị đơn vị của thời gian xử lý cần được rà soát để bảo đảm thống nhất giữa Catalog, Homepage và Detail.

Các kết quả kiểm thử cần được đối chiếu lại sau những thay đổi tích hợp chung trên nhánh main.

---

**Tài liệu này ghi nhận phạm vi thực hiện của thành viên
Trần Thảo Nguyên trong đồ án cuối kỳ WASHUP – Nhóm 06.**
