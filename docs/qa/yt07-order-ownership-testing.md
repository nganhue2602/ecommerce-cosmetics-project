

\# YT07 – Kiểm thử quyền sở hữu và truy cập đơn hàng



\## 1. Mục tiêu kiểm thử



Kiểm tra cơ chế phân quyền truy cập đơn hàng giữa các vai trò Customer, Seller và Admin trong hệ thống WASHUP.



Tập trung xác minh:

\- Customer chỉ được xem đơn hàng thuộc tài khoản của mình.

\- Seller chỉ được truy cập đơn hàng thuộc cửa hàng mình quản lý.

\- Customer không được xem thông tin đơn hàng của Customer khác.

\- Seller không được truy cập đơn hàng thuộc cửa hàng khác.

\- Admin có quyền xem danh sách và chi tiết đơn hàng theo chức năng quản trị.



\## 2. Phạm vi kiểm thử



| Mã | Vai trò | Tình huống kiểm thử | Minh chứng |

|---|---|---|---|

| YT07-01 | Customer | Xem danh sách đơn hàng của mình | YT07\_Customer\_MyOrders\_NewUI.png |

| YT07-02 | Customer | Xem chi tiết đơn hàng của mình | YT07\_Customer\_OrderDetails\_13\_NewUI.png |

| YT07-03 | Customer B | Truy cập đơn hàng của Customer khác | YT07\_CustomerB\_CrossCustomer\_Order13\_Blocked.png |

| YT07-04 | Customer B | Xem chi tiết đơn hàng thuộc tài khoản của mình | YT07\_CustomerB\_OwnOrder\_15\_NewUI.png |

| YT07-05 | Seller 1 | Xem danh sách đơn hàng thuộc cửa hàng | YT07\_Seller1\_OrderList\_NewUI.png |

| YT07-06 | Seller 1 | Xem chi tiết đơn hàng | YT07\_Seller1\_OrderDetails\_13\_NewUI.png |

| YT07-07 | Seller 2 | Truy cập đơn hàng thuộc shop khác | YT07\_Seller2\_CrossShop\_AccessDenied\_NewUI.png |

| YT07-08 | Seller 2 | Xem danh sách đơn hàng của cửa hàng | YT07\_Seller2\_OrderList\_NewUI.png |

| YT07-09 | Admin | Xem danh sách đơn hàng | YT07\_Admin\_OrderList\_NewUI.png |

| YT07-10 | Admin | Xem chi tiết đơn hàng | YT07\_Admin\_OrderDetails\_13\_NewUI.png |



\## 3. Kết quả kiểm thử



\### 3.1. Customer



Kiểm tra chức năng xem danh sách và chi tiết đơn hàng của Customer.



Kết quả được ghi nhận qua các ảnh minh chứng:

\- Customer xem danh sách đơn hàng của mình.

\- Customer xem chi tiết đơn hàng.

\- Customer B truy cập đơn hàng thuộc Customer khác và bị chặn.

\- Customer B xem được đơn hàng thuộc tài khoản của mình.



\*\*Đánh giá:\*\* Các minh chứng thể hiện cơ chế giới hạn truy cập đơn hàng theo tài khoản Customer.



\### 3.2. Seller



Kiểm tra quyền truy cập đơn hàng theo cửa hàng mà Seller quản lý.



Kết quả được ghi nhận qua các ảnh minh chứng:

\- Seller 1 xem danh sách và chi tiết đơn hàng.

\- Seller 2 xem danh sách đơn hàng thuộc cửa hàng.

\- Seller 2 truy cập đơn hàng thuộc cửa hàng khác và bị từ chối.



\*\*Đánh giá:\*\* Các minh chứng thể hiện cơ chế giới hạn quyền truy cập đơn hàng theo quyền sở hữu cửa hàng.



\### 3.3. Admin



Kiểm tra chức năng quản trị đơn hàng.



Kết quả được ghi nhận qua các ảnh minh chứng:

\- Admin xem danh sách đơn hàng.

\- Admin xem chi tiết đơn hàng.



\*\*Đánh giá:\*\* Các minh chứng thể hiện quyền truy cập danh sách và chi tiết đơn hàng của vai trò Admin.



\## 4. Kiểm tra mã nguồn



Qua rà soát mã nguồn các controller liên quan:



\- `OrdersController`: yêu cầu vai trò Customer; truy vấn và kiểm tra đơn hàng theo ID tài khoản hiện tại.

\- `SellerOrdersController`: yêu cầu vai trò Seller; kiểm tra quyền sở hữu cửa hàng trước khi cho phép xem chi tiết hoặc cập nhật đơn hàng.

\- `AdminOrdersController`: yêu cầu vai trò Admin đối với các chức năng quản trị đơn hàng.



Các cơ chế phân quyền được triển khai ở phía server, không chỉ dựa vào việc ẩn hoặc hiện chức năng trên giao diện.



\## 5. Kết luận



Các minh chứng YT07 ghi nhận việc kiểm tra quyền truy cập đơn hàng theo vai trò và quyền sở hữu:



\- Customer chỉ truy cập đơn hàng thuộc tài khoản của mình.

\- Seller chỉ truy cập đơn hàng thuộc cửa hàng được quản lý.

\- Admin có quyền xem danh sách và chi tiết đơn hàng phục vụ quản trị.



Các trường hợp truy cập chéo giữa Customer và giữa các cửa hàng Seller đã có ảnh minh chứng ghi nhận kết quả bị chặn hoặc từ chối.



\## 6. Danh sách minh chứng



Thư mục lưu trữ: `docs/YT-MinhChung/`



1\. `YT07\_Admin\_OrderDetails\_13\_NewUI.png`

2\. `YT07\_Admin\_OrderList\_NewUI.png`

3\. `YT07\_CustomerB\_CrossCustomer\_Order13\_Blocked.png`

4\. `YT07\_CustomerB\_OwnOrder\_15\_NewUI.png`

5\. `YT07\_Customer\_MyOrders\_NewUI.png`

6\. `YT07\_Customer\_OrderDetails\_13\_NewUI.png`

7\. `YT07\_Seller1\_OrderDetails\_13\_NewUI.png`

8\. `YT07\_Seller1\_OrderList\_NewUI.png`

9\. `YT07\_Seller2\_CrossShop\_AccessDenied\_NewUI.png`

10\. `YT07\_Seller2\_OrderList\_NewUI.png`



\*\*Lưu ý:\*\* Báo cáo tổng hợp các minh chứng kiểm thử đã có trong dự án và kết quả rà soát mã nguồn; không đồng nghĩa với việc toàn bộ 10 trường hợp đã được chạy lại trong phiên kiểm thử hiện tại.



