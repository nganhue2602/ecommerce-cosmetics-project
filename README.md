<div align="center">

<img src="src/Washup.Web/wwwroot/images/washup-logo-full.png" width="220" alt="WASHUP"/>

# WASHUP

### NỀN TẢNG THƯƠNG MẠI ĐIỆN TỬ DỊCH VỤ GIẶT ỦI

**Giặt nhẹ tênh. Sống thảnh thơi.**

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-512BD4?style=for-the-badge&logo=dotnet)
![CSharp](https://img.shields.io/badge/C%23-Backend-239120?style=for-the-badge)
![SQLite](https://img.shields.io/badge/SQLite-Database-003B57?style=for-the-badge&logo=sqlite)
![Docker](https://img.shields.io/badge/Docker-Deployment-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Railway](https://img.shields.io/badge/Railway-Hosting-131415?style=for-the-badge&logo=railway)

[**🌐 Website Demo**](https://ecommerce-cosmetics-project-production.up.railway.app/) · [**🎨 Figma Desktop**](https://www.figma.com/design/p4EBFAqGgOjcB507kXeW5z/Washup_figma_N6_Desktop?node-id=15-65) · [**📱 Figma Mobile**](https://www.figma.com/design/p31vt4Q6LlRB4zYHKwZi2B/Washup_figma_N6_Mobile?node-id=0-1)

</div>

---

## 1. Thông tin đồ án

| Thông tin | Nội dung |
|---|---|
| Trường | Đại học Kinh tế Thành phố Hồ Chí Minh (UEH) |
| Học phần | Phát triển ứng dụng Thương mại điện tử |
| Giảng viên hướng dẫn | TS. Nguyễn Mạnh Tuấn |
| Nhóm thực hiện | Nhóm 06 |
| Số lượng thành viên | 08 |
| Tên dự án | WASHUP |
| Mô hình kinh doanh | Sàn thương mại điện tử dịch vụ đa gian hàng |
| Phiên bản | Đồ án cuối kỳ |
| Nền tảng triển khai | Railway |

## 2. Giới thiệu dự án

WASHUP là nền tảng thương mại điện tử trung gian kết nối khách hàng có nhu cầu giặt ủi với nhiều tiệm giặt độc lập trên cùng một hệ thống.

Khách hàng có thể tìm kiếm tiệm giặt theo vị trí, so sánh dịch vụ, đặt lịch giao nhận, áp dụng voucher, thanh toán và theo dõi đơn hàng.

Các tiệm giặt đối tác chủ động quản lý gian hàng, dịch vụ và quá trình xử lý đơn hàng. Quản trị viên giám sát hoạt động chung của nền tảng.

### Mục tiêu dự án

- Số hóa quy trình tìm kiếm và đặt dịch vụ giặt ủi.
- Hỗ trợ khách hàng so sánh giá và chất lượng dịch vụ.
- Kết nối nhiều tiệm giặt trên cùng một nền tảng.
- Tự động hóa việc tính toán chi phí và phân tách đơn hàng.
- Nâng cao tính minh bạch thông qua đánh giá và theo dõi đơn hàng.

## 3. Thành viên thực hiện

| STT | Thành viên | Phạm vi phụ trách chính |
|:---:|---|---|
| 01 | Ngân Huệ | Trưởng nhóm, phân tích nghiệp vụ, giỏ hàng, Checkout, tích hợp và triển khai |
| 02 | Anh Thư | Cơ sở dữ liệu, mô hình dữ liệu và dịch vụ |
| 03 | Thảo Nguyên | Front-end, danh mục, tìm kiếm và lọc dịch vụ |
| 04 | Quỳnh Như | UI/UX, Front-end và chi tiết dịch vụ |
| 05 | Kim Thư | UI/UX, Front-end và tài liệu dự án |
| 06 | Thùy Duyên | Backend và nghiệp vụ khuyến mãi, voucher |
| 07 | Hà My | Backend, tài khoản và phân quyền |
| 08 | Yến Trân | Kiểm thử, kiểm tra tích hợp và minh chứng |

**Tài liệu đối chiếu**

- [Kế hoạch và phân công công việc](PROJECT_PLAN.md)
- [Lịch sử Commit](https://github.com/nganhue2602/ecommerce-cosmetics-project/commits/main/)
- [Pull Requests](https://github.com/nganhue2602/ecommerce-cosmetics-project/pulls?q=is%3Apr+is%3Aclosed)
- [Contributors](https://github.com/nganhue2602/ecommerce-cosmetics-project/graphs/contributors)

## 4. Chức năng hệ thống

### 4.1. Guest – Khách truy cập

- Xem trang chủ và thông tin nền tảng.
- Tìm kiếm, lọc và sắp xếp dịch vụ.
- Tra cứu tiệm giặt trên bản đồ.
- Tìm kiếm tiệm giặt theo vị trí và bán kính.
- Xem chi tiết dịch vụ và đánh giá.
- Xem chương trình ưu đãi.
- Đăng ký và đăng nhập tài khoản.

### 4.2. Customer – Khách hàng

- Quản lý thông tin cá nhân và địa chỉ giao nhận.
- Quản lý giỏ hàng đa gian hàng.
- Lựa chọn dịch vụ và đặt lịch giao nhận.
- Áp dụng voucher và tính toán chi phí.
- Đặt hàng và phân tách đơn theo tiệm giặt.
- Thanh toán COD và VNPay Sandbox.
- Theo dõi lịch sử và trạng thái đơn hàng.
- Đánh giá chất lượng dịch vụ.
- Nhắn tin với tiệm giặt.
- Đăng ký gói thành viên.

### 4.3. Seller – Chủ tiệm giặt

- Quản lý thông tin gian hàng.
- Quản lý dịch vụ và bảng giá.
- Tiếp nhận và xử lý đơn hàng.
- Theo dõi thông tin giao nhận.
- Quản lý hình ảnh tình trạng đồ giặt.
- Trao đổi và tư vấn khách hàng.

### 4.4. Admin – Quản trị viên

- Quản lý người dùng.
- Quản lý tiệm giặt và dịch vụ.
- Theo dõi đơn hàng toàn hệ thống.
- Quản lý voucher và chương trình ưu đãi.
- Kiểm duyệt đánh giá.
- Theo dõi Dashboard và thống kê đánh giá.

## 5. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Front-end | HTML5, CSS3, JavaScript, Razor |
| Back-end | ASP.NET Core MVC, C#, .NET 10 |
| Database | SQLite |
| ORM | Entity Framework Core 10 |
| Authentication | Cookie Authentication |
| Cart Management | ASP.NET Core Session |
| Payment | COD, VNPay Sandbox |
| Maps | Leaflet, OpenStreetMap |
| UI/UX | Figma |
| Testing | xUnit, .NET Test |
| Version Control | Git, GitHub |
| Deployment | Docker, Railway |

## 6. Kiến trúc và nghiệp vụ nổi bật

Hệ thống được phát triển theo kiến trúc ASP.NET Core MVC, kết hợp các lớp xử lý nghiệp vụ và truy cập dữ liệu thông qua Entity Framework Core.

| Thành phần | Vai trò |
|---|---|
| Models | Định nghĩa các thực thể dữ liệu |
| Views | Hiển thị giao diện người dùng |
| Controllers | Tiếp nhận và xử lý yêu cầu |
| Services | Xử lý nghiệp vụ chuyên biệt |
| Data | Quản lý cơ sở dữ liệu và dữ liệu mẫu |
| ViewModels | Cung cấp dữ liệu cho giao diện |
| wwwroot | Quản lý CSS, JavaScript và hình ảnh |

### Nghiệp vụ nổi bật

- **Multi-Shop Cart:** Quản lý dịch vụ từ nhiều tiệm trong cùng giỏ hàng.
- **Multi-Shop Checkout:** Phân tách đơn hàng theo từng tiệm giặt.
- **Voucher Service:** Kiểm tra điều kiện và tính toán ưu đãi.
- **Checkout Idempotency:** Hạn chế tạo đơn hàng trùng lặp.
- **Location-based Search:** Tìm kiếm tiệm giặt theo vị trí.
- **Review Analytics:** Thống kê và trực quan hóa dữ liệu đánh giá.
- **Customer–Seller Chat:** Hỗ trợ trao đổi giữa khách hàng và chủ tiệm.

## 7. Cấu trúc mã nguồn

> Mã nguồn chính thức của phiên bản đồ án cuối kỳ nằm trong thư mục `src/Washup.Web/`.
> Phiên bản giao diện ban đầu được lưu tại [archive/frontend-v1](archive/frontend-v1/).

| Đường dẫn | Nội dung |
|---|---|
| [src/Washup.Web](src/Washup.Web/) | Ứng dụng ASP.NET Core MVC |
| [Controllers](src/Washup.Web/Controllers/) | Xử lý yêu cầu |
| [Models](src/Washup.Web/Models/) | Mô hình dữ liệu |
| [Views](src/Washup.Web/Views/) | Giao diện Razor |
| [Services](src/Washup.Web/Services/) | Xử lý nghiệp vụ |
| [Data](src/Washup.Web/Data/) | Cơ sở dữ liệu và Seed Data |
| [ViewModels](src/Washup.Web/ViewModels/) | Mô hình hiển thị |
| [wwwroot](src/Washup.Web/wwwroot/) | Tài nguyên giao diện |
| [tests/Washup.Tests](tests/Washup.Tests/) | Kiểm thử tự động |
| [docs](docs/) | Tài liệu và minh chứng |
| [archive/frontend-v1](archive/frontend-v1/) | Phiên bản Front-end ban đầu |
| [Dockerfile](Dockerfile) | Cấu hình triển khai |
| [Washup.sln](Washup.sln) | Solution của dự án |

## 8. Hướng dẫn cài đặt và chạy hệ thống

### 8.1. Yêu cầu môi trường

- .NET 10 SDK
- Git
- Visual Studio hoặc Visual Studio Code
- Trình duyệt Chrome, Edge hoặc Firefox

### 8.2. Tải mã nguồn

```bash
git clone https://github.com/nganhue2602/ecommerce-cosmetics-project.git
cd ecommerce-cosmetics-project
```

### 8.3. Khôi phục thư viện và biên dịch

```bash
dotnet restore Washup.sln
dotnet build Washup.sln
```

### 8.4. Khởi tạo dữ liệu demo và chạy ứng dụng

Sử dụng cơ sở dữ liệu SQLite cục bộ dành cho môi trường Development. Khi chạy lần đầu với cơ sở dữ liệu demo mới, sử dụng lệnh sau.

```bash
cd src/Washup.Web
dotnet run --launch-profile http -- --seed-demo
```

Các lần chạy tiếp theo:

```bash
dotnet run --launch-profile http
```

Truy cập [http://localhost:5224](http://localhost:5224).

Thông tin tài khoản và cấu hình bí mật được cung cấp riêng cho người có quyền truy cập.

## 9. Kiểm thử hệ thống

Chạy lệnh sau tại thư mục gốc của repository.

```bash
dotnet test Washup.sln
```

Các nhóm nghiệp vụ được kiểm thử tự động gồm:

- Phân tách đơn hàng đa tiệm.
- Quản lý đơn hàng của Seller và Admin.
- Tính toán chi phí giao nhận.
- Xử lý voucher.
- Thanh toán VNPay.

### Tài liệu kiểm thử

| Nội dung | Đường dẫn |
|---|---|
| Bộ kiểm thử tự động | [Washup.Tests](tests/Washup.Tests/) |
| Ma trận kiểm thử | [Test Matrix](docs/qa/yt03-test-matrix.md) |
| Kiểm thử bảo mật | [Security Testing](docs/qa/yt05-security-testing.md) |
| Kiểm tra giá và số lượng | [Price and Quantity Testing](docs/qa/yt06-price-quantity-tampering.md) |
| Kiểm tra quyền sở hữu đơn hàng | [Order Ownership](docs/qa/yt07-order-ownership-testing.md) |
| Hình ảnh minh chứng | [Screenshots](docs/YT-MinhChung/) |

## 10. Tài liệu dự án

- [Mục lục tài liệu](docs/README.md)
- [Phụ lục H – Source Inventory](SOURCE_INVENTORY.md)
- [Phụ lục J – Change Log](CHANGELOG.md)

| Nội dung | Đường dẫn |
|---|---|
| Yêu cầu hệ thống | [REQUIREMENTS.md](REQUIREMENTS.md) |
| Kế hoạch dự án | [PROJECT_PLAN.md](PROJECT_PLAN.md) |
| Phân tích đối thủ | [Competitor Analysis](docs/01-analysis/competitor-analysis.md) |
| Quy trình nghiệp vụ | [Business Workflow](docs/01-analysis/business-workflow.md) |
| Sơ đồ BPMN | [BPMN](docs/02-design/BPMN.drawio.png) |
| Phân quyền người dùng | [User Roles](docs/01-analysis/user-roles.md) |
| Thiết kế giao diện | [UI Design](docs/02-design/ui-design.md) |
| Giỏ hàng và Checkout | [Commerce](docs/commerce/cart-checkout-order.md) |
| Voucher và khuyến mãi | [Voucher & Promotion](docs/commerce/voucher-promotion.md) |
| Tài liệu triển khai chức năng | [Final Project](docs/final-project/) |
| Hệ thống đánh giá | [Review System](docs/review-system/) |
| Minh chứng hệ thống đánh giá | [Review Documentation](docs/hethongdanhgia/) |
| Nhật ký sử dụng AI | [AI Usage Log](AI_USAGE_LOG.md) |
| Nguồn kế thừa phân hệ đánh giá | [Source Inventory](docs/review-system/4.11-ai-source-inventory-appendix.md) |

## 11. Giới hạn và hướng phát triển

- Hoàn thiện đối soát giao dịch VNPay thông qua QueryDR.
- Nghiên cứu tích hợp thanh toán thực tế và hoàn tiền tự động.
- Phát triển chức năng gia hạn gói thành viên.
- Nâng cấp hệ thống nhắn tin bằng SignalR.
- Mở rộng thống kê kinh doanh và phân tích dữ liệu.
- Đánh giá khả năng mở rộng cơ sở dữ liệu khi triển khai quy mô lớn.

---


## Production Deployment

WASHUP is deployed on Railway.

- Website: https://ecommerce-cosmetics-project-production.up.railway.app/
- Environment: Production
- Framework: ASP.NET Core 10 MVC
- Database: SQLite with persistent volume
- Deployment: Docker and GitHub integration
- Authentication: Cookie Authentication
- Payment: Cash on Delivery (COD)
- VNPay Sandbox: Integrated but temporarily disabled pending verification

### Demo Accounts

| Role | Email |
|---|---|
| Admin | admin@washup.test |
| Seller 1 | seller1@washup.test |
| Seller 2 | seller2@washup.test |
| Customer | customer@washup.test |

Production demo passwords are provided separately to authorized evaluators.

## VNPay Sandbox Payment
WASHUP supports COD and VNPay Sandbox payments.
| **Thông tin**  | **Nội dung**        |
| -------------- | ------------------- |
| Ngân hàng      | NCB                 |
| Số thẻ         | 9704198526191432198 |
| Tên chủ thẻ    | NGUYEN VAN A        |
| Ngày phát hành | 07/15               |
| Mật khẩu OTP   | 123456              |


### Verified online demonstration

- Test date: December 14, 2026.
- Deployment platform: Railway.
- Test order: #21.
- Payment method: VNPay Sandbox - NCB test card.
- Service amount: 10,000 VND.
- Shipping fee: 30,000 VND.
- Total payment: 40,000 VND.
- Payment status: Paid.
- Order status: Pending.
- Payment status is displayed in order history and order details.

The payment integration is for academic demonstration only.
No real-money transactions are intended.
Merchant credentials are stored in environment variables.

