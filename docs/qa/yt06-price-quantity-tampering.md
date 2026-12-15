

\# YT06 – Kiểm thử giả mạo giá, số lượng và tổng tiền



\## 1. Mục tiêu kiểm thử



Kiểm tra cơ chế xử lý dữ liệu giá dịch vụ, số lượng và tổng tiền trong giỏ hàng và quá trình thanh toán WASHUP. Tập trung xác định hệ thống có tính toán, đối chiếu báo giá ở phía server thay vì chỉ tin tưởng dữ liệu hiển thị từ trình duyệt hay không.



\## 2. Các trường hợp kiểm thử



| Mã | Nội dung | Minh chứng |

|---|---|---|

| YT06-01 | Kiểm thử giả mạo giá dịch vụ | YT06\_Price\_Tampering\_Blocked.png |

| YT06-02 | Kiểm thử giả mạo số lượng | YT06\_Quantity\_Tampering\_Blocked.png |

| YT06-03 | Kiểm tra cơ chế tính lại báo giá phía server | YT06\_Server\_Quote\_Recalculation.png |



\## 3. Kết quả kiểm tra trong phiên xác minh



\### 3.1. Kiểm tra dữ liệu Checkout



Quan sát biểu mẫu Checkout bằng Developer Tools:



\- Không tìm thấy trường input có tên `TotalAmount`.

\- Không tìm thấy trường input có tên `Quantity`.

\- Tìm thấy trường ẩn `CheckoutToken`, có giá trị GUID 32 ký tự và được kiểm tra theo biểu thức chính quy `^\[a-f0-9]{32}$`.



Kết quả cho thấy tổng tiền và số lượng không được truyền qua các input ẩn có tên tương ứng trong biểu mẫu Checkout.



\### 3.2. Kiểm tra Cart API



Quan sát Response của request `cart`, hệ thống trả về:



\- `itemCount`: 1.

\- `subtotal`: 60.000đ.

\- Sản phẩm có `quantity`: 1.

\- `unitPrice`: 60.000đ.

\- `totalPrice`: 60.000đ.



Đây là dữ liệu phản hồi từ server, thể hiện thông tin số lượng và giá trị sản phẩm trong giỏ hàng.



\### 3.3. Kiểm tra Quote API



Quan sát Response của request `quote?code=` với phương thức GET, hệ thống trả về:



| Thành phần | Giá trị |

|---|---:|

| Subtotal | 60.000đ |

| Shipping fee | 30.000đ |

| Discount | 0đ |

| Total amount | 90.000đ |



Thông tin sản phẩm trong báo giá:



\- Quantity: 1.

\- Unit price: 60.000đ.

\- Total price: 60.000đ.



API cũng trả về thông tin cửa hàng và báo giá tương ứng trong danh sách `shops`.



\### 3.4. Kiểm tra mã nguồn CheckoutController



Qua kiểm tra mã nguồn, ghi nhận:



\- Hệ thống gọi `\_multiShop.QuoteAsync()` để tính lại báo giá từ dữ liệu giỏ hàng.

\- Tổng tiền, phí vận chuyển và giảm giá được lấy từ kết quả báo giá phía server.

\- Trước khi lưu đơn hàng, hệ thống đối chiếu `TotalAmount`, `ShippingFee` và `Discount` với báo giá được tính lại.

\- Nếu phát hiện chi phí không khớp, hệ thống rollback transaction và trả về thông báo yêu cầu kiểm tra lại giỏ hàng.



\## 4. Kết luận



Qua kiểm tra giao diện, Cart API, Quote API và mã nguồn CheckoutController, ghi nhận WASHUP có cơ chế tính toán và đối chiếu báo giá ở phía server trước khi tạo đơn hàng.



Các ảnh kiểm thử giả mạo giá và số lượng đã được lưu từ lần kiểm tra trước. Trong phiên xác minh hiện tại, nhóm thực hiện kiểm tra bổ sung cơ chế trả về báo giá và tính lại chi phí ở phía server.



\*\*Giới hạn kiểm thử:\*\* Phiên xác minh hiện tại chưa thực hiện gửi lại request giả mạo giá, số lượng hoặc tổng tiền để xác nhận trực tiếp phản hồi chặn của server. Do đó, không xem các thao tác giả mạo này là đã được tái kiểm thử thành công trong phiên hiện tại.



\## 5. Minh chứng



Thư mục: `docs/YT-MinhChung/`



\- `YT06\_Price\_Tampering\_Blocked.png`

\- `YT06\_Quantity\_Tampering\_Blocked.png`

\- `YT06\_Server\_Quote\_Recalculation.png`



