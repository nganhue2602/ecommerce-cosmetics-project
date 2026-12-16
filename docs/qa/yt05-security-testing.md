# 2.8. Kiểm thử bảo mật hệ thống



## Công nghệ và phương pháp kiểm tra



- ASP.NET Core MVC (.NET 10).

- Cookie Authentication và phân quyền theo vai trò.

- Entity Framework Core và SQLite.

- Kiểm tra mã nguồn kết hợp kiểm thử thủ công trên giao diện.

- Sử dụng dữ liệu trên môi trường kiểm thử cục bộ.



## Các nội dung bảo mật được kiểm tra



- **Cross-Site Scripting (XSS):** Kiểm tra cách hiển thị dữ liệu người dùng trên trang Profile. Mã nguồn sử dụng cơ chế mã hóa đầu ra mặc định của Razor, không sử dụng `Html.Raw` tại các vị trí hiển thị đã kiểm tra.

- **SQL Injection:** Kiểm tra chức năng tìm kiếm tài khoản tại trang AdminUsers bằng chuỗi có ký tự nháy đơn `test'`. Chức năng sử dụng truy vấn LINQ của Entity Framework Core, không phát hiện lỗi SQL trên giao diện trong lần kiểm tra này.

- **Cross-Site Request Forgery (CSRF):** Kiểm tra cơ chế Anti-Forgery Token trên các biểu mẫu và thuộc tính `[ValidateAntiForgeryToken]` tại các phương thức POST đã kiểm tra.

- **Insecure Direct Object Reference (IDOR):** Kiểm tra việc giới hạn quyền truy cập dữ liệu theo người dùng và chủ sở hữu đơn hàng. Mã nguồn có điều kiện đối chiếu UserId hoặc OwnerId trước khi trả về dữ liệu và thực hiện thao tác.



## Kết quả kiểm thử



| Mã | Nội dung kiểm thử | Kết quả |

|---|---|---|

| SEC01 | Kiểm tra hiển thị dữ liệu hồ sơ và cơ chế mã hóa đầu ra Razor | Pass |

| SEC02 | Nhập ký tự nháy đơn `test'` vào chức năng tìm kiếm tài khoản AdminUsers | Pass |

| SEC03 | Kiểm tra sự hiện diện của Anti-Forgery Token và cơ chế xác thực CSRF phía máy chủ | Pass |

| SEC04 | Kiểm tra Customer truy cập đơn hàng của người dùng khác | Pass |

| SEC05 | Kiểm tra truy cập OrderItem không hợp lệ hoặc không thuộc quyền sở hữu | Pass |



**Tổng kết kiểm thử:**



- Số trường hợp được ghi nhận: 5.

- Đạt theo phạm vi kiểm tra: 5.

- Không đạt: 0.



## Phạm vi và giới hạn kiểm thử



Các kết quả trên được ghi nhận từ kiểm thử thủ công kết hợp kiểm tra mã nguồn trong phạm vi chức năng đã nêu. Kết quả không đồng nghĩa với việc toàn bộ hệ thống đã được kiểm thử xâm nhập chuyên sâu.



Đối với SQL Injection, trường hợp kiểm tra ký tự nháy đơn chỉ phản ánh kết quả của một đầu vào cụ thể, không thay thế cho kiểm thử toàn diện tất cả truy vấn và tham số của hệ thống.



Đối với CSRF, việc kiểm tra tập trung vào sự hiện diện của token và cơ chế xác thực phía máy chủ; chưa thực hiện đầy đủ các kịch bản giả mạo hoặc loại bỏ token.



## Minh chứng kiểm thử



Các ảnh minh chứng được lưu tại thư mục `docs/YT-MinhChung/`:



- `YT05_XSS_Profile_Output_Encoded.png`

- `YT05_SQLInjection_Search_QuoteInput.png`

- `YT05_CSRF_AntiForgeryToken.png`

- `YT05_IDOR_CrossUser_Order_Blocked.png`

- `YT05_IDOR_Invalid_OrderItem_Blocked.png`



## Phân công



- Phụ trách theo kế hoạch: Yến Trân.

- Nội dung thực hiện: Kiểm tra bảo mật, ghi nhận kết quả và tổng hợp minh chứng.
