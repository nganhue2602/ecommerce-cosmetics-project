# Voucher và chương trình khuyến mãi WASHUP

## 1. Mục tiêu

Phần em phụ trách là voucher và chương trình khuyến mãi, tương ứng mục 3.6 của báo cáo nhóm. Em làm phần áp mã trong giỏ hàng, tính lại ưu đãi khi đặt đơn và quản lý mã trong trang Admin. [Issue bàn giao #74](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues/74)

## 2. Chức năng

### 2.1. Áp mã trong giỏ hàng

Khách có thể lưu mã từ trang chủ rồi nhập mã ở giỏ hàng để xem số tiền phải trả. Khi nhận mã, máy chủ bỏ khoảng trắng ở hai đầu, đổi mã thành chữ hoa rồi kiểm tra hạn dùng, số lượt còn lại và tiền dịch vụ tối thiểu. Nếu mã gắn với một chương trình khuyến mãi, hệ thống kiểm tra thêm chương trình đó có đang hoạt động và còn hạn hay không.

| Mã mẫu | Điều kiện áp dụng |
| --- | --- |
| GIAM10 | Giảm 10% tiền dịch vụ, tối đa 50.000 đồng. |
| GIAM20K | Giảm 20.000 đồng khi tiền dịch vụ từ 150.000 đồng. |
| FREESHIP | Miễn phí giao nhận khi tiền dịch vụ từ 200.000 đồng. Hệ thống đưa phí giao nhận về 0 đồng. |

Bảng trên ghi cấu hình của ba mã mẫu. Khi Admin chỉnh điều kiện của mã, giỏ hàng sẽ tính theo cấu hình mới lưu trong cơ sở dữ liệu.

### 2.2. Áp mã khi đặt đơn

Nếu giỏ có dịch vụ của nhiều tiệm, hệ thống tách giỏ theo từng tiệm rồi tính phí giao nhận và kiểm tra điều kiện áp mã trên phần tiền dịch vụ của tiệm đó. Ví dụ, với GIAM20K, một tiệm có 160.000 đồng tiền dịch vụ thì được giảm 20.000 đồng, còn tiệm có 100.000 đồng thì chưa đủ điều kiện.

Số lượt dùng vẫn giữ nguyên khi khách xem dự toán. Lúc khách xác nhận, máy chủ kiểm tra lại mã và tổng tiền trước khi lưu. Đơn hàng và lượt dùng được ghi trong cùng một giao dịch SQLite. Nếu lưu đơn lỗi và giao dịch bị hoàn tác, lượt dùng cũng được hoàn tác.

### 2.3. Quản lý mã và chương trình khuyến mãi

Admin có thể tạo, sửa, bật hoặc tắt voucher và chương trình khuyến mãi. Khi lưu mã, ứng dụng kiểm tra trùng mã, ngày hiệu lực, mức sử dụng tối thiểu và giới hạn lượt dùng.

## 3. Cơ sở dữ liệu và mã nguồn

| Bảng | Dữ liệu lưu |
| --- | --- |
| Promotion | Tên, thời hạn và trạng thái của chương trình. Một chương trình có thể gắn nhiều voucher. |
| Voucher | Mã, loại và mức giảm, tiền dịch vụ tối thiểu, mức giảm tối đa và số lượt đã dùng. Voucher có thể tạo riêng hoặc gắn với Promotion. |
| Order | Voucher đã dùng nếu có, tiền dịch vụ, phí giao nhận, tiền giảm và tổng tiền lúc đặt đơn. |

- [VoucherService](../../src/Washup.Web/Services/VoucherService.cs) kiểm tra điều kiện, tính số tiền và tăng lượt dùng khi lưu đơn.
- [CartQuoteController](../../src/Washup.Web/Controllers/CartQuoteController.cs) lấy lại thông tin giỏ và trả dự toán.
- [MultiShopCheckoutService](../../src/Washup.Web/Services/MultiShopCheckoutService.cs) chia giỏ theo tiệm và xét ưu đãi riêng.
- [CheckoutController](../../src/Washup.Web/Controllers/CheckoutController.cs) kiểm tra lại chi phí trước khi tạo đơn.
- [AdminVouchersController](../../src/Washup.Web/Controllers/AdminVouchersController.cs) quản lý cấu hình mã và chương trình.

## 4. Kiểm thử và minh chứng

| Ca thử | Kết quả ghi nhận |
| --- | --- |
| GIAM10 với 100.000 đồng tiền dịch vụ và 20.000 đồng phí giao nhận | Giảm 10.000 đồng, tổng còn 110.000 đồng. |
| GIAM20K với 100.000 đồng tiền dịch vụ | Báo chưa đạt ngưỡng 150.000 đồng, tổng dự kiến vẫn là 120.000 đồng. |
| GIAM20K với 200.000 đồng tiền dịch vụ và 20.000 đồng phí giao nhận | Giảm 20.000 đồng, tổng còn 200.000 đồng. |
| FREESHIP với 200.000 đồng tiền dịch vụ | Phí giao nhận về 0 đồng, tổng dự kiến còn 200.000 đồng. |
| Nhập mã không tồn tại | Giỏ hàng báo lỗi và giữ nguyên tổng tiền. |
| Đặt đơn COD ở commit 3cfb05b | Đơn demo số 17 lưu tổng 245.000 đồng. UsedCount bằng 0 lúc xem trước và tăng lên 1 sau khi lưu đơn. |

Ở lần kiểm tra sau tích hợp, em ghi nhận 16/16 ca trong bộ kiểm thử voucher đạt. Em đã đính kèm ảnh giỏ hàng trước và sau khi áp mã, kết quả đặt đơn COD và chi tiết đơn trong [comment bàn giao](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues/74#issuecomment-7606198529). Các ca tự động nằm trong [VoucherTests.cs](../../tests/Washup.Tests/VoucherTests.cs).

## 5. Link bàn giao

- [PR #82 về voucher và cấu trúc dữ liệu chung](https://github.com/nganhue2602/ecommerce-cosmetics-project/pull/82)
- [PR #87 tích hợp checkout](https://github.com/nganhue2602/ecommerce-cosmetics-project/pull/87)
- [Ghi chú kỹ thuật về voucher](../commerce/voucher-promotion.md)
