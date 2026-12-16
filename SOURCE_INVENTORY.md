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

## 8. Phạm vi cần đối chiếu bổ sung

- Nguồn và quyền sử dụng của từng ảnh dịch vụ, ảnh tiệm giặt và logo bên ngoài.
- Nguồn mã mẫu của thư viện tích hợp thanh toán nếu có kế thừa.
- Mã nguồn baseline do giảng viên cung cấp nếu nhóm có sử dụng.