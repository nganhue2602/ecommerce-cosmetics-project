# Voucher và chương trình khuyến mãi

Voucher áp dụng cho tiền dịch vụ trước phí giao nhận. Một đơn có thể gắn một voucher qua `Order.VoucherId`. Một voucher có thể thuộc một chương trình qua `Voucher.PromotionId`. Hai khóa ngoại cho phép để trống. Mã voucher được chuẩn hóa thành chữ hoa và có chỉ mục duy nhất.

| Mã demo | Điều kiện |
| --- | --- |
| `GIAM10` | Giảm 10% tiền dịch vụ, tối đa 50.000đ. |
| `GIAM20K` | Giảm 20.000đ khi tiền dịch vụ từ 150.000đ. |
| `FREESHIP` | Miễn phí giao nhận khi tiền dịch vụ từ 200.000đ. |

Voucher và Promotion dùng schema chung từ migration `CompleteCommerceSchema` của nhóm. Các trường giá tiền dùng `decimal`, `Description` và `UpdatedAt` có thể để trống. Ngưỡng ở bảng trên áp dụng khi tạo dữ liệu demo mới. Mã đã có trong database giữ cấu hình đã lưu. Tạo dữ liệu demo trong môi trường Development tại thư mục dự án.

```sh
dotnet run -- --seed-demo
```

Admin vào tài khoản rồi chọn **Quản lý voucher và khuyến mãi**. Trang giao nhận `/Shipping` dùng số tiền dịch vụ mẫu để xem trước. Chức năng xem trước chỉ đọc dữ liệu và giữ nguyên số lượt dùng.

## Tích hợp Checkout

Checkout lấy giá từ dịch vụ và giỏ hàng phía máy chủ, tính phí bằng `ShippingService`, mở transaction SQLite rồi thêm `Order` vào cùng `ApplicationDbContext`. Gọi `ApplyToNewOrderAsync` trước khi lưu đơn và trước khi chuyển sang thanh toán.

```csharp
await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
db.Orders.Add(order);
var quote = await vouchers.ApplyToNewOrderAsync(order, voucherCode, subtotal, shippingFee, cancellationToken);

// Nếu quote.Error có thông báo, trả lỗi và kết thúc transaction tại đây.
// Khi thành công, thêm các OrderItem của đơn trước khi lưu.
await db.SaveChangesAsync(cancellationToken);
await transaction.CommitAsync(cancellationToken);
```

Khi hợp lệ, service điền `Order.Subtotal`, `Order.VoucherId`, `Order.Discount`, `Order.ShippingFee` và `Order.TotalAmount`. Với FREESHIP, phí giao nhận hiệu lực là 0 và khoản giảm tiền dịch vụ vẫn là 0. Số lượt chỉ tăng khi transaction lưu đơn được commit. Nếu Checkout hỗ trợ gửi lại yêu cầu, dùng cơ chế chống tạo trùng đơn tại điểm tạo đơn. Quy tắc phân bổ ưu đãi giữa nhiều tiệm phụ thuộc thiết kế Checkout của nhóm.

Ở phiên bản repo dùng làm cơ sở cho PR, chưa có Checkout tạo đơn từ giỏ hàng. Trang giao nhận hiện có chỉ cho xem trước voucher và lưu thông tin giao nhận độc lập. Phần kiểm thử SQLite kiểm tra trực tiếp service, kể cả trường hợp commit và rollback đơn.
