## 1. Mục tiêu

Trong quá trình hoàn thiện dự án WASHUP, tôi phụ trách xây dựng chức năng giao nhận (Shipping), bao gồm thiết kế biểu mẫu nhập thông tin giao nhận, lựa chọn lịch nhận đồ, tính phí giao nhận tự động, lưu trữ thông tin vào cơ sở dữ liệu và hỗ trợ khách hàng theo dõi trạng thái đơn hàng.

Mục tiêu chính là hoàn thiện quy trình giao nhận cho nền tảng thương mại điện tử dịch vụ giặt ủi, giúp khách hàng chủ động lựa chọn thời gian nhận đồ, kiểm tra chi phí trước khi đặt hàng và theo dõi tiến độ thực hiện dịch vụ. Đồng thời, chức năng này hỗ trợ chủ tiệm quản lý lịch nhận đồ và cập nhật tình trạng giao nhận của từng đơn hàng.

Bên cạnh đó, chức năng Shipping được xây dựng để phối hợp với các phân hệ Checkout, Voucher và quản lý đơn hàng, đảm bảo chi phí giao nhận được tính toán thống nhất trong toàn bộ quy trình đặt dịch vụ.

## 2. Chức năng

### 2.1. Nhập thông tin giao nhận

Xây dựng biểu mẫu nhập thông tin giao nhận dành cho khách hàng, bao gồm:

- Họ và tên người nhận.
- Số điện thoại liên hệ.
- Địa chỉ giao nhận.
- Ngày nhận đồ.
- Khung giờ nhận đồ.
- Giá trị dịch vụ trong biểu mẫu kiểm thử độc lập.

Hệ thống tiếp nhận dữ liệu thông qua `ShippingViewModel` và thực hiện kiểm tra tính hợp lệ trước khi xử lý và lưu trữ thông tin.

### 2.2. Lựa chọn ngày và khung giờ nhận đồ

Khách hàng có thể chủ động lựa chọn ngày và khung giờ phù hợp để bàn giao đồ cho tiệm giặt.

Hệ thống cung cấp sáu khung giờ nhận đồ trong ngày:

| STT | Khung giờ | Thời gian |
|---|---|---|
| 1 | 08:00 - 10:00 | Buổi sáng |
| 2 | 10:00 - 12:00 | Buổi sáng |
| 3 | 13:00 - 15:00 | Buổi chiều |
| 4 | 15:00 - 17:00 | Buổi chiều |
| 5 | 17:00 - 19:00 | Chiều tối |
| 6 | 19:00 - 21:00 | Buổi tối |

Hệ thống kiểm tra ngày và khung giờ được lựa chọn, từ chối những ngày trong quá khứ hoặc những khung giờ đã bắt đầu trong ngày hiện tại.

Thông tin hợp lệ được lưu thông qua hai thuộc tính `PickupDate` và `PickupTimeSlot`.

### 2.3. Tính phí giao nhận tự động

Xây dựng lớp `ShippingService` để xử lý các quy tắc tính phí giao nhận dựa trên tổng giá trị dịch vụ của từng tiệm giặt.

Quy tắc tính phí được áp dụng như sau:

| STT | Giá trị dịch vụ | Phí giao nhận |
|---|---|---|
| 1 | Dưới 100.000 đồng | 30.000 đồng |
| 2 | Từ 100.000 đồng đến dưới 300.000 đồng | 20.000 đồng |
| 3 | Từ 300.000 đồng trở lên | Miễn phí |

Các phương thức chính trong `ShippingService` bao gồm:

- `CalculateShippingFee()`: Xác định phí giao nhận dựa trên giá trị dịch vụ.
- `CalculateTotalAmount()`: Tính tổng tiền dịch vụ và phí giao nhận.
- `IsFreeShipping()`: Kiểm tra điều kiện miễn phí giao nhận.

Khi chưa áp dụng voucher hoặc chương trình khuyến mãi, tổng số tiền thanh toán được xác định theo công thức:

**Tổng thanh toán = Tiền dịch vụ + Phí giao nhận**

Ví dụ:

- Giá trị dịch vụ 50.000 đồng, phí giao nhận 30.000 đồng, tổng thanh toán 80.000 đồng.
- Giá trị dịch vụ 150.000 đồng, phí giao nhận 20.000 đồng, tổng thanh toán 170.000 đồng.
- Giá trị dịch vụ 350.000 đồng, miễn phí giao nhận, tổng thanh toán 350.000 đồng.

### 2.4. Cập nhật chi phí giao nhận trên giao diện

Xây dựng chức năng cập nhật phí giao nhận tự động khi giá trị dịch vụ thay đổi thông qua JavaScript và API `CalculateFee()`.

Hệ thống trả về các thông tin dưới dạng JSON, bao gồm:

- Giá trị dịch vụ.
- Phí giao nhận.
- Tổng thanh toán dự kiến.
- Điều kiện miễn phí giao nhận.

Tệp `shipping.js` tiếp nhận kết quả và cập nhật trực tiếp lên giao diện mà không yêu cầu khách hàng tải lại toàn bộ trang.

### 2.5. Kiểm tra tính hợp lệ của dữ liệu

Sử dụng `ShippingViewModel` kết hợp với `ModelState` trong ASP.NET Core MVC để kiểm tra dữ liệu đầu vào trước khi lưu.

Các điều kiện kiểm tra bao gồm:

- Họ tên người nhận không được để trống.
- Số điện thoại phải hợp lệ.
- Địa chỉ giao nhận phải được cung cấp đầy đủ.
- Ngày nhận đồ không được thuộc quá khứ.
- Khung giờ nhận đồ phải hợp lệ và chưa bắt đầu.
- Giá trị dịch vụ gửi đến API tính phí phải lớn hơn 0 và không vượt quá 100.000.000 đồng.

Khi dữ liệu không hợp lệ, hệ thống hiển thị thông báo lỗi tương ứng để khách hàng điều chỉnh trước khi tiếp tục xác nhận.

### 2.6. Lưu trữ thông tin giao nhận vào cơ sở dữ liệu

Xây dựng thực thể `ShippingDetail` để quản lý thông tin giao nhận của khách hàng và liên kết với đơn hàng tương ứng thông qua `OrderId`.

Các thông tin chính được lưu trữ bao gồm:

- Thông tin người nhận.
- Số điện thoại.
- Địa chỉ giao nhận.
- Ngày nhận đồ.
- Khung giờ nhận đồ.
- Phí giao nhận.
- Mã đơn hàng liên kết.

Sau khi dữ liệu được kiểm tra hợp lệ, hệ thống tính toán lại chi phí tại máy chủ và lưu thông tin vào bảng `ShippingDetails` trong cơ sở dữ liệu SQLite thông qua Entity Framework Core.

### 2.7. Tích hợp Shipping với Checkout và Voucher

Phối hợp tích hợp chức năng tính phí giao nhận vào quy trình Checkout để xác định tổng số tiền khách hàng cần thanh toán.

Đối với giỏ hàng chứa dịch vụ từ nhiều tiệm giặt, hệ thống phân nhóm dịch vụ theo `ShopId` và tính phí giao nhận độc lập cho từng tiệm.

Khi khách hàng sử dụng voucher giảm trực tiếp vào giá trị dịch vụ, tổng thanh toán được xác định theo công thức:

**Tổng thanh toán = Tiền dịch vụ + Phí giao nhận - Tiền giảm giá**

Đối với voucher `FREESHIP`, hệ thống điều chỉnh phí giao nhận về 0 đồng khi đơn hàng đáp ứng điều kiện áp dụng. Khoản miễn phí giao nhận được xử lý riêng nhằm tránh khấu trừ ưu đãi hai lần.

### 2.8. Quản lý giao nhận dành cho Seller

Xây dựng giao diện quản lý giao nhận dành cho chủ tiệm giặt, hỗ trợ theo dõi và cập nhật tiến độ thực hiện đơn hàng.

Các chức năng chính bao gồm:

- Hiển thị danh sách đơn hàng thuộc cửa hàng.
- Xem thông tin khách hàng và địa chỉ giao nhận.
- Xem ngày và khung giờ nhận đồ.
- Theo dõi phí giao nhận.
- Tìm kiếm và lọc đơn hàng.
- Cập nhật trạng thái giao nhận.

Hệ thống kiểm tra quyền truy cập và quyền sở hữu cửa hàng trước khi thực hiện cập nhật, đảm bảo Seller chỉ thao tác trên các đơn hàng thuộc phạm vi quản lý của mình.

### 2.9. Theo dõi trạng thái đơn hàng dành cho Customer

Xây dựng giao diện theo dõi tiến độ đơn hàng tại trang `MyOrders`, giúp khách hàng kiểm tra thông tin đơn hàng sau khi đặt dịch vụ.

Khách hàng có thể theo dõi các thông tin sau:

- Mã đơn hàng.
- Tiệm giặt thực hiện dịch vụ.
- Thông tin giao nhận.
- Ngày và khung giờ nhận đồ.
- Chi phí giao nhận.
- Trạng thái xử lý hiện tại.
- Tiến trình thực hiện đơn hàng.

Giao diện hiển thị tiến trình đơn hàng theo từng giai đoạn, đồng bộ với trạng thái được cập nhật từ phía quản trị viên và chủ tiệm giặt.

## 3. File đã sửa

### 3.1. Nhóm Model và ViewModel

- `ShippingDetail.cs`
  - Xây dựng thực thể lưu trữ thông tin giao nhận.
  - Quản lý thông tin người nhận, địa chỉ, lịch nhận đồ và phí giao nhận.
  - Liên kết thông tin giao nhận với đơn hàng thông qua `OrderId`.

- `ShippingViewModel.cs`
  - Xây dựng cấu trúc dữ liệu biểu mẫu giao nhận.
  - Tiếp nhận dữ liệu từ giao diện.
  - Thiết lập các điều kiện kiểm tra dữ liệu đầu vào.

### 3.2. Nhóm Data và Service

- `ApplicationDbContext.cs`
  - Khai báo thực thể `ShippingDetail`.
  - Hỗ trợ truy vấn và lưu trữ thông tin giao nhận trong cơ sở dữ liệu.

- `ShippingService.cs`
  - Xây dựng phương thức `CalculateShippingFee()`.
  - Xây dựng phương thức `CalculateTotalAmount()`.
  - Xây dựng phương thức `IsFreeShipping()`.
  - Tập trung các quy tắc tính phí giao nhận để sử dụng thống nhất trong hệ thống.

Phối hợp cập nhật cấu trúc cơ sở dữ liệu thông qua Entity Framework Core Migration để tạo bảng `ShippingDetails` trong SQLite.

### 3.3. Nhóm Controller

- `ShippingController.cs`
  - Hiển thị biểu mẫu giao nhận.
  - Tiếp nhận và kiểm tra dữ liệu khách hàng cung cấp.
  - Xây dựng API `CalculateFee()` phục vụ tính phí giao nhận.
  - Gọi `ShippingService` để xử lý nghiệp vụ.
  - Lưu thông tin giao nhận vào cơ sở dữ liệu.
  - Trả về thông báo thành công hoặc thông báo lỗi.

- `SellerShippingController.cs`
  - Truy vấn danh sách đơn hàng thuộc cửa hàng.
  - Hỗ trợ tìm kiếm và lọc thông tin giao nhận.
  - Kiểm tra quyền truy cập của Seller.
  - Xử lý cập nhật trạng thái giao nhận.

### 3.4. Nhóm View và giao diện

- `Views/Shipping/Index.cshtml`
  - Xây dựng biểu mẫu nhập thông tin giao nhận.
  - Hiển thị lựa chọn ngày và khung giờ nhận đồ.
  - Hiển thị phí giao nhận và tổng thanh toán dự kiến.
  - Hiển thị thông báo lỗi và kết quả xác nhận.

- `Views/SellerShipping/Index.cshtml`
  - Xây dựng giao diện quản lý giao nhận dành cho Seller.
  - Hiển thị thông tin khách hàng, lịch nhận đồ và trạng thái đơn hàng.
  - Hỗ trợ tìm kiếm, lọc và cập nhật trạng thái giao nhận.

- `Views/Review/MyOrders.cshtml`
  - Bổ sung giao diện theo dõi tiến trình đơn hàng.
  - Hiển thị thông tin giao nhận và trạng thái xử lý dành cho Customer.

- `wwwroot/js/shipping.js`
  - Xử lý tương tác trên biểu mẫu giao nhận.
  - Gửi yêu cầu tính phí đến máy chủ.
  - Cập nhật phí giao nhận và tổng thanh toán tự động.
  - Hiển thị thông báo miễn phí giao nhận.

- `wwwroot/css/shipping.css`
  - Định dạng giao diện biểu mẫu giao nhận.

- `wwwroot/css/seller-shipping.css`
  - Định dạng giao diện quản lý giao nhận dành cho Seller.

- `wwwroot/css/order-tracking.css`
  - Định dạng giao diện theo dõi tiến trình đơn hàng dành cho Customer.

### 3.5. Nhóm chức năng phối hợp tích hợp

Các tệp liên quan trong quá trình phối hợp tích hợp với các thành viên khác của nhóm bao gồm:

- `CheckoutController.cs`: Xử lý thông tin đặt hàng và xác nhận đơn hàng.
- `MultiShopCheckoutService.cs`: Phân nhóm dịch vụ và tổng hợp chi phí theo từng tiệm giặt.
- `VoucherService.cs`: Kiểm tra điều kiện và xử lý ưu đãi giao nhận.
- `ShippingServiceTests.cs`: Kiểm thử tự động các quy tắc tính phí giao nhận.

## 4. Quy trình xử lý

### 4.1. Quy trình nhập và lưu thông tin giao nhận

1. Khách hàng truy cập biểu mẫu giao nhận.
2. Nhập họ tên, số điện thoại và địa chỉ giao nhận.
3. Lựa chọn ngày và khung giờ nhận đồ.
4. Hệ thống xác định giá trị dịch vụ và tính phí giao nhận.
5. Khách hàng kiểm tra thông tin và xác nhận.
6. `ShippingController` tiếp nhận dữ liệu thông qua `ShippingViewModel`.
7. Hệ thống kiểm tra tính hợp lệ của dữ liệu bằng `ModelState`.
8. Nếu dữ liệu không hợp lệ, hệ thống trả lại biểu mẫu kèm thông báo lỗi.
9. Nếu dữ liệu hợp lệ, hệ thống tính toán lại chi phí tại máy chủ.
10. Thông tin giao nhận được chuyển sang thực thể `ShippingDetail` và lưu vào SQLite.
11. Hệ thống hiển thị thông báo xác nhận và mã giao nhận.

### 4.2. Quy trình tính phí giao nhận tự động

1. Khách hàng thay đổi giá trị dịch vụ trên biểu mẫu giao nhận.
2. Tệp `shipping.js` gửi yêu cầu đến phương thức `CalculateFee()` trong `ShippingController`.
3. Controller kiểm tra giá trị dịch vụ được gửi lên.
4. Controller gọi `ShippingService` để xử lý nghiệp vụ tính phí.
5. Phương thức `CalculateShippingFee()` đối chiếu giá trị dịch vụ với các ngưỡng quy định.
6. Hệ thống tính tổng thanh toán và kiểm tra điều kiện miễn phí giao nhận.
7. Controller trả kết quả về dưới dạng JSON.
8. JavaScript cập nhật phí giao nhận và tổng thanh toán trên giao diện.

### 4.3. Quy trình tích hợp Shipping với Checkout và Voucher

1. Khách hàng lựa chọn dịch vụ trong giỏ hàng và chuyển đến Checkout.
2. Hệ thống phân nhóm các dịch vụ theo từng tiệm giặt thông qua `ShopId`.
3. Tính tổng giá trị dịch vụ của từng nhóm.
4. Gọi `ShippingService` để xác định phí giao nhận tương ứng.
5. Kiểm tra điều kiện áp dụng voucher thông qua `VoucherService`.
6. Điều chỉnh khoản giảm giá hoặc phí giao nhận nếu voucher hợp lệ.
7. Tổng hợp chi phí thanh toán của từng tiệm giặt.
8. Hiển thị tổng số tiền khách hàng cần thanh toán.
9. Khi khách hàng xác nhận đặt hàng, hệ thống lưu thông tin giao nhận gắn với đơn hàng tương ứng.

### 4.4. Quy trình quản lý giao nhận dành cho Seller

1. Seller đăng nhập vào hệ thống.
2. Truy cập khu vực quản lý giao nhận.
3. Hệ thống kiểm tra quyền truy cập và xác định cửa hàng thuộc quyền quản lý.
4. Hệ thống truy vấn danh sách đơn hàng của cửa hàng.
5. Seller tra cứu thông tin khách hàng và lịch nhận đồ.
6. Seller thực hiện cập nhật trạng thái giao nhận.
7. Hệ thống kiểm tra quyền thao tác đối với đơn hàng.
8. Hệ thống lưu trạng thái mới vào cơ sở dữ liệu.
9. Giao diện hiển thị kết quả cập nhật.

### 4.5. Quy trình theo dõi trạng thái đơn hàng dành cho Customer

1. Customer đăng nhập vào hệ thống.
2. Truy cập trang `MyOrders`.
3. Hệ thống truy vấn danh sách đơn hàng thuộc tài khoản hiện tại.
4. Khách hàng lựa chọn đơn hàng cần theo dõi.
5. Hệ thống hiển thị thông tin giao nhận và trạng thái xử lý.
6. Khi Admin hoặc Seller cập nhật trạng thái, khách hàng có thể kiểm tra tiến trình mới nhất của đơn hàng khi tải lại trang.

## 5. Hướng dẫn kiểm thử

### 5.1. Chuẩn bị môi trường

Mở Terminal tại thư mục gốc của dự án và thực hiện lần lượt các lệnh sau.

Khôi phục các thư viện cần thiết:

```bash
dotnet restore src/Washup.Web/Washup.Web.csproj
```

Kiểm tra quá trình biên dịch:

```bash
dotnet build src/Washup.Web/Washup.Web.csproj
```

Khởi chạy ứng dụng:

```bash
dotnet run --project src/Washup.Web --urls http://localhost:5050
```

Truy cập website tại:

```text
http://localhost:5050
```

Chuẩn bị tài khoản Customer, Seller và dữ liệu dịch vụ để thực hiện kiểm thử.

### 5.2. Kiểm thử nhập thông tin giao nhận

1. Truy cập trang `/Shipping`.
2. Nhập đầy đủ họ tên, số điện thoại và địa chỉ giao nhận.
3. Lựa chọn ngày nhận đồ trong tương lai.
4. Lựa chọn một khung giờ hợp lệ.
5. Nhập giá trị dịch vụ hợp lệ trên biểu mẫu kiểm thử.
6. Nhấn xác nhận thông tin giao nhận.
7. Kiểm tra thông báo và dữ liệu được lưu trong cơ sở dữ liệu.

**Kết quả mong đợi:**

- Hệ thống tiếp nhận đầy đủ thông tin.
- Phí giao nhận được tính chính xác.
- Dữ liệu được lưu thành công.
- Hệ thống hiển thị thông báo xác nhận.

### 5.3. Kiểm thử quy tắc tính phí giao nhận

Thực hiện nhập lần lượt các giá trị dịch vụ và đối chiếu kết quả hiển thị với bảng dưới đây.

| Mã kiểm thử | Giá trị dịch vụ | Phí giao nhận mong đợi | Tổng thanh toán mong đợi |
|---|---:|---:|---:|
| SHIP01 | 50.000 | 30.000 | 80.000 |
| SHIP02 | 99.999 | 30.000 | 129.999 |
| SHIP03 | 100.000 | 20.000 | 120.000 |
| SHIP04 | 150.000 | 20.000 | 170.000 |
| SHIP05 | 299.999 | 20.000 | 319.999 |
| SHIP06 | 300.000 | 0 | 300.000 |
| SHIP07 | 350.000 | 0 | 350.000 |

*Đơn vị tính: đồng.*

**Kết quả mong đợi:**

- Hệ thống xác định chính xác mức phí tại từng ngưỡng giá trị dịch vụ.
- Tổng thanh toán được cập nhật chính xác.
- Hiển thị thông báo miễn phí giao nhận khi đủ điều kiện.
- Giao diện cập nhật kết quả mà không cần tải lại toàn bộ trang.

### 5.4. Kiểm thử dữ liệu không hợp lệ

Thực hiện nhập các trường hợp dữ liệu không hợp lệ để kiểm tra khả năng xử lý của hệ thống.

| Mã kiểm thử | Trường hợp kiểm thử | Kết quả mong đợi |
|---|---|---|
| SHIP08 | Bỏ trống họ tên | Hiển thị thông báo yêu cầu nhập họ tên. |
| SHIP09 | Nhập số điện thoại sai định dạng | Hiển thị thông báo số điện thoại không hợp lệ. |
| SHIP10 | Bỏ trống địa chỉ | Yêu cầu nhập địa chỉ giao nhận. |
| SHIP11 | Chọn ngày trong quá khứ | Từ chối ngày nhận đồ. |
| SHIP12 | Chọn khung giờ đã bắt đầu trong ngày | Yêu cầu lựa chọn khung giờ khác. |
| SHIP13 | Nhập giá trị dịch vụ bằng 0 hoặc số âm | Từ chối yêu cầu tính phí. |
| SHIP14 | Nhập giá trị dịch vụ vượt quá 100.000.000 đồng | Từ chối yêu cầu tính phí. |

**Kết quả mong đợi:**

Hệ thống phát hiện dữ liệu không hợp lệ, hiển thị thông báo tương ứng và không lưu thông tin sai vào cơ sở dữ liệu.

### 5.5. Kiểm thử tích hợp Checkout và Voucher

#### 5.5.1. Đơn hàng sử dụng voucher giảm giá trực tiếp

- Giá trị dịch vụ: 200.000 đồng.
- Phí giao nhận: 20.000 đồng.
- Mã ưu đãi: `GIAM20K`.
- Số tiền giảm: 20.000 đồng.

**Kết quả mong đợi:**

```text
Tổng thanh toán = 200.000 + 20.000 - 20.000
                = 200.000 đồng
```

#### 5.5.2. Đơn hàng sử dụng voucher miễn phí giao nhận

- Giá trị dịch vụ: 200.000 đồng.
- Phí giao nhận ban đầu: 20.000 đồng.
- Mã ưu đãi: `FREESHIP`.
- Phí giao nhận sau khi áp dụng: 0 đồng.

**Kết quả mong đợi:**

```text
Tổng thanh toán = 200.000 + 0
                = 200.000 đồng
```

#### 5.5.3. Đơn hàng có dịch vụ từ nhiều tiệm giặt

| Tiệm giặt | Giá trị dịch vụ | Phí giao nhận | Tổng thanh toán |
|---|---:|---:|---:|
| Tiệm A | 150.000 | 20.000 | 170.000 |
| Tiệm B | 350.000 | 0 | 350.000 |
| **Tổng cộng** | **500.000** | **20.000** | **520.000** |

*Đơn vị tính: đồng.*

**Kết quả mong đợi:**

Hệ thống tính phí giao nhận độc lập theo từng tiệm giặt và tổng hợp chính xác số tiền khách hàng cần thanh toán.

### 5.6. Kiểm thử quản lý giao nhận dành cho Seller

1. Đăng nhập bằng tài khoản Seller.
2. Truy cập khu vực quản lý giao nhận.
3. Kiểm tra danh sách đơn hàng thuộc cửa hàng.
4. Thực hiện tìm kiếm và lọc đơn hàng.
5. Lựa chọn đơn hàng cần cập nhật.
6. Kiểm tra thông tin khách hàng và lịch nhận đồ.
7. Cập nhật trạng thái giao nhận.
8. Tải lại trang và kiểm tra kết quả.

**Kết quả mong đợi:**

- Seller xem được danh sách đơn hàng thuộc cửa hàng của mình.
- Thông tin giao nhận được hiển thị đầy đủ.
- Chức năng tìm kiếm và lọc hoạt động chính xác.
- Trạng thái giao nhận được cập nhật và lưu thành công.
- Seller không được phép chỉnh sửa đơn hàng thuộc cửa hàng khác.

### 5.7. Kiểm thử theo dõi trạng thái đơn hàng dành cho Customer

1. Đăng nhập bằng tài khoản Customer đã đặt đơn hàng.
2. Truy cập trang `MyOrders`.
3. Lựa chọn đơn hàng cần theo dõi.
4. Kiểm tra thông tin giao nhận.
5. Đối chiếu trạng thái hiện tại với trạng thái do Admin hoặc Seller cập nhật.
6. Tải lại trang và kiểm tra tiến trình đơn hàng.

**Kết quả mong đợi:**

- Customer xem được đơn hàng thuộc tài khoản của mình.
- Thông tin giao nhận được hiển thị chính xác.
- Tiến trình đơn hàng được hiển thị đúng với trạng thái hiện tại.
- Trạng thái được đồng bộ giữa giao diện Seller và Customer.

### 5.8. Kiểm tra cơ sở dữ liệu SQLite

Mở cơ sở dữ liệu SQLite của dự án bằng DB Browser for SQLite hoặc công cụ quản lý cơ sở dữ liệu tương ứng.

Thực hiện câu lệnh SQL sau để kiểm tra dữ liệu giao nhận:

```sql
SELECT *
FROM ShippingDetails;
```

Kiểm tra cấu trúc bảng:

```sql
PRAGMA table_info(ShippingDetails);
```

Kiểm tra liên kết với bảng đơn hàng:

```sql
PRAGMA foreign_key_list(ShippingDetails);
```

Các nội dung cần đối chiếu bao gồm:

- Thông tin người nhận và số điện thoại.
- Địa chỉ giao nhận.
- Ngày nhận đồ và khung giờ đã lựa chọn.
- Phí giao nhận được ghi nhận.
- Mối liên kết giữa thông tin giao nhận và đơn hàng thông qua `OrderId`.

**Kết quả mong đợi:**

Dữ liệu trong bảng `ShippingDetails` khớp với thông tin khách hàng đã xác nhận và chi phí được tính toán trên hệ thống.

### 5.9. Kiểm thử tự động Shipping Service

Sử dụng bộ kiểm thử xUnit với lớp `ShippingServiceTests` để kiểm tra các quy tắc tính phí giao nhận.

Thực hiện lệnh sau tại thư mục chứa Solution của dự án:

```bash
dotnet test --filter "FullyQualifiedName~ShippingServiceTests"
```

Các nội dung kiểm thử bao gồm:

- Tính phí đối với đơn hàng dưới 100.000 đồng.
- Tính phí đối với đơn hàng từ 100.000 đồng đến dưới 300.000 đồng.
- Kiểm tra miễn phí giao nhận từ 300.000 đồng trở lên.
- Kiểm tra giá trị tại các ngưỡng thay đổi mức phí.
- Kiểm tra kết quả tính tổng thanh toán.

**Kết quả mong đợi:**

Các trường hợp kiểm thử trả về kết quả phù hợp với quy tắc nghiệp vụ đã thiết lập trong `ShippingService`.

## 6. Kết quả và hạn chế

### 6.1. Kết quả đạt được

Trong quá trình phát triển chức năng Shipping và giao nhận, tôi đã thực hiện các nội dung sau:

- Xây dựng biểu mẫu nhập thông tin giao nhận dành cho khách hàng.
- Hoàn thiện chức năng lựa chọn ngày và sáu khung giờ nhận đồ.
- Xây dựng `ShippingService` để tính phí giao nhận tự động theo giá trị dịch vụ.
- Hỗ trợ cập nhật chi phí trực tiếp trên giao diện bằng JavaScript và API.
- Kiểm tra tính hợp lệ của dữ liệu tại máy chủ trước khi lưu.
- Xây dựng thực thể `ShippingDetail` và lưu trữ thông tin giao nhận trong SQLite.
- Phối hợp tích hợp phí giao nhận vào Checkout và xử lý voucher.
- Hỗ trợ tính phí giao nhận độc lập đối với đơn hàng từ nhiều tiệm giặt.
- Xây dựng giao diện quản lý giao nhận dành cho Seller.
- Hoàn thiện giao diện theo dõi tiến trình đơn hàng dành cho Customer.
- Phối hợp kiểm thử các quy tắc tính phí và điều kiện miễn phí giao nhận.

Chức năng Shipping góp phần hoàn thiện quy trình đặt dịch vụ giặt ủi trực tuyến trên WASHUP, giúp khách hàng chủ động sắp xếp lịch nhận đồ, kiểm soát chi phí và theo dõi tiến độ thực hiện đơn hàng.

### 6.2. Hạn chế và nội dung cần lưu ý

- Phí giao nhận hiện được xác định theo giá trị dịch vụ, chưa tính toán dựa trên khoảng cách địa lý thực tế.
- Chưa tích hợp API của đơn vị vận chuyển bên thứ ba.
- Các khung giờ nhận đồ được thiết lập cố định, chưa hỗ trợ giới hạn số lượng đơn hàng theo năng lực tiếp nhận của từng tiệm.
- Chức năng theo dõi đơn hàng hiện dựa trên trạng thái được cập nhật trong hệ thống, chưa hỗ trợ định vị nhân viên giao nhận theo thời gian thực.
- Cần tiếp tục kiểm thử sự đồng bộ dữ liệu giữa Shipping, Checkout, Voucher, Payment và quản lý đơn hàng khi các thành viên cập nhật mã nguồn.
- Cần kiểm tra lại cấu trúc bảng `ShippingDetails` và dữ liệu thực tế sau khi áp dụng Migration trên từng môi trường triển khai.

Trong tương lai, chức năng Shipping có thể được mở rộng bằng cách tích hợp bản đồ, tính phí theo khoảng cách, quản lý số lượng đơn theo từng khung giờ và hỗ trợ theo dõi vị trí giao nhận theo thời gian thực.

Tài liệu này ghi nhận phạm vi công việc Shipping và giao nhận đã thực hiện, làm cơ sở để các thành viên tiếp tục tích hợp, kiểm thử và bảo trì hệ thống WASHUP.
