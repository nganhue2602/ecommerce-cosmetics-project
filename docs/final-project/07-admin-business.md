# 07. Module Admin, Seller & Business Dashboard (Kim Thư)

## 1. Mục tiêu
- Xây dựng **Trang quản trị tổng hợp (Admin Hub)** và **Menu điều hướng Admin** kết nối đầy đủ các phân hệ quản lý của WASHUP.
- Hoàn thiện **Quản lý người dùng** (`/AdminUsers`): xem danh sách, lọc theo vai trò, khóa/mở khóa tài khoản (`IsActive`) đồng bộ với kiểm tra đăng nhập tại `AccountController.Login`.
- Xây dựng **Quản lý đơn hàng cho Admin** (`/AdminOrders`) và **Seller** (`/SellerOrders`): theo dõi, lọc đơn, xem chi tiết (dịch vụ, giao nhận `ShippingDetails`, thanh toán `Payment`, mã giảm giá `Voucher`) và cập nhật trạng thái đơn theo luồng hợp lệ.
- Bảo vệ chống truy cập trái phép (**Anti-IDOR**) ở Backend cho Seller (`Shop.OwnerId == currentUserId`).
- Xây dựng **Business Dashboard** (`/Admin/BusinessDashboard`) truy vấn trực tiếp từ SQLite (doanh thu chỉ tính đơn có `PaymentStatus == "Paid"`, đơn chờ giao, số khách hàng, dịch vụ bán chạy, doanh thu theo cửa hàng và biểu đồ Chart.js).

## 2. Các file đã thêm / chỉnh sửa
- `src/Washup.Web/Services/OrderStatusHelper.cs`: Chuẩn hóa luồng chuyển trạng thái đơn hàng (`Pending` → `Confirmed` → `PickedUp` → `Processing` → `Delivering` → `Completed`, hoặc `Cancelled`), đồng bộ `CompletedAt`, `CancelledAt`, `ShippingDetail.PickedUpAt`, `ShippingDetail.DeliveredAt`.
- `src/Washup.Web/ViewModels/AdminDashboardViewModel.cs`: ViewModels cho Admin Hub và Business Dashboard.
- `src/Washup.Web/Controllers/AdminController.cs`: Action `Index` (Admin Hub) và `BusinessDashboard`.
- `src/Washup.Web/Controllers/AdminOrdersController.cs`: Quản lý đơn hàng toàn hệ thống cho Admin.
- `src/Washup.Web/Controllers/SellerOrdersController.cs`: Quản lý đơn hàng theo cửa hàng của Seller kèm kiểm tra `Shop.OwnerId == currentUserId` (trả về `Forbid()` nếu truy cập đơn của cửa hàng khác).
- `src/Washup.Web/Controllers/AdminUsersController.cs` & `src/Washup.Web/Controllers/AccountController.cs`: Bổ sung `ToggleActive` và chặn đăng nhập khi `!user.IsActive`.
- `src/Washup.Web/Views/Shared/_AdminMenu.cshtml` & `_OrderDetailsPartial.cshtml`: Menu quản trị dùng chung và giao diện chi tiết đơn hàng dùng chung.
- `src/Washup.Web/Views/Admin/Index.cshtml`, `BusinessDashboard.cshtml`, `AdminOrders/*`, `SellerOrders/*`, `AdminUsers/*`, `Account/Profile.cshtml`, `wwwroot/css/admin-hub.css`.
- `tests/Washup.Tests/AdminSellerOrderTests.cs`: Kiểm thử tự động luồng trạng thái, chống IDOR cho Seller, tính doanh thu `Paid` trên Business Dashboard và khóa/mở khóa tài khoản.

## 3. Hướng dẫn kiểm thử thủ công
1. Chạy ứng dụng kèm dữ liệu mẫu:
   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet run --project src/Washup.Web --no-launch-profile --urls http://localhost:5050 -- --seed-demo
   ```
2. Đăng nhập Admin (`admin@washup.test` / `WashupDemo@2026`):
   - Truy cập `/Admin` để kiểm tra Admin Hub và 9 liên kết quản trị.
   - Truy cập `/AdminOrders` và `/AdminOrders/Details/{id}` để lọc đơn và cập nhật trạng thái đơn hàng.
   - Truy cập `/AdminUsers` để thử khóa/mở khóa tài khoản khách hàng, sau đó thử đăng nhập bằng tài khoản vừa khóa để xác nhận bị từ chối.
   - Truy cập `/Admin/BusinessDashboard` để kiểm tra các KPI và biểu đồ khớp với SQLite.
3. Đăng nhập Seller 1 (`seller1@washup.test` / `WashupDemo@2026`):
   - Truy cập `/SellerOrders` để xem và cập nhật đơn hàng thuộc `WASHUP Demo 1`.
   - Thử truy cập trực tiếp `/SellerOrders/Details/{orderIdCuaShop2}` để xác nhận hệ thống trả về `403 Forbidden` / Access Denied (chống IDOR).

## 4. Kết quả & Hạn chế
- Đã hoàn thành đầy đủ các đầu việc KT01–KT10, tái sử dụng bảng `Shop`, `User`, `Order`, `OrderItem`, `ShippingDetail`, `Payment` mà không tạo bảng thừa hay sửa Migration.
- Hạn chế: Biểu đồ Chart.js tải qua CDN nên cần kết nối Internet khi mở trình duyệt (các bảng số liệu và KPI vẫn hiển thị đầy đủ khi offline).
