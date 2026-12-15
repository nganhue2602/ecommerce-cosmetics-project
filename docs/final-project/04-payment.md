
## 1. Mục tiêu

Trong quá trình xây dựng hệ thống thương mại điện tử dịch vụ giặt ủi WASHUP theo mô hình **Sàn thương mại điện tử dịch vụ trung gian (Multi-vendor Service Marketplace)**, tôi phụ trách nghiên cứu, thiết kế và phát triển phân hệ **Thanh toán (Payment)**.

Mục tiêu chính là tự động hóa quy trình xác nhận giao dịch tài chính cho đơn hàng, nâng cao trải nghiệm người dùng, đảm bảo tính minh bạch giữa khách hàng, chủ tiệm giặt và sàn WASHUP; đồng thời đáp ứng yêu cầu bắt buộc của đồ án môn học về việc tích hợp cổng thanh toán trực tuyến thử nghiệm (**VNPay Sandbox**).

Các công việc chính được tập trung triển khai gồm:

- Rà soát và xây dựng Model `Payment.cs`, định nghĩa cấu trúc bảng dữ liệu thanh toán trong SQLite (`washup.db`) và cấu hình ánh xạ Entity Framework Core trong `ApplicationDbContext.cs`.
- Tích hợp thành công **Cổng thanh toán VNPay Sandbox** hỗ trợ 02 phương thức thanh toán trong phạm vi MVP: Thanh toán khi nhận hàng (COD) và Thanh toán trực tuyến qua cổng VNPay.
- Phát triển thư viện xử lý mã hóa bảo mật `VnPayLibrary.cs`, thực hiện chuẩn hóa danh sách tham số \\(vnp\_*\\), băm chữ ký số **HMAC-SHA512** chống gian lận và sửa đổi dữ liệu (Tampering).
- Xây dựng `PaymentController.cs` để quản lý luồng khởi tạo yêu cầu thanh toán (`CreatePaymentUrl`) và tiếp nhận phản hồi kết quả giao dịch (`Callback`).
- Quản lý các chuỗi mã xác thực nhạy cảm (`TmnCode`, `HashSecret`) thông qua **biến môi trường (Environment Variables)** tuân thủ tiêu chuẩn an toàn thông tin (NFR-11).
- Xây dựng cơ chế chống lặp giao dịch (**Idempotency**) xử lý thông báo ngầm IPN (Instant Payment Notification) từ máy chủ VNPay.
- Thực hiện kiểm thử toàn diện (E2E Testing), tạo Pull Request #84 merge nhánh `ha-my/storage` vào nhánh chính `main` của dự án.

---

## 2. Chức năng

### 2.1. Thanh toán khi nhận hàng (COD - Cash on Delivery)

Chức năng thanh toán COD cho phép khách hàng thanh toán trực tiếp bằng tiền mặt cho nhân viên giao nhận sau khi hoàn tất dịch vụ giặt ủi:

- Ghi nhận phương thức thanh toán `COD` tại màn hình Checkout.
- Khởi tạo bản ghi `Payment` với trạng thái mặc định `Pending` trong CSDL.
- Liên kết trực tiếp bản ghi thanh toán với mã đơn hàng tổng (`OrderId`).

### 2.2. Thanh toán trực tuyến qua cổng VNPay Sandbox

Chức năng cho phép khách hàng thực hiện giao dịch thử nghiệm thông qua cổng VNPay Sandbox bằng tài khoản thẻ nội địa ngân hàng NCB giả lập:

- Tiếp nhận yêu cầu thanh toán trực tuyến từ giỏ hàng / trang Checkout.
- Tự động quy đổi mệnh giá tiền tệ sang đơn vị Đồng nhân với \\(100\\) theo chuẩn API VNPay 2.1.0 (ví dụ: \\(60.000 \text{ VNĐ} \rightarrow 6.000.000\\)).
- Chuyển hướng người dùng sang giao diện cổng thanh toán an toàn `https://sandbox.vnpayment.vn/paymentv2/vpcpay.html`.
- Hỗ trợ tài khoản thẻ kiểm thử: Ngân hàng NCB (`9704198526191432198`, ngày phát hành `07/15`, OTP `123456`).

### 2.3. Khởi tạo yêu cầu thanh toán (Payment Request Generation)

Chức năng đóng gói dữ liệu giao dịch hoàn toàn phía Server (Backend) để đảm bảo tính an toàn tài chính:

- Truy vấn số tiền thực tế `TotalAmount` trực tiếp từ CSDL SQLite (`washup.db`) nhằm chống hành vi sửa giá từ trình duyệt Client.
- Sinh mã tham chiếu duy nhất `PaymentRef` (`vnp_TxnRef`) tương ứng với `OrderId`.
- Khởi tạo bản ghi `Payment` ở trạng thái `Pending` trước khi chuyển hướng khỏi trang web.
- Sắp xếp danh sách tham số theo thứ tự a-z và thực hiện mã hóa chữ ký băm **HMAC-SHA512** bằng chuỗi secret key `vnp_HashSecret`.

### 2.4. Tiếp nhận kết quả giao dịch và xử lý Callback (Return URL)

Chức năng tiếp nhận phản hồi từ cổng VNPay khi trình duyệt khách hàng chuyển hướng về địa chỉ `/Payment/Callback`:

- Trích xuất toàn bộ tham số phản hồi \\(vnp\_*\\), tự băm lại HMAC-SHA512 phía Server để đối soát chữ ký số `vnp_SecureHash`.
- **Trường hợp chữ ký KHÔNG hợp lệ (Invalid Checksum):** Cảnh báo giả mạo, **tuyệt đối giữ nguyên CSDL ở trạng thái `Pending`** và trả về thông báo lỗi.
- **Trường hợp chữ ký HỢP LỆ:** Đối soát mã kết quả `vnp_ResponseCode`:
  - Mã **`00`**: Giao dịch thành công \\(\rightarrow\\) Cập nhật `PaymentStatus = Paid` và lưu mã giao dịch `vnp_TransactionNo`.
  - Mã **`24`**: Người dùng hủy giao dịch \\(\rightarrow\\) Cập nhật `PaymentStatus = Cancelled`.

### 2.5. Xử lý IPN ngầm (Instant Payment Notification) và Chống lặp giao dịch (Idempotency)

Chức năng lắng nghe thông báo ngầm từ Server máy chủ VNPay đến URL IPN của hệ thống WASHUP:

- Xác thực chữ ký băm HMAC-SHA512 độc lập với thao tác của trình duyệt người dùng.
- Kiểm tra trạng thái hiện tại của bản ghi `Payment` trong CSDL. Nếu bản ghi đã ở trạng thái kết thúc (`Paid` hoặc `Cancelled`), hệ thống giữ nguyên CSDL và phản hồi JSON `{"RspCode":"00","Message":"Confirm Success"}`.
- Ngăn chặn triệt để hiện tượng F5 tải lại trang hay thông báo IPN lặp làm sai lệch dữ liệu tài chính.

---

## 3. File đã sửa

Các file mã nguồn được xây dựng, bổ sung hoặc chỉnh sửa trong phạm vi phân hệ Thanh toán gồm:

### 3.1. Nhóm Model

| File | Nội dung thực hiện |
|---|---|
| `Payment.cs` | Xây dựng Model biểu diễn bản ghi thanh toán (PaymentId, OrderId, PaymentMethod, PaymentProvider, Amount, TransactionId, PaymentStatus, CreatedAt). |
| `Order.cs` | Rà soát và thiết lập mối quan hệ 1-N với danh sách các bản ghi `Payment`. |

### 3.2. Nhóm Data và Service / Library

| File | Nội dung thực hiện |
|---|---|
| `ApplicationDbContext.cs` | Khai báo `DbSet<Payment>`, cấu hình ánh xạ tên bảng SQLite và thiết lập quan hệ khóa ngoại với `Order` (chống xóa lan truyền `DeleteBehavior.Restrict`). |
| `VnPayLibrary.cs` | Xây dựng thư viện mã hóa: thu thập tham số `SortedList`, băm **HMAC-SHA512**, tạo URL chuyển hướng và xác thực chữ ký `ValidateSignature`. |
| `appsettings.json` | Cấu hình các tham số kết nối VNPay (`BaseUrl`, `PaymentBackReturnUrl`, `Command`, `Version`, `CurrCode`, `Locale`). |
| `appsettings.Development.json` | Khai báo các thông tin nhạy cảm (`TmnCode`, `HashSecret`) cho môi trường lập trình local (được đưa vào `.gitignore`). |

### 3.3. Nhóm Controller

| File | Nội dung thực hiện |
|---|---|
| `PaymentController.cs` | Triển khai Action `CreatePaymentUrl` (tạo yêu cầu thanh toán) và `Callback` (nhận kết quả, đối soát chữ ký số và cập nhật CSDL SQLite). |

### 3.4. Nhóm View và giao diện

| Nhóm chức năng | Các View / File giao diện | Nội dung thực hiện |
|---|---|---|
| Thanh toán Checkout | `Checkout.cshtml` | Tích hợp các tùy chọn phương thức thanh toán (COD, VNPay Sandbox) và nút bấm kích hoạt thanh toán. |
| Kết quả giao dịch | `Callback.cshtml` | Xây dựng trang hiển thị thông báo kết quả thanh toán (Thành công / Thất bại), mã đơn hàng và mã giao dịch VNPay. |

---

## 4. Quy trình xử lý

### 4.1. Quy trình khởi tạo thanh toán VNPay Sandbox

```text
                          ┌───────────────────────────┐
                          │ KHÁCH HÀNG BẤM THANH TOÁN │
                          └─────────────┬─────────────┘
                                        │
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│ 1. PaymentController tiếp nhận OrderId ➔ Truy vấn CSDL lấy TotalAmount thực tế  │
└───────────────────────────────────────┬─────────────────────────────────────────┘
                                        │
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│ 2. Khởi tạo bản ghi Payment ở trạng thái "Pending" trong CSDL SQLite (washup.db)│
└───────────────────────────────────────┬─────────────────────────────────────────┘
                                        │
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│ 3. VnPayLibrary đóng gói tham số vnp_* (vnp_Amount = TotalAmount * 100)        │
│    Sắp xếp danh sách tham số theo thứ tự a-z trong SortedList                   │
└───────────────────────────────────────┬─────────────────────────────────────────┘
                                        │
                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│ 4. Băm chữ ký số HMAC-SHA512 bằng chuỗi bí mật vnp_HashSecret                    │
│    Tạo đường dẫn URL chuyển hướng chứa chuỗi Checksum vnp_SecureHash            │
└───────────────────────────────────────┬─────────────────────────────────────────┘
                                        │
                                        ▼
                          ┌───────────────────────────┐
                          │ REDIRECT SANG CỔNG VNPAY  │
                          │        SANDBOX            │
                          └───────────────────────────┘
```

1. Khách hàng bấm **"Thanh toán VNPay"** tại trang Checkout.
2. `PaymentController` tiếp nhận `OrderId`, xác thực quyền truy cập và lấy số tiền `TotalAmount` từ CSDL.
3. Hệ thống tạo bản ghi `Payment` mới ở trạng thái `Pending`.
4. `VnPayLibrary` quy đổi số tiền, sắp xếp tham số a-z và băm chữ ký **HMAC-SHA512**.
5. Backend trả về lệnh `Redirect(paymentUrl)` chuyển hướng trình duyệt sang cổng VNPay Sandbox.

### 4.2. Quy trình xử lý Callback và đối soát chữ ký số

1. Khách hàng hoàn tất thao tác nhập thẻ NCB và OTP trên cổng VNPay Sandbox.
2. VNPay chuyển hướng trình duyệt về URL `/Payment/Callback` kèm danh sách tham số phản hồi và chữ ký `vnp_SecureHash`.
3. `PaymentController` đọc các tham số \\(vnp\_*\\), gọi hàm `ValidateSignature` tự băm lại HMAC-SHA512 để so sánh với chữ ký VNPay gửi về.
4. **Kiểm tra chữ ký:**
   - **Không khớp chữ ký:** Ghi log cảnh báo can thiệp dữ liệu, **giữ nguyên CSDL ở trạng thái `Pending`**, hiển thị trang báo lỗi chữ ký không hợp lệ.
   - **Chữ ký hợp lệ:** Tiếp tục đối soát mã `vnp_ResponseCode`:
     - Mã `00`: Cập nhật `PaymentStatus = Paid`, lưu mã giao dịch `vnp_TransactionNo` vào SQLite.
     - Mã `24`: Cập nhật `PaymentStatus = Cancelled`.
5. Chuyển hướng người dùng đến View `Callback.cshtml` hiển thị thông báo kết quả.

### 4.3. Quy trình xử lý IPN ngầm và chống lặp giao dịch (Idempotency)

1. Máy chủ VNPay gửi request HTTP POST ngầm (Server-to-Server) tới địa chỉ IPN của WASHUP.
2. Backend đối soát chữ ký ngầm bằng `ValidateSignature`.
3. Backend truy vấn bản ghi `Payment` theo `vnp_TxnRef`:
   - Nếu bản ghi đã ở trạng thái `Paid` hoặc `Cancelled` (giao dịch đã kết thúc trước đó qua Callback): Hệ thống không cập nhật lại CSDL.
   - Phản hồi dữ liệu JSON chuẩn `{"RspCode":"00","Message":"Confirm Success"}` cho máy chủ VNPay.

---

## 5. Hướng dẫn kiểm thử

### 5.1. Chuẩn bị môi trường

Yêu cầu môi trường kiểm thử:

- .NET SDK 10 (hoặc .NET 8/9 trở lên).
- Visual Studio Code hoặc Visual Studio 2022.
- CSDL SQLite (`washup.db`).
- Tài khoản thẻ test VNPay Sandbox:
  - **Ngân hàng:** NCB
  - **Số thẻ:** `9704198526191432198`
  - **Tên chủ thẻ:** `NGUYEN VAN A`
  - **Ngày phát hành:** `07/15`
  - **Mã OTP:** `123456`

Mở Terminal tại thư mục gốc của dự án và thực hiện khôi phục gói phụ thuộc:

```powershell
dotnet restore
```

Kiểm tra khả năng biên dịch dự án:

```powershell
dotnet build .\src\Washup.Web\Washup.Web.csproj
```

Khởi chạy ứng dụng WASHUP:

```powershell
dotnet run --project .\src\Washup.Web\Washup.Web.csproj
```

Ứng dụng khởi chạy thành công tại địa chỉ `http://localhost:5050`.

### 5.2. Kiểm thử thanh toán thành công qua VNPay (NCB test card)

| STT | Nội dung kiểm thử | Thao tác thực hiện | Kết quả mong đợi |
|---|---|---|---|
| 1 | Chọn thanh toán VNPay | Tại trang Checkout (`http://localhost:5050/checkout.html`), chọn radio button "VNPay Sandbox" và bấm Thanh toán. | Trình duyệt chuyển hướng thành công sang `https://sandbox.vnpayment.vn/paymentv2/vpcpay.html`. |
| 2 | Nhập thông tin thẻ test NCB | Chọn ngân hàng NCB, nhập số thẻ `9704198526191432198`, tên `NGUYEN VAN A`, ngày `07/15`. | Cổng VNPay xác nhận thẻ hợp lệ và chuyển sang màn hình nhập OTP. |
| 3 | Xác thực OTP | Nhập OTP `123456` và bấm Xác nhận. | VNPay xử lý thành công và redirect về địa chỉ `http://localhost:5050/Payment/Callback`. |
| 4 | Kiểm tra trang kết quả | Quan sát giao diện Callback trả về. | Màn hình hiển thị "Thanh toán thành công!", Mã đơn hàng, Mã giao dịch VNPay và trạng thái màu xanh. |
| 5 | Kiểm tra CSDL SQLite | Mở file `washup.db` xem bảng `Payment`. | Bản ghi `Payment` được lưu với `PaymentStatus = Paid` và `TransactionId` tương ứng. |


### 5.3. Kiểm thử người dùng hủy giao dịch (Mã 24)

| STT | Nội dung kiểm thử | Thao tác thực hiện | Kết quả mong đợi |
|---|---|---|---|
| 1 | Hủy giao dịch tại cổng VNPay | Tại màn hình nhập OTP trên VNPay Sandbox, bấm nút "Hủy thanh toán". | Cổng VNPay chuyển hướng về trang Callback kèm mã `vnp_ResponseCode = 24`. |
| 2 | Kiểm tra xử lý CSDL | Mở CSDL SQLite `washup.db` kiểm tra bản ghi `Payment`. | Trang Callback thông báo giao dịch bị hủy, CSDL lưu `PaymentStatus = Cancelled`. |

### 5.4. Kiểm thử chữ ký bảo mật (Security Validation Test)

| STT | Nội dung kiểm thử | Thao tác thực hiện | Kết quả mong đợi |
|---|---|---|---|
| 1 | Giả mạo số tiền trên URL Callback | Cố tình sửa tham số `vnp_Amount` trên thanh địa chỉ URL Callback từ `6000000` thành `1000000` rồi nhấn Enter. | Hàm `ValidateSignature` phát hiện sai chữ ký băm SHA512. |
| 2 | Bảo vệ CSDL | Kiểm tra trạng thái bản ghi trong SQLite. | Backend báo lỗi "Chữ ký không hợp lệ!", **giữ nguyên CSDL ở trạng thái `Pending`**, chống gian lận 100%. |

### 5.5. Kiểm tra CSDL SQLite

Mở extension SQLite Viewer trong VS Code hoặc công cụ DB Browser for SQLite để kiểm tra bảng `Payment`:

```sql
SELECT PaymentId, OrderId, PaymentMethod, PaymentProvider, Amount, TransactionId, PaymentStatus, CreatedAt 
FROM Payment 
ORDER BY PaymentId DESC;
```
---

## 6. Kết quả và hạn chế

### 6.1. Kết quả đạt được

Trong quá trình thực hiện dự án WASHUP, các kết quả chính đã hoàn thiện gồm:

- Triển khai thành công phân hệ Thanh toán hỗ trợ 02 phương thức COD và VNPay Sandbox.
- Xây dựng lớp mã hóa `VnPayLibrary.cs` đáp ứng chuẩn băm bảo mật **HMAC-SHA512**, đối soát chữ ký số Server-side an toàn chống sửa đổi tham số (Tampering).
- Quản lý 100% mã bí mật (`TmnCode`, `HashSecret`) qua biến môi trường tuân thủ tiêu chuẩn NFR-11.
- Ánh xạ CSDL chuẩn hóa giữa bảng `Payment` và `Order` trong SQLite với ràng buộc chống xóa lan truyền `DeleteBehavior.Restrict`.
- Tích hợp thành công cơ chế chống lặp giao dịch (**Idempotency**) cho luồng phản hồi.
- Hoàn thành kiểm thử E2E trôi chảy, merge thành công Pull Request #84 từ nhánh `ha-my/storage` vào nhánh `main` dự án nhóm.

### 6.2. Hạn chế và nội dung cần lưu ý

- **Hạn chế môi trường Localhost:** Ứng dụng chạy thử nghiệm ở địa chỉ `http://localhost:5050` nên chưa thể nhận trực tiếp luồng IPN ngầm từ máy chủ VNPay (cần tên miền thật có HTTPS hoặc cấu hình ngrok).
- **Phạm vi Sandbox:** Sử dụng tài khoản thẻ ngân hàng giả lập NCB trên môi trường kiểm thử VNPay Sandbox, chưa phát sinh dòng tiền thực tế.
- **Chức năng mở rộng:** Hiện tại chưa triển khai API hoàn tiền tự động (Refund API) khi đơn hàng bị hủy từ phía Quản trị viên.
- **Hướng phát triển tiếp theo:** Đăng ký tên miền HTTPS công khai để tiếp nhận IPN tự động và mở rộng tích hợp thêm cổng ví điện tử MoMo Sandbox.
