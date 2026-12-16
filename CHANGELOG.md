# CHANGE LOG – WASHUP

**Phụ lục J – Nhật ký thay đổi phạm vi dự án**

Tài liệu tổng hợp những thay đổi trong quá trình phát triển WASHUP, bao gồm nguyên nhân điều chỉnh và tác động đến hệ thống.

Các thay đổi được tổng hợp theo giai đoạn phát triển. Thời điểm và người thực hiện có thể đối chiếu với lịch sử GitHub.

---

## 1. Thay đổi công nghệ và kiến trúc

| Mã | Phạm vi ban đầu | Nội dung điều chỉnh | Lý do | Tác động |
|---|---|---|---|---|
| CR01 | Dự kiến sử dụng PHP | Chuyển sang ASP.NET Core MVC | Thống nhất nền tảng phát triển Backend | Điều chỉnh kiến trúc và cách tổ chức mã nguồn |
| CR02 | Dự kiến sử dụng MySQL | Chuyển sang SQLite và EF Core | Đơn giản hóa cấu hình và triển khai | Bổ sung DbContext, Migration và Seed Data |
| CR03 | Website HTML, CSS, JavaScript | Tích hợp Backend và Razor MVC | Hỗ trợ xử lý nghiệp vụ thực tế | Kết nối giao diện với cơ sở dữ liệu |
| CR04 | GitHub Pages | Triển khai Docker và Railway | Đáp ứng yêu cầu vận hành Backend | Bổ sung Dockerfile và cấu hình môi trường |

## 2. Thay đổi nghiệp vụ thương mại điện tử

| Mã | Phạm vi ban đầu | Nội dung điều chỉnh | Lý do | Tác động |
|---|---|---|---|---|
| CR05 | Giỏ hàng Front-end bằng localStorage | Quản lý giỏ hàng bằng Session | Tăng khả năng kiểm soát dữ liệu phía máy chủ | Điều chỉnh luồng thêm, sửa, xóa và tính tiền |
| CR06 | Quy trình đặt dịch vụ cơ bản | Phân tách đơn hàng theo ShopId | Phù hợp mô hình đa gian hàng | Tạo đơn riêng cho từng tiệm giặt |
| CR07 | Thanh toán mô phỏng, dự kiến payOS | Tích hợp COD và VNPay Sandbox | Thực hành quy trình thanh toán trực tuyến | Bổ sung xử lý kết quả giao dịch |
| CR08 | Quy trình xác nhận đơn thông thường | Bổ sung CheckoutToken và Idempotency | Hạn chế tạo đơn trùng | Tăng tính nhất quán khi gửi lại yêu cầu |
| CR09 | Quản lý giao nhận cơ bản | Bổ sung thông tin giao nhận và địa chỉ mặc định | Giảm thao tác nhập liệu | Điều chỉnh dữ liệu khách hàng và Checkout |
| CR10 | Ưu đãi cơ bản | Hoàn thiện giảm phần trăm, giảm cố định và miễn phí giao nhận | Đa dạng hóa chính sách ưu đãi | Bổ sung quy tắc tính toán và kiểm tra voucher |

## 3. Mở rộng chức năng

| Mã | Nội dung điều chỉnh | Mục đích | Tác động |
|---|---|---|---|
| CR11 | Tích hợp Leaflet và OpenStreetMap | Tìm kiếm tiệm giặt theo vị trí | Bổ sung tọa độ và bộ lọc bán kính |
| CR12 | Mở rộng hệ thống đánh giá | Hỗ trợ kiểm duyệt và quản lý chất lượng | Bổ sung trạng thái đánh giá và nghiệp vụ kiểm duyệt |
| CR13 | Dashboard thống kê đánh giá | Trực quan hóa dữ liệu | Bổ sung KPI, biểu đồ cột và biểu đồ vòng |
| CR14 | Chat giữa Customer và Seller | Hỗ trợ tư vấn trực tiếp | Bổ sung lưu trữ và truy xuất hội thoại |
| CR15 | Membership | Hỗ trợ đăng ký gói thành viên | Bổ sung dữ liệu MembershipSubscription |
| CR16 | Hình ảnh tình trạng đồ giặt | Hỗ trợ đối chiếu quá trình tiếp nhận và xử lý | Bổ sung nghiệp vụ lưu trữ hình ảnh |
| CR17 | Thiết kế lại banner trang chủ | Nâng cao nhận diện thương hiệu | Bổ sung tài nguyên nhiều lớp và hiệu ứng chuyển động |

## 4. Hoàn thiện và kiểm thử

| Mã | Nội dung | Tác động |
|---|---|---|
| CR18 | Bổ sung kiểm thử tự động | Kiểm tra các nghiệp vụ quan trọng |
| CR19 | Kiểm thử quyền truy cập dữ liệu | Rà soát quyền sở hữu đơn hàng và phân quyền |
| CR20 | Bổ sung cấu hình lưu trữ trên Railway | Hỗ trợ duy trì dữ liệu giữa các lần triển khai khi ổ lưu trữ được cấu hình |
| CR21 | Chuẩn hóa tài liệu GitHub | Cải thiện khả năng tra cứu, kiểm tra và bàn giao |

## 5. Các chức năng đề xuất phát triển tiếp theo

Những nội dung sau thuộc hướng phát triển tiếp theo và chưa được ghi nhận là chức năng đã hoàn thiện.

- Đối soát giao dịch VNPay bằng QueryDR.
- Hoàn tiền tự động.
- Thanh toán trực tuyến trên môi trường thực tế.
- Tự động gia hạn Membership.
- Nâng cấp tin nhắn bằng SignalR.
- Tích hợp đơn vị vận chuyển bên thứ ba.

## 6. Minh chứng và lịch sử phát triển

| Nội dung | Đường dẫn |
|---|---|
| Lịch sử Commit | [Commits](https://github.com/nganhue2602/ecommerce-cosmetics-project/commits/main/) |
| Pull Requests | [Pull Requests](https://github.com/nganhue2602/ecommerce-cosmetics-project/pulls?q=is%3Apr+is%3Aclosed) |
| Đóng góp thành viên | [Contributors](https://github.com/nganhue2602/ecommerce-cosmetics-project/graphs/contributors) |
| Quản lý công việc | [Issues](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues) |
| Yêu cầu dự án | [Requirements](REQUIREMENTS.md) |
| Kế hoạch dự án | [Project Plan](PROJECT_PLAN.md) |
| Tài liệu kiểm thử | [QA](docs/qa/) |
| Website triển khai | [Railway](https://ecommerce-cosmetics-project-production.up.railway.app/) |

---

Các mã CR được sử dụng để phân loại nội dung thay đổi trong tài liệu tổng hợp, không thay thế mã Issue hoặc Pull Request trên GitHub.

## 7. Minh chứng thay đổi theo Commit

Bảng dưới đây tổng hợp các commit tiêu biểu trong quá trình phát triển WASHUP. Ngày thực hiện được truy xuất từ lịch sử Git theo ngày tác giả ghi nhận commit.

| STT | Ngày | Nội dung thực hiện | Commit |
|---|---|---|---|
| 1 | 2026-12-12 | Hạn chế tạo đơn hàng trùng lặp | [275cc85](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/275cc85930a41fab1d12c2a7a7ea87c89473d7e6) |
| 2 | 2026-12-14 | Tích hợp VNPay và cấu hình triển khai | [36e2a30](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/36e2a309cc69c871399c0eb0049d0b1d65a5f60d) |
| 3 | 2026-12-14 | Xử lý VNPay IPN và kiểm thử thanh toán | [71bd3d0](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/71bd3d058c1dc9d03d7aed54dd69cd23ec82dfc1) |
| 4 | 2026-12-14 | Bản đồ và tìm kiếm tiệm gần nhất | [3766b88](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/3766b8896a30e9f6a627974cd7e03246418d102e) |
| 5 | 2026-12-15 | Lựa chọn dịch vụ khi Checkout | [ead3a35](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/ead3a352a2f68504c934036d4071e7c3b40026ff) |
| 6 | 2026-12-15 | Hồ sơ khách hàng, COD và hủy đơn | [26bf6fd](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/26bf6fdce59af8881dca75a0de35bf97bdc857b5) |
| 7 | 2026-12-15 | Quản lý địa chỉ và gian hàng Seller | [2328275](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/2328275e44a70347526079b06276e08f34526b3b) |
| 8 | 2026-12-15 | Đăng ký Seller và xét duyệt tiệm | [c50446f](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/c50446f099a55ef7077d215c5465868211224ca6) |
| 9 | 2026-12-15 | Hình ảnh tình trạng đồ giặt | [67eb964](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/67eb964cc41b2556f8224fd606b35d66cec51ad4) |
| 10 | 2026-12-15 | Nhắn tin giữa khách hàng và chủ tiệm | [81a072d](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/81a072d62369053978b3b0bc82c8bdda050a57ac) |
| 11 | 2026-12-15 | Membership và lưu voucher | [68d1bd8](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/68d1bd821e4bb75c314ebf1739d4a95cb86c2c97) |
| 12 | 2026-12-15 | Banner chuyển động trang chủ | [88347fd](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/88347fd663d26395381da32263cfd3e8f6d772b0) |
| 13 | 2026-12-15 | Kiểm thử Checkout đa tiệm và giao nhận | [48b6252](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/48b625298ceaf3ca49461a3eee0c0e8813e86473) |
| 14 | 2026-12-15 | Minh chứng kiểm thử tự động | [b633b57](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/b633b57ed2703f48db26a8661c130773dddcdfc2) |
| 15 | 2026-12-16 | Kiểm thử bảo mật | [b012c65](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/b012c65ae0c492818e30f4309311633aa4ee8588) |
| 16 | 2026-12-16 | Kiểm thử quyền sở hữu đơn hàng | [d3eb5d6](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/d3eb5d6009c6dbdfcf9ff5af523ab3075ae64410) |
| 17 | 2026-12-17 | Chuẩn hóa repository cuối kỳ | [392aea2](https://github.com/nganhue2602/ecommerce-cosmetics-project/commit/392aea24296b34d75204c3c5b37e30ec8a755f1b) |

## 8. Đối chiếu lịch sử phát triển

- [Toàn bộ lịch sử Commit](https://github.com/nganhue2602/ecommerce-cosmetics-project/commits/main/)
- [Danh sách Pull Request đã merge](https://github.com/nganhue2602/ecommerce-cosmetics-project/pulls?q=is%3Apr+is%3Amerged)
- [Thống kê đóng góp thành viên](https://github.com/nganhue2602/ecommerce-cosmetics-project/graphs/contributors)
- [Danh sách GitHub Issues](https://github.com/nganhue2602/ecommerce-cosmetics-project/issues)
- [Pull Request chuẩn hóa repository](https://github.com/nganhue2602/ecommerce-cosmetics-project/pull/128)

Các commit trên là minh chứng tiêu biểu. Lịch sử phát triển đầy đủ được lưu trữ tại repository GitHub của nhóm.