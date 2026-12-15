# YT03 – TEST CASE MATRIX

## 1. Mục đích và phạm vi

Tài liệu tổng hợp các trường hợp kiểm thử cho hệ thống WASHUP, bao gồm 9 phân hệ:
Authentication; Catalog and Search; Cart; Checkout and Order; Voucher; Shipping; Payment; Admin and Seller; Review.

Ma trận được xây dựng dựa trên mã nguồn controller, các automated test hiện có và những kết quả kiểm thử đã được ghi nhận.

## 2. Quy ước trạng thái

| Trạng thái | Ý nghĩa |
|---|---|
| Passed | Đã kiểm thử và có kết quả hoặc minh chứng xác nhận |
| Failed | Đã kiểm thử và kết quả không đáp ứng mong đợi |
| Not Run | Chưa thực hiện kiểm thử |
| Blocked | Chưa thể thực hiện do thiếu điều kiện hoặc môi trường |

Lưu ý: Việc xác định quy tắc trong mã nguồn không đồng nghĩa với việc test case đã được thực thi thành công.

## 3. Test environment

- Project: WASHUP
- Framework: ASP.NET Core MVC – .NET 10
- Database: SQLite
- Test branch: yen-tran/testing
- Test URL: http://localhost:5051
- Automated test project: tests/Washup.Tests
- Test data: Tài khoản và dữ liệu demo trong môi trường kiểm thử.

Không sử dụng dữ liệu hoặc thông tin xác thực thật trong quá trình kiểm thử.

---

## 4. Authentication

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| AUTH01 | Đăng nhập với thông tin hợp lệ | Tài khoản đang hoạt động | Nhập email, mật khẩu hợp lệ và đăng nhập | Đăng nhập thành công, chuyển đến trang theo vai trò | Chưa ghi nhận | Not Run | |
| AUTH02 | Đăng nhập với mật khẩu sai | Tài khoản tồn tại | Nhập đúng email nhưng sai mật khẩu | Không cho đăng nhập, hiển thị thông báo phù hợp | Chưa ghi nhận | Not Run | |
| AUTH03 | Đăng nhập với email không tồn tại | Email không có trong hệ thống | Nhập email không tồn tại | Không cho đăng nhập | Chưa ghi nhận | Not Run | |
| AUTH04 | Đăng nhập tài khoản bị khóa | Tài khoản IsActive = false | Nhập thông tin tài khoản bị khóa | Từ chối đăng nhập | Chưa ghi nhận | Not Run | |
| AUTH05 | Đăng ký email đã tồn tại | Email đã được sử dụng | Thử đăng ký bằng email trùng | Hệ thống từ chối đăng ký | Chưa ghi nhận | Not Run | |
| AUTH06 | Truy cập trang yêu cầu đăng nhập khi chưa đăng nhập | Chưa xác thực | Truy cập trang Profile | Yêu cầu đăng nhập hoặc chuyển đến trang xác thực | Chưa ghi nhận | Not Run | |
| AUTH07 | Customer truy cập chức năng Admin | Đã đăng nhập bằng Customer | Truy cập URL quản trị | Không được cấp quyền truy cập | Chưa ghi nhận | Not Run | |

## 5. Catalog and Search

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| CAT01 | Xem danh sách dịch vụ | Có dịch vụ đang hoạt động | Mở trang danh sách dịch vụ | Hiển thị các dịch vụ hợp lệ | Chưa ghi nhận | Not Run | |
| CAT02 | Lọc dịch vụ theo từ khóa | Có nhiều dịch vụ | Nhập từ khóa tìm kiếm | Hiển thị kết quả phù hợp từ khóa | Chưa ghi nhận | Not Run | |
| CAT03 | Xem chi tiết dịch vụ hợp lệ | Dịch vụ đang hoạt động | Mở trang chi tiết dịch vụ | Hiển thị thông tin dịch vụ và cửa hàng | Chưa ghi nhận | Not Run | |
| CAT04 | Truy cập dịch vụ không tồn tại hoặc không hoạt động | ID không hợp lệ hoặc dịch vụ bị khóa | Mở URL chi tiết dịch vụ | Không hiển thị dịch vụ không hợp lệ | Chưa ghi nhận | Not Run | |
| CAT05 | Xem cửa hàng không hoạt động | Cửa hàng hoặc chủ cửa hàng bị khóa | Truy cập trang cửa hàng | Trả về Not Found | Chưa ghi nhận | Not Run | |
| CAT06 | Xem khuyến mãi hết hạn hoặc hết lượt | Voucher không còn đủ điều kiện | Gọi API danh sách khuyến mãi | Không trả về voucher không hợp lệ | Chưa ghi nhận | Not Run | |

## 6. Cart

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| CART01 | Thêm dịch vụ hợp lệ vào giỏ | Dịch vụ và cửa hàng đang hoạt động | Chọn dịch vụ, nhập số lượng và thêm vào giỏ | Dịch vụ được thêm vào giỏ | Chưa ghi nhận | Not Run | |
| CART02 | Thêm dịch vụ không hoạt động | Dịch vụ bị khóa | Gửi yêu cầu thêm dịch vụ | Hệ thống từ chối thao tác | Chưa ghi nhận | Not Run | |
| CART03 | Nhập số lượng bằng 0 hoặc âm | Có dịch vụ trong danh sách | Nhập số lượng không hợp lệ | Hệ thống từ chối số lượng | Chưa ghi nhận | Not Run | |
| CART04 | Nhập số lượng vượt giới hạn | Số lượng lớn hơn 100 | Thêm hoặc cập nhật giỏ | Hệ thống từ chối số lượng vượt giới hạn | Chưa ghi nhận | Not Run | |
| CART05 | Cập nhật số lượng trong giỏ | Có sản phẩm trong giỏ | Thay đổi số lượng hợp lệ | Giỏ hàng cập nhật đúng | Chưa ghi nhận | Not Run | |
| CART06 | Xóa dịch vụ hoặc làm trống giỏ | Giỏ hàng có dữ liệu | Thực hiện xóa một dịch vụ hoặc xóa toàn bộ | Dữ liệu giỏ được cập nhật chính xác | Chưa ghi nhận | Not Run | |

## 7. Checkout and Order

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| ORD01 | Truy cập checkout khi chưa đăng nhập | Chưa xác thực | Truy cập trang checkout | Yêu cầu đăng nhập | Chưa ghi nhận | Not Run | |
| ORD02 | Checkout khi không có dịch vụ được chọn | Customer đã đăng nhập | Mở checkout với giỏ trống hoặc không chọn dịch vụ | Không tạo đơn hàng | Chưa ghi nhận | Not Run | |
| ORD03 | Checkout nhiều cửa hàng | Giỏ có dịch vụ từ nhiều shop | Tiến hành checkout | Tách đơn theo từng shop, tính phí riêng | Quote nhiều cửa hàng đã có automated test | Passed | Automated test – MultiShopCheckoutServiceTests |
| ORD04 | Thay đổi giá dịch vụ trước khi đặt hàng | Giá trong giỏ khác giá hiện tại trong DB | Thay đổi dữ liệu phía trình duyệt rồi gửi checkout | Server tính lại theo giá trong DB | Chưa ghi nhận thực nghiệm | Not Run | |
| ORD05 | Gửi lại yêu cầu đặt hàng cùng CheckoutToken | Có CheckoutToken hợp lệ | Gửi lặp yêu cầu đặt hàng với cùng token | Không tạo đơn trùng | Chưa ghi nhận thực nghiệm | Not Run | |
| ORD06 | Đặt lịch nhận đồ trong quá khứ | Customer đã đăng nhập | Chọn ngày nhận đồ đã qua | Hệ thống từ chối | Chưa ghi nhận | Not Run | |
| ORD07 | Truy cập đơn hàng của Customer khác | Có hai tài khoản Customer | Đăng nhập tài khoản A, truy cập ID đơn của B | Không được xem đơn của B | Chưa ghi nhận thực nghiệm | Not Run | |
| ORD08 | Hủy đơn COD đủ điều kiện | Đơn Pending, COD chưa thanh toán | Customer gửi yêu cầu hủy | Đơn được chuyển sang Cancelled nếu đủ điều kiện | Chưa ghi nhận | Not Run | |
| ORD09 | Hủy đơn không đủ điều kiện | Đơn không còn Pending hoặc đã thanh toán | Gửi yêu cầu hủy | Không cho tự hủy | Chưa ghi nhận | Not Run | |

## 8. Voucher

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| VOU01 | Áp dụng voucher hợp lệ | Voucher còn hiệu lực, đủ điều kiện | Nhập mã voucher hợp lệ | Tính đúng mức giảm | Automated tests xác nhận các trường hợp hợp lệ | Passed | VoucherTests.cs |
| VOU02 | Nhập mã voucher không tồn tại | Mã BOGUS | Áp dụng mã | Không áp dụng giảm giá | Automated test xác nhận từ chối | Passed | VoucherTests.cs |
| VOU03 | Đơn hàng chưa đạt giá trị tối thiểu | Tổng tiền thấp hơn điều kiện | Áp dụng voucher | Từ chối voucher | Automated test xác nhận | Passed | VoucherTests.cs |
| VOU04 | Voucher hết hạn hoặc chưa đến ngày bắt đầu | Voucher không trong thời gian hiệu lực | Áp dụng voucher | Từ chối voucher | Automated test xác nhận | Passed | VoucherTests.cs |
| VOU05 | Voucher hết lượt sử dụng | UsedCount đạt UsageLimit | Áp dụng voucher | Không cho sử dụng thêm | Automated test xác nhận | Passed | VoucherTests.cs |
| VOU06 | Kiểm tra commit và rollback voucher | Có giao dịch đặt hàng thử nghiệm | Thử commit và rollback giao dịch | Chỉ tăng lượt sử dụng khi giao dịch thành công | Automated test xác nhận | Passed | VoucherTests.cs |
| VOU07 | Quản trị tạo mã voucher trùng | Admin đăng nhập, mã đã tồn tại | Tạo voucher với mã trùng | Hệ thống từ chối lưu | Chưa ghi nhận | Not Run | |
| VOU08 | Quản trị nhập dữ liệu voucher không hợp lệ | Admin đăng nhập | Nhập ngày, loại giảm hoặc giới hạn sử dụng sai | Hệ thống báo lỗi và không lưu dữ liệu sai | Chưa ghi nhận | Not Run | |

## 9. Shipping

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| SHIP01 | Tính phí giao nhận dưới 100.000đ | Giá trị dịch vụ 99.999đ | Gọi ShippingService | Phí giao nhận 30.000đ | Automated test xác nhận | Passed | ShippingServiceTests.cs |
| SHIP02 | Tính phí giao nhận từ 100.000đ đến dưới 300.000đ | Giá trị dịch vụ 100.000đ | Gọi ShippingService | Phí giao nhận 20.000đ | Automated test xác nhận | Passed | ShippingServiceTests.cs |
| SHIP03 | Tính phí giao nhận từ 300.000đ | Giá trị dịch vụ 300.000đ | Gọi ShippingService | Miễn phí giao nhận | Automated test xác nhận | Passed | ShippingServiceTests.cs |
| SHIP04 | Giá trị dịch vụ âm | Giá trị dịch vụ âm | Gọi ShippingService | Ném lỗi ArgumentOutOfRangeException | Automated test xác nhận | Passed | ShippingServiceTests.cs |
| SHIP05 | Tính tổng tiền | Có giá trị dịch vụ và phí giao nhận | Gọi hàm tính tổng | Tổng tiền được tính chính xác | Automated test xác nhận | Passed | ShippingServiceTests.cs |
| SHIP06 | Chọn ngày nhận trong quá khứ | Có biểu mẫu giao nhận | Gửi ngày quá khứ | Hệ thống báo lỗi | Chưa ghi nhận | Not Run | |
| SHIP07 | Chọn khung giờ không hợp lệ | Có biểu mẫu giao nhận | Gửi khung giờ ngoài danh sách | Hệ thống báo lỗi | Chưa ghi nhận | Not Run | |

## 10. Payment

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| PAY01 | IPN có chữ ký không hợp lệ | Payment thử nghiệm | Gửi IPN sai chữ ký | Không xác nhận thanh toán | Automated test xác nhận | Passed | VnPayTests.cs |
| PAY02 | IPN tham chiếu giao dịch không tồn tại | Reference không tồn tại | Gửi IPN | Không xác nhận thanh toán | Automated test xác nhận | Passed | VnPayTests.cs |
| PAY03 | IPN có số tiền không khớp | Số tiền khác DB | Gửi IPN | Không xác nhận thanh toán | Automated test xác nhận | Passed | VnPayTests.cs |
| PAY04 | IPN thanh toán thành công | Payment Pending, dữ liệu hợp lệ | Gửi IPN thành công | Cập nhật trạng thái Paid | Automated test xác nhận | Passed | VnPayTests.cs |
| PAY05 | Gửi IPN lặp lại | Payment đã được xác nhận | Gửi lại IPN | Không xử lý trùng hoặc ghi đè trạng thái Paid | Automated test xác nhận | Passed | VnPayTests.cs |
| PAY06 | Callback khi thanh toán chưa được xác nhận | Payment Pending | Truy cập Callback | Không tự xác nhận thanh toán | Automated test xác nhận | Passed | VnPayTests.cs |
| PAY07 | Kiểm tra thanh toán VNPay thực tế trên giao diện | Cấu hình VNPay phù hợp | Thực hiện quy trình thanh toán Sandbox | Chỉ xác nhận khi phản hồi hợp lệ | Chưa xác nhận cấu hình thực tế | Not Run | |

Lưu ý: Automated tests của VNPay sử dụng cấu hình kiểm thử riêng. Không xem kết quả này là bằng chứng VNPay Sandbox đang được bật và hoạt động trên môi trường chạy ứng dụng.

## 11. Admin and Seller

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| ADM01 | Admin xem danh sách đơn hàng | Đăng nhập Admin | Mở trang quản lý đơn | Hiển thị danh sách đơn hàng | Chưa ghi nhận | Not Run | |
| ADM02 | Customer truy cập trang quản trị đơn | Đăng nhập Customer | Truy cập URL AdminOrders | Bị từ chối quyền | Chưa ghi nhận | Not Run | |
| ADM03 | Seller xem đơn thuộc cửa hàng mình | Đăng nhập Seller | Mở danh sách đơn | Chỉ hiển thị đơn của shop thuộc Seller | Chưa ghi nhận thực nghiệm | Not Run | |
| ADM04 | Seller truy cập đơn của Seller khác | Có hai Seller và hai shop | Seller A mở chi tiết đơn Seller B | Trả về Forbid | Automated test xác nhận IDOR | Passed | AdminSellerOrderTests.cs |
| ADM05 | Seller cập nhật đơn của Seller khác | Có hai Seller | Seller A gửi yêu cầu cập nhật đơn Seller B | Trả về Forbid | Automated test xác nhận | Passed | AdminSellerOrderTests.cs |
| ADM06 | Chuyển trạng thái đơn không hợp lệ | Có đơn Pending | Thử chuyển thẳng sang Completed | Không cho phép bỏ qua trạng thái | Automated test xác nhận | Passed | AdminSellerOrderTests.cs |
| ADM07 | Admin tự khóa tài khoản đang đăng nhập | Đăng nhập Admin | Gửi yêu cầu khóa chính tài khoản | Không cho phép tự khóa | Automated test hiện có kiểm tra Admin vẫn hoạt động | Passed | AdminSellerOrderTests.cs |
| ADM08 | Hoàn tất đơn COD khi chưa xác nhận thu tiền | Đơn có COD Unpaid | Thử chuyển sang Completed mà không xác nhận thu tiền | Không cho phép hoàn tất | Chưa ghi nhận | Not Run | |

## 12. Review

| ID | Test scenario | Preconditions / Test data | Test steps | Expected result | Actual result | Status | Evidence |
|---|---|---|---|---|---|---|---|
| REV01 | Customer gửi đánh giá đơn đã hoàn thành | Đơn Completed thuộc Customer | Gửi đánh giá hợp lệ | Tạo đánh giá Pending | Đã kiểm thử gửi đánh giá và ghi nhận chờ duyệt | Passed | YT10_BUG03_CustomerReviewRetest.png |
| REV02 | Customer đánh giá đơn chưa hoàn thành | Đơn chưa Completed | Thử gửi đánh giá | Hệ thống từ chối | Chưa ghi nhận | Not Run | |
| REV03 | Customer đánh giá đơn của người khác | Có hai Customer | Thay OrderItemId và gửi đánh giá | Hệ thống từ chối | Chưa ghi nhận | Not Run | |
| REV04 | Customer đánh giá trùng OrderItem | OrderItem đã có Review | Gửi đánh giá lần nữa | Hệ thống từ chối | Chưa ghi nhận | Not Run | |
| REV05 | Customer gửi nội dung đánh giá trống | Có OrderItem đủ điều kiện | Gửi đánh giá không có Comment | Hệ thống báo lỗi | Chưa ghi nhận | Not Run | |
| REV06 | Admin phản hồi đánh giá | Có đánh giá cần phản hồi | Admin gửi phản hồi | Phản hồi được lưu và hiển thị sau tải lại | Đã kiểm thử lưu và tải lại phản hồi | Passed | YT10_BUG06_AdminReplyRetest.png |
| REV07 | Customer bình chọn đánh giá của chính mình | Có Review Approved | Gửi yêu cầu HelpfulVotes | Hệ thống từ chối | Chưa ghi nhận | Not Run | |
| REV08 | Customer báo cáo đánh giá của chính mình | Có Review Approved | Gửi yêu cầu báo cáo | Hệ thống từ chối | Chưa ghi nhận | Not Run | |
| REV09 | Customer báo cáo trùng một đánh giá | Đã báo cáo trước đó | Gửi báo cáo lần nữa | Không tạo báo cáo trùng | Chưa ghi nhận | Not Run | |
| REV10 | Admin duyệt hoặc từ chối đánh giá | Có Review Pending | Thực hiện Approve hoặc Reject | Cập nhật đúng trạng thái | Chưa ghi nhận trong chu kỳ này | Not Run | |
| REV11 | Admin xem Review Analytics | Có dữ liệu đánh giá | Mở Dashboard | Hiển thị dữ liệu từ SQLite | Đã kiểm tra dashboard dữ liệu thực | Passed | YT10_BUG07_AnalyticsRetest.png |
| REV12 | Lọc Review Analytics theo ngày | Có dữ liệu ngày 25/11 và 26/11/2026 | Chọn khoảng 25/11–26/11/2026 | Hiển thị 2 đánh giá, đều Approved, trung bình 4,50/5 | Kết quả thực tế khớp | Passed | YT03_ReviewAnalytics_DateFilter.png |

## 13. Tổng hợp kết quả hiện có

Các trạng thái dưới đây chỉ phản ánh những test case đã có bằng chứng trong chu kỳ kiểm thử được ghi nhận, không phải toàn bộ hệ thống đã được kiểm thử đầy đủ.

| Nhóm | Phạm vi đã có bằng chứng |
|---|---|
| Authentication | Chưa có kết quả thực nghiệm được ghi nhận trong ma trận này |
| Catalog and Search | Chưa có kết quả thực nghiệm được ghi nhận trong ma trận này |
| Cart | Chưa có kết quả thực nghiệm được ghi nhận trong ma trận này |
| Checkout and Order | Automated test cho multi-shop quote; chưa xác nhận toàn bộ luồng E2E |
| Voucher | Automated tests trong VoucherTests.cs |
| Shipping | Automated tests trong ShippingServiceTests.cs |
| Payment | Automated tests trong VnPayTests.cs; chưa xác nhận Sandbox đang bật trên môi trường chạy |
| Admin and Seller | Automated tests về Seller IDOR, chuyển trạng thái đơn và tài khoản Admin |
| Review | Có kết quả kiểm thử gửi đánh giá, phản hồi Admin, Analytics và lọc ngày |

## 14. Giới hạn kiểm thử

1. Không đánh đồng việc đọc mã nguồn với kiểm thử thực tế.
2. Không đánh dấu Passed nếu chưa có kết quả chạy hoặc minh chứng.
3. Automated tests tập trung vào logic nghiệp vụ, không thay thế toàn bộ kiểm thử giao diện và E2E.
4. Các kiểm thử XSS, SQL Injection, CSRF, IDOR và tampering cần được ghi nhận riêng trong YT04–YT07 khi thực hiện.
5. Cấu hình VNPay trên môi trường thực tế cần được kiểm tra riêng.
6. Ma trận Review chuyên biệt hiện có tại `docs/hethongdanhgia/test-matrix.md` được giữ nguyên và sử dụng bổ sung cho tài liệu này.

## 15. Evidence directory

Các ảnh minh chứng được lưu trong `docs/YT-MinhChung/`.

Một số minh chứng đã được ghi nhận:
- `YT03_ReviewAnalytics_DateFilter.png`
- `YT08_AutomatedTests_45Passed.png`
- `YT08_Customer_Voucher_FREESHIP_Success.png`
- `YT08_Customer_Voucher_GIAM10_Success.png`
- `YT08_Customer_Voucher_GIAM20K_Success.png`
- `YT09_GitHub_Issues.png`
- `YT10_BUG01_RazorMergeRetest.png`
- `YT10_BUG02_RZ2005Retest.png`
- `YT10_BUG03_CustomerReviewRetest.png`
- `YT10_BUG04_ReadAtLeastRetest.png`
- `YT10_BUG05_ReviewSeedRetest.png`
- `YT10_BUG06_AdminReplyRetest.png`
- `YT10_BUG07_AnalyticsRetest.png`
