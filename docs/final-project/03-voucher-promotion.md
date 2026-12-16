# Voucher và chương trình khuyến mãi WASHUP

## 1. Mục tiêu

Thùy Duyên phụ trách chức năng voucher và chương trình khuyến mãi theo [issue #74](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues/74). Phạm vi gồm kiểm tra điều kiện sử dụng, tính ưu đãi, hiển thị dự toán trong giỏ hàng, ghi nhận lượt dùng khi tạo đơn và quản lý voucher trong khu vực Admin. Nội dung tương ứng với mục 3.6 của báo cáo nhóm.

## 2. Chức năng

### 2.1. Xem trước và áp dụng voucher

Khách có thể lưu mã từ trang chủ và nhập mã trong giỏ hàng. Máy chủ chuẩn hóa mã thành chữ hoa rồi kiểm tra trạng thái, thời hạn, số lượt còn lại và mức chi tiêu tối thiểu. Nếu mã thuộc một chương trình khuyến mãi, hệ thống kiểm tra cả trạng thái và thời hạn của chương trình.

| Mã mẫu | Điều kiện và cách tính |
| --- | --- |
| GIAM10 | Giảm 10% tiền dịch vụ, tối đa 50.000 đồng. |
| GIAM20K | Giảm 20.000 đồng khi tiền dịch vụ từ 150.000 đồng. |
| FREESHIP | Miễn phí giao nhận khi tiền dịch vụ từ 200.000 đồng. Phí giao nhận về 0 đồng và trường tiền giảm dịch vụ vẫn bằng 0. |

Các ngưỡng trên thuộc dữ liệu mẫu. Mã đã tồn tại sử dụng cấu hình đang lưu trong cơ sở dữ liệu. Tiền giảm được giới hạn theo tiền dịch vụ và mức giảm tối đa của mã nếu có.

### 2.2. Tạo đơn và cập nhật lượt sử dụng

CartQuoteController dựng lại giỏ hàng phía máy chủ. MultiShopCheckoutService nhóm dịch vụ theo tiệm, tính phí giao nhận và xét voucher dựa trên tiền dịch vụ của từng tiệm. Thao tác xem trước giữ nguyên UsedCount.

Khi khách xác nhận đặt hàng, CheckoutController tính lại số tiền và gọi ApplyToNewOrderAsync trong giao dịch SQLite. Lượt dùng chỉ tăng khi voucher còn lượt. Đơn hàng, chi tiết đơn và lượt dùng được lưu trong cùng giao dịch. Nếu việc tạo đơn bị hoàn tác thì lượt dùng cũng được hoàn tác.

### 2.3. Quản lý voucher và khuyến mãi

Admin có thể tạo, chỉnh sửa, bật hoặc tắt voucher và chương trình khuyến mãi. Hệ thống kiểm tra mã trùng, thời gian hiệu lực, ngưỡng sử dụng và giới hạn lượt trước khi lưu.

## 3. Cơ sở dữ liệu và mã nguồn

| Thành phần | Vai trò |
| --- | --- |
| Promotion | Lưu thông tin, thời hạn và trạng thái của chương trình. Một chương trình có thể liên kết nhiều voucher. |
| Voucher | Lưu mã duy nhất, loại ưu đãi, ngưỡng sử dụng, giá trị giảm, mức giảm tối đa và số lượt đã dùng. PromotionId có thể để trống. |
| Order | Lưu mã voucher tùy chọn, tiền dịch vụ, tiền giảm, phí giao nhận và tổng tiền đã chốt. |

- [VoucherService](../../src/Washup.Web/Services/VoucherService.cs)
- [MultiShopCheckoutService](../../src/Washup.Web/Services/MultiShopCheckoutService.cs)
- [CartQuoteController](../../src/Washup.Web/Controllers/CartQuoteController.cs)
- [CheckoutController](../../src/Washup.Web/Controllers/CheckoutController.cs)
- [AdminVouchersController](../../src/Washup.Web/Controllers/AdminVouchersController.cs)
- [Ghi chú kỹ thuật của PR voucher](../voucher-promotion.md)

## 4. Kiểm thử và minh chứng

| Tình huống | Kết quả đã ghi nhận |
| --- | --- |
| GIAM10 trên giỏ 100.000 đồng, phí giao nhận 20.000 đồng | Giảm 10.000 đồng, tổng dự kiến 110.000 đồng. |
| GIAM20K trên giỏ 100.000 đồng | Hiện thông báo chưa đạt mức tối thiểu 150.000 đồng, tổng dự kiến vẫn là 120.000 đồng. |
| GIAM20K trên giỏ 200.000 đồng, phí giao nhận 20.000 đồng | Giảm 20.000 đồng, tổng dự kiến 200.000 đồng. |
| FREESHIP khi tiền dịch vụ đạt 200.000 đồng | Phí giao nhận về 0 đồng, tổng dự kiến 200.000 đồng. |
| Nhập mã không tồn tại | Giỏ hàng báo lỗi và giữ nguyên các khoản tiền. |
| Đặt đơn COD trên bản tích hợp tại commit 3cfb05b | Đơn demo số 17 lưu tổng 245.000 đồng. UsedCount vẫn bằng 0 khi xem trước và tăng lên 1 sau khi lưu đơn. |

Theo [comment bàn giao của Duyên](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues/74#issuecomment-7606198529), bộ kiểm thử voucher đạt **16/16 ca** tại lần kiểm tra tích hợp đó. Comment đính kèm ảnh giỏ hàng, kết quả đặt đơn, chi tiết đơn và bản Word. Mã kiểm thử nằm trong [VoucherTests.cs](../../tests/Washup.Tests/VoucherTests.cs).

## 5. Tích hợp và bàn giao

- [PR #82 về voucher và schema chung](https://github.com/nganhue2602/ecommerce-cosmetics-project/pull/82)
- [PR #87 về tích hợp checkout](https://github.com/nganhue2602/ecommerce-cosmetics-project/pull/87)
- [Issue bàn giao #74](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues/74)
