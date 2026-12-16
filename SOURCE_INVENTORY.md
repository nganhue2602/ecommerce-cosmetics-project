# SOURCE INVENTORY – WASHUP

**Phụ lục H – Danh sách mã nguồn và nguồn kế thừa**

| Thông tin | Nội dung |
|---|---|
| Dự án | WASHUP |
| Nhóm thực hiện | Nhóm 06 |
| Học phần | Phát triển ứng dụng Thương mại điện tử |
| Giảng viên | TS. Nguyễn Mạnh Tuấn |
| Trường | Đại học Kinh tế TP.HCM |

---

## 1. Mục đích

Tài liệu tổng hợp các thành phần mã nguồn, thư viện, công nghệ và dịch vụ bên ngoài được sử dụng trong quá trình phát triển WASHUP.

## 2. Mã nguồn và chức năng của dự án

| STT | Thành phần | Nội dung triển khai | Vị trí |
|---|---|---|---|
| 01 | Models | Mô hình dữ liệu và quan hệ giữa các thực thể | [Models](src/Washup.Web/Models/) |
| 02 | Controllers | Tiếp nhận yêu cầu và xử lý chức năng | [Controllers](src/Washup.Web/Controllers/) |
| 03 | Views | Giao diện Razor theo từng vai trò | [Views](src/Washup.Web/Views/) |
| 04 | ViewModels | Tổ chức dữ liệu hiển thị | [ViewModels](src/Washup.Web/ViewModels/) |
| 05 | Database | Cấu hình cơ sở dữ liệu SQLite | [Data](src/Washup.Web/Data/) |
| 06 | Migration | Quản lý thay đổi cấu trúc dữ liệu | [Migrations](src/Washup.Web/Data/Migrations/) |
| 07 | Seed Data | Khởi tạo dữ liệu phục vụ trình diễn | [SeedData](src/Washup.Web/Data/SeedData.cs) |
| 08 | Multi-Shop Checkout | Phân tách đơn hàng theo từng tiệm giặt | [MultiShopCheckoutService](src/Washup.Web/Services/MultiShopCheckoutService.cs) |
| 09 | Voucher | Kiểm tra điều kiện và tính toán ưu đãi | [VoucherService](src/Washup.Web/Services/VoucherService.cs) |
| 10 | Shipping | Xử lý nghiệp vụ giao nhận | [ShippingService](src/Washup.Web/Services/ShippingService.cs) |
| 11 | Payment | Tích hợp thanh toán VNPay Sandbox | [VnPayLibrary](src/Washup.Web/Services/VnPayLibrary.cs) |
| 12 | Order Status | Xử lý trạng thái đơn hàng | [OrderStatusHelper](src/Washup.Web/Services/OrderStatusHelper.cs) |
| 13 | Review Images | Lưu trữ hình ảnh đánh giá | [ReviewImageStorage](src/Washup.Web/Services/ReviewImageStorage.cs) |
| 14 | Front-end | CSS, JavaScript và hình ảnh giao diện | [wwwroot](src/Washup.Web/wwwroot/) |
| 15 | Testing | Kiểm thử tự động | [Washup.Tests](tests/Washup.Tests/) |
| 16 | Deployment | Đóng gói và triển khai ứng dụng | [Dockerfile](Dockerfile) |

## 3. Framework và thư viện kế thừa

| Công nghệ | Tác giả / Tổ chức | Giấy phép | Mục đích sử dụng |
|---|---|---|---|
| [ASP.NET Core](https://github.com/dotnet/aspnetcore) | Microsoft và cộng đồng .NET | MIT | Xây dựng ứng dụng MVC |
| [Entity Framework Core](https://github.com/dotnet/efcore) | Microsoft | MIT | Truy vấn và quản lý dữ liệu |
| [SQLite](https://www.sqlite.org/) | SQLite Team | Public Domain | Lưu trữ dữ liệu |
| [Bootstrap](https://github.com/twbs/bootstrap) | Bootstrap Team | MIT | Hỗ trợ bố cục và giao diện |
| [jQuery](https://github.com/jquery/jquery) | OpenJS Foundation và cộng đồng | MIT | Hỗ trợ tương tác giao diện |
| [jQuery Validation](https://github.com/jquery-validation/jquery-validation) | jQuery Validation Team | MIT | Kiểm tra biểu mẫu |
| [jQuery Validation Unobtrusive](https://github.com/aspnet/jquery-validation-unobtrusive) | Microsoft | MIT | Hỗ trợ kiểm tra dữ liệu biểu mẫu MVC |
| [Leaflet 1.9.4](https://github.com/Leaflet/Leaflet) | Vladimir Agafonkin và cộng đồng | BSD-2-Clause | Hiển thị bản đồ tiệm giặt |
| [xUnit](https://github.com/xunit/xunit) | xUnit.net Team | Apache-2.0 | Kiểm thử tự động |
| [Coverlet](https://github.com/coverlet-coverage/coverlet) | Coverlet Contributors | MIT | Hỗ trợ đo độ bao phủ kiểm thử |

Các thư viện được tích hợp thông qua NuGet, tài nguyên Front-end hoặc CDN. Phần nghiệp vụ được tổ chức trong mã nguồn ứng dụng WASHUP.

## 4. Dịch vụ và nền tảng bên ngoài

| Dịch vụ | Nhà cung cấp | Phạm vi sử dụng |
|---|---|---|
| [VNPay Sandbox](https://sandbox.vnpayment.vn/) | VNPAY | Thanh toán thử nghiệm |
| [OpenStreetMap](https://www.openstreetmap.org/copyright) | OpenStreetMap Contributors | Dữ liệu bản đồ theo ODbL |
| [Railway](https://railway.com/) | Railway | Triển khai website trực tuyến |
| [Docker](https://www.docker.com/) | Docker | Đóng gói ứng dụng |
| [GitHub](https://github.com/) | GitHub | Quản lý mã nguồn và lịch sử đóng góp |
| [Figma](https://www.figma.com/) | Figma | Thiết kế giao diện Desktop và Mobile |

Các dịch vụ bên ngoài được sử dụng theo điều khoản của từng nhà cung cấp.

## 5. Tài nguyên thiết kế

| Tài nguyên | Đường dẫn |
|---|---|
| Figma Desktop | [Xem thiết kế](https://www.figma.com/design/p4EBFAqGgOjcB507kXeW5z/Washup_figma_N6_Desktop?node-id=15-65) |
| Figma Mobile | [Xem thiết kế](https://www.figma.com/design/p31vt4Q6LlRB4zYHKwZi2B/Washup_figma_N6_Mobile?node-id=0-1) |
| Hình ảnh website | [Images](src/Washup.Web/wwwroot/images/) |
| Tài nguyên banner | [Hero Assets](src/Washup.Web/wwwroot/images/hero/) |

Một số hình ảnh minh họa banner được tạo và chỉnh sửa với sự hỗ trợ của AI.

## 6. Sử dụng AI

ChatGPT được sử dụng để hỗ trợ các công việc:

- Phân tích yêu cầu và đề xuất giải pháp.
- Hỗ trợ lập trình Front-end và Backend.
- Phân tích lỗi và đề xuất phương án khắc phục.
- Hỗ trợ xây dựng kịch bản kiểm thử.
- Hỗ trợ thiết kế tài nguyên giao diện.
- Hỗ trợ tổng hợp tài liệu và báo cáo.

Chi tiết tại [AI_USAGE_LOG.md](AI_USAGE_LOG.md).

## 7. Tài liệu đối chiếu

- [Repository GitHub](https://github.com/nganhue2602/ecommerce-cosmetics-project)
- [Lịch sử Commit](https://github.com/nganhue2602/ecommerce-cosmetics-project/commits/main/)
- [Pull Requests](https://github.com/nganhue2602/ecommerce-cosmetics-project/pulls?q=is%3Apr+is%3Aclosed)
- [Source Inventory phân hệ đánh giá](docs/review-system/4.11-ai-source-inventory-appendix.md)
- [Nhật ký thay đổi](CHANGELOG.md)

## 8. Mã nguồn nền tảng kế thừa (Baseline)

### 8.1. Thông tin nguồn kế thừa

| Nội dung | Thông tin |
|---|---|
| Nguồn cung cấp | Giảng viên hướng dẫn |
| Giảng viên | TS. Nguyễn Mạnh Tuấn |
| Học phần | Phát triển ứng dụng Thương mại điện tử |
| Đơn vị | Đại học Kinh tế TP.HCM |
| Loại tài nguyên | Mã nguồn mẫu ASP.NET Core |
| Mục đích | Nền tảng học tập và phát triển đồ án |
| Nhóm phát triển tiếp | Nhóm 06 – WASHUP |

Nhóm sử dụng mã nguồn mẫu do giảng viên cung cấp làm cơ sở ban đầu để nghiên cứu kiến trúc, phân tích nghiệp vụ và phát triển hệ thống WASHUP.

Trong quá trình thực hiện, nhóm điều chỉnh mô hình dữ liệu, xây dựng giao diện và tích hợp các nghiệp vụ phù hợp với mô hình sàn thương mại điện tử dịch vụ giặt ủi đa gian hàng.

### 8.2. Phạm vi phát triển và điều chỉnh của nhóm

| STT | Thành phần | Nội dung thực hiện |
|---|---|---|
| 01 | Mô hình kinh doanh | Điều chỉnh theo mô hình sàn trung gian đa gian hàng |
| 02 | Giao diện | Xây dựng nhận diện thương hiệu và giao diện Desktop, Mobile |
| 03 | Database | Điều chỉnh và mở rộng dữ liệu nghiệp vụ giặt ủi |
| 04 | Tài khoản | Hoàn thiện phân quyền Customer, Seller và Admin |
| 05 | Gian hàng | Quản lý thông tin và dịch vụ từng tiệm giặt |
| 06 | Danh mục | Tìm kiếm, lọc và sắp xếp đa tiêu chí |
| 07 | Giỏ hàng | Quản lý dịch vụ từ nhiều tiệm |
| 08 | Checkout | Tách đơn theo ShopId và hạn chế tạo đơn trùng |
| 09 | Payment | Tích hợp COD và VNPay Sandbox |
| 10 | Shipping | Quản lý địa chỉ và chi phí giao nhận |
| 11 | Voucher | Kiểm tra điều kiện và tính toán ưu đãi |
| 12 | Maps | Tích hợp Leaflet và OpenStreetMap |
| 13 | Reviews | Kiểm duyệt và thống kê đánh giá |
| 14 | Dashboard | Trực quan hóa dữ liệu quản trị |
| 15 | Chat | Trao đổi giữa Customer và Seller |
| 16 | Membership | Đăng ký gói thành viên |
| 17 | Testing | Kiểm thử tự động và kiểm thử nghiệp vụ |
| 18 | Deployment | Cấu hình Docker và triển khai Railway |

Danh sách trên tổng hợp phạm vi phát triển và điều chỉnh của nhóm. Các thành phần có sẵn trong baseline cần được đối chiếu với mã nguồn gốc khi đánh giá mức độ đóng góp.

### 8.3. Minh chứng phát triển

- [Mã nguồn chính thức](src/Washup.Web/)
- [Lịch sử Commit](https://github.com/nganhue2602/ecommerce-cosmetics-project/commits/main/)
- [Pull Requests](https://github.com/nganhue2602/ecommerce-cosmetics-project/pulls?q=is%3Apr+is%3Amerged)
- [Nhật ký thay đổi](CHANGELOG.md)
- [Kiểm thử tự động](tests/Washup.Tests/)

---

## 9. Nguồn tài nguyên hình ảnh và thiết kế

### 9.1. Danh sách tài nguyên

| STT | Tài nguyên | Nguồn và công cụ | Phạm vi sử dụng |
|---|---|---|---|
| 01 | Logo WASHUP | Nhóm tự thiết kế bằng Canva | Nhận diện thương hiệu |
| 02 | Hình ảnh tiệm giặt | Google Images và AI | Danh sách tiệm giặt |
| 03 | Hình ảnh dịch vụ | Google Images và AI | Danh mục và chi tiết dịch vụ |
| 04 | Máy giặt 3D | ChatGPT hỗ trợ tạo hình ảnh | Banner trang chủ |
| 05 | Biểu tượng giặt ủi | ChatGPT hỗ trợ tạo và tách nền | Hiệu ứng chuyển động |
| 06 | Giao diện Desktop | Nhóm thiết kế bằng Figma | Giao diện máy tính |
| 07 | Giao diện Mobile | Nhóm thiết kế bằng Figma | Giao diện điện thoại |
| 08 | Hình ảnh minh chứng | Nhóm chụp trong quá trình kiểm thử | Báo cáo và tài liệu |

### 9.2. Công cụ sử dụng

| Công cụ | Nhà cung cấp | Đường dẫn |
|---|---|---|
| Canva | Canva Pty Ltd | [Canva](https://www.canva.com/) |
| Figma | Figma Inc. | [Figma](https://www.figma.com/) |
| Google Images | Google | [Google Images](https://images.google.com/) |
| ChatGPT | OpenAI | [ChatGPT](https://chatgpt.com/) |
| draw.io | JGraph | [diagrams.net](https://app.diagrams.net/) |

### 9.3. Vị trí lưu trữ tài nguyên

- [Hình ảnh website](src/Washup.Web/wwwroot/images/)
- [Hình ảnh tiệm giặt và dịch vụ](src/Washup.Web/wwwroot/images/marketplace/)
- [Tài nguyên banner](src/Washup.Web/wwwroot/images/hero/)
- [Thiết kế giao diện](docs/02-design/ui-design.md)
- [Hình ảnh minh chứng](docs/YT-MinhChung/)

### 9.4. Phạm vi sử dụng

Logo WASHUP được nhóm tự thiết kế bằng Canva. Một số hình ảnh minh họa được tạo với sự hỗ trợ của AI, sau đó được nhóm lựa chọn và chỉnh sửa để phù hợp với giao diện website.

Các hình ảnh tìm kiếm thông qua Google Images được sử dụng phục vụ minh họa đồ án học phần. Quyền tác giả thuộc về chủ sở hữu tương ứng.

Nguồn gốc và giấy phép của từng hình ảnh bên ngoài cần được đối chiếu với trang cung cấp ban đầu.

---

## 10. Trách nhiệm sử dụng mã nguồn và AI

Nhóm thực hiện đồ án trên cơ sở kế thừa mã nguồn mẫu của giảng viên, kết hợp các thư viện, tài liệu tham khảo và công cụ AI hỗ trợ quá trình phát triển.

Các thành viên chịu trách nhiệm kiểm tra, điều chỉnh, tích hợp, kiểm thử và giải thích phần mã nguồn được phân công.

- [AI Usage Log](AI_USAGE_LOG.md)
- [Project Plan](PROJECT_PLAN.md)
- [Change Log](CHANGELOG.md)
- [Documentation](docs/README.md)

---

**WASHUP – Nhóm 06 | Đại học Kinh tế Thành phố Hồ Chí Minh**