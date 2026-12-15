## 1. Mục tiêu

Trong quá trình hoàn thiện dự án WASHUP, tôi phụ trách rà soát và cập nhật cơ sở dữ liệu, đồng thời triển khai các chức năng quản lý danh mục dịch vụ, dịch vụ và cửa hàng trong khu vực quản trị.

Mục tiêu chính là hoàn thiện cấu trúc dữ liệu để đáp ứng các nghiệp vụ của nền tảng thương mại điện tử dịch vụ giặt ủi; đảm bảo các bảng, thuộc tính và mối quan hệ được tổ chức phù hợp với hoạt động của hệ thống. Bên cạnh đó, các chức năng quản lý cần hỗ trợ quản trị viên theo dõi danh sách, thêm mới, chỉnh sửa và quản lý trạng thái dữ liệu.

Các công việc được thực hiện tập trung vào:

- Rà soát các Model, cấu trúc bảng và quan hệ giữa những đối tượng trong cơ sở dữ liệu.
- Cập nhật dữ liệu liên quan đến tài khoản, cửa hàng, đơn hàng, chi tiết đơn hàng và thông tin giao nhận.
- Bổ sung các thành phần dữ liệu phục vụ khuyến mãi, voucher và thanh toán theo phạm vi công việc được phân công.
- Bổ sung bảng `ServiceCategory`, thiết lập quan hệ giữa danh mục và dịch vụ.
- Bổ sung các trường dữ liệu phục vụ hiển thị dịch vụ như `ImageUrl`, `Unit` và `ProcessingTime`.
- Xây dựng giao diện và chức năng quản trị danh mục dịch vụ, dịch vụ và cửa hàng.
- Kiểm tra cấu trúc Database, Migration, khả năng build và kết quả kiểm thử của dự án.

## 2. Chức năng

### 2.1. Quản lý cơ sở dữ liệu

Cơ sở dữ liệu WASHUP sử dụng SQLite, được thao tác thông qua Entity Framework Core. Các Model được tổ chức tương ứng với những nhóm dữ liệu nghiệp vụ và được quản lý tập trung thông qua `ApplicationDbContext`.

Trong giai đoạn thực hiện, tôi đã rà soát và cập nhật các thành phần dữ liệu liên quan đến:

- **Tài khoản và cửa hàng:** rà soát, cập nhật các thuộc tính và quan hệ của `User`, `Shop`.
- **Đơn hàng:** cập nhật các trường dữ liệu và quan hệ trong `Order`, `OrderItem`.
- **Giao nhận:** bổ sung và điều chỉnh cấu trúc `ShippingDetail` để lưu thông tin người nhận, địa chỉ, lịch lấy hàng và trạng thái giao nhận.
- **Khuyến mãi và thanh toán:** bổ sung các Model `Promotion`, `Voucher`, `Payment` và cập nhật quan hệ dữ liệu tương ứng.
- **Danh mục dịch vụ:** bổ sung Model `ServiceCategory`, thiết lập quan hệ với `Service`.
- **Thông tin hiển thị dịch vụ:** bổ sung `ImageUrl`, `Unit`, `ProcessingTime` vào Model `Service`.

Các thay đổi cấu trúc được quản lý bằng Entity Framework Core Migration nhằm đồng bộ Model với cơ sở dữ liệu SQLite.

### 2.2. Quản lý danh mục dịch vụ

Chức năng quản lý danh mục dịch vụ được triển khai trong khu vực quản trị, hỗ trợ:

- Hiển thị danh sách danh mục dịch vụ.
- Thêm danh mục mới.
- Chỉnh sửa thông tin danh mục.
- Quản lý thông tin và trạng thái hoạt động của danh mục theo cấu trúc dữ liệu.
- Liên kết danh mục với các dịch vụ tương ứng.

Mỗi danh mục được định danh bằng `ServiceCategoryId`. Các thông tin chính gồm tên danh mục, mô tả, trạng thái hoạt động và thời gian tạo, cập nhật.

### 2.3. Quản lý dịch vụ

Chức năng quản lý dịch vụ hỗ trợ quản trị viên theo dõi và cập nhật thông tin dịch vụ trên hệ thống.

Các chức năng chính gồm:

- Hiển thị danh sách dịch vụ.
- Thêm dịch vụ mới.
- Chỉnh sửa thông tin dịch vụ.
- Quản lý trạng thái hoạt động thông qua chức năng bật/tắt trạng thái.
- Liên kết dịch vụ với cửa hàng cung cấp và danh mục tương ứng.
- Lưu các thông tin phục vụ hiển thị như hình ảnh, đơn vị tính và thời gian xử lý.
- Kiểm tra dữ liệu liên quan trước khi thực hiện thao tác xóa; tránh xóa dịch vụ đã được sử dụng trong đơn hàng.

Các thông tin quan trọng của một dịch vụ gồm tên dịch vụ, cửa hàng cung cấp, danh mục, giá, mô tả, hình ảnh, đơn vị tính, thời gian xử lý và trạng thái hoạt động.

### 2.4. Quản lý cửa hàng

Chức năng quản lý cửa hàng được tổ chức trong khu vực quản trị, hỗ trợ:

- Hiển thị danh sách cửa hàng.
- Thêm cửa hàng mới.
- Chỉnh sửa thông tin cửa hàng.
- Quản lý thông tin chủ sở hữu và dữ liệu liên hệ.
- Liên kết cửa hàng với các dịch vụ do cửa hàng cung cấp.

Thông tin cửa hàng được lưu trong Model `Shop`, bao gồm tên cửa hàng, chủ sở hữu, địa chỉ, số điện thoại, email, logo và thời gian hoạt động.

### 2.5. Cập nhật dữ liệu mẫu

Tệp `SeedData.cs` được rà soát và cập nhật để dữ liệu mẫu phù hợp với cấu trúc Database sau khi bổ sung danh mục và các trường thông tin dịch vụ.

Dữ liệu mẫu giúp các thành viên có thể kiểm tra danh sách dịch vụ, danh mục, cửa hàng và những chức năng liên quan trong quá trình phát triển.

## 3. File đã sửa

Các file được chỉnh sửa hoặc bổ sung trong phạm vi công việc gồm:

### 3.1. Nhóm Model

| File | Nội dung thực hiện |
|---|---|
| `User.cs` | Rà soát và cập nhật thông tin tài khoản người dùng. |
| `Shop.cs` | Cập nhật thông tin cửa hàng và quan hệ với tài khoản sở hữu. |
| `Order.cs` | Bổ sung, điều chỉnh các trường phục vụ nghiệp vụ đơn hàng. |
| `OrderItem.cs` | Cập nhật thông tin chi tiết đơn hàng và quan hệ với dịch vụ. |
| `ShippingDetail.cs` | Bổ sung, điều chỉnh thông tin giao nhận. |
| `Promotion.cs` | Bổ sung Model chương trình khuyến mãi. |
| `Voucher.cs` | Bổ sung Model mã giảm giá. |
| `Payment.cs` | Bổ sung Model thông tin thanh toán. |
| `Service.cs` | Bổ sung `ServiceCategoryId`, `IsActive`, `UpdatedAt`, `ImageUrl`, `Unit`, `ProcessingTime`. |
| `ServiceCategory.cs` | Xây dựng Model danh mục dịch vụ. |

### 3.2. Nhóm Data và Migration

| File | Nội dung thực hiện |
|---|---|
| `ApplicationDbContext.cs` | Khai báo DbSet, cấu hình tên bảng, khóa ngoại, quan hệ và các ràng buộc dữ liệu. |
| `SeedData.cs` | Cập nhật dữ liệu mẫu phù hợp với cấu trúc Database. |
| `20261209132723_CompleteCommerceSchema.cs` | Ghi nhận thay đổi cấu trúc phục vụ hoàn thiện nghiệp vụ thương mại. |
| `20261210062043_AddServiceCategoriesAndServiceStatus.cs` | Tạo bảng danh mục dịch vụ, bổ sung trạng thái và quan hệ cho dịch vụ. |
| `20261210160307_AddServiceDisplayFields.cs` | Bổ sung các trường hiển thị dịch vụ. |
| `ApplicationDbContextModelSnapshot.cs` | Đồng bộ mô hình dữ liệu hiện tại sau các thay đổi Migration. |

Ngoài ra, quá trình phát triển còn có các Migration liên quan đến khởi tạo cơ sở dữ liệu, thông tin giao nhận và điều chỉnh quan hệ giữa đơn hàng với thông tin giao nhận.

### 3.3. Nhóm Controller

| File | Nội dung thực hiện |
|---|---|
| `AdminServiceCategoriesController.cs` | Xử lý các thao tác quản lý danh mục dịch vụ. |
| `AdminServicesController.cs` | Xử lý các thao tác quản lý dịch vụ. |
| `AdminShopsController.cs` | Xử lý các thao tác quản lý cửa hàng. |

### 3.4. Nhóm View và giao diện

Các View quản trị được xây dựng theo từng nhóm chức năng, mỗi nhóm gồm các trang danh sách, thêm mới và chỉnh sửa:

| Nhóm chức năng | Các View |
|---|---|
| Danh mục dịch vụ | `Index.cshtml`, `Create.cshtml`, `Edit.cshtml` |
| Dịch vụ | `Index.cshtml`, `Create.cshtml`, `Edit.cshtml` |
| Cửa hàng | `Index.cshtml`, `Create.cshtml`, `Edit.cshtml` |

Ngoài ra, có cập nhật `Profile.cshtml` để bổ sung điều hướng đến các chức năng quản trị và điều chỉnh `style.css` để hỗ trợ giao diện.

## 4. Quy trình xử lý

### 4.1. Quy trình quản lý danh mục dịch vụ

1. Quản trị viên truy cập khu vực quản lý danh mục dịch vụ.
2. Hệ thống gọi `AdminServiceCategoriesController` để truy vấn dữ liệu từ `ServiceCategory`.
3. Danh sách danh mục được truyền đến View `Index.cshtml` để hiển thị.
4. Khi thêm mới hoặc chỉnh sửa, quản trị viên nhập thông tin trên biểu mẫu tương ứng.
5. Controller tiếp nhận dữ liệu, kiểm tra tính hợp lệ và thực hiện lưu thay đổi thông qua `ApplicationDbContext`.
6. Sau khi lưu thành công, hệ thống chuyển về trang danh sách để hiển thị dữ liệu đã cập nhật.

### 4.2. Quy trình quản lý dịch vụ

1. Quản trị viên truy cập trang quản lý dịch vụ.
2. `AdminServicesController` truy vấn danh sách dịch vụ và các dữ liệu liên quan như cửa hàng, danh mục.
3. Dữ liệu được hiển thị trên View `Index.cshtml`.
4. Khi thêm dịch vụ, quản trị viên nhập thông tin gồm tên, giá, mô tả, cửa hàng, danh mục, hình ảnh, đơn vị tính và thời gian xử lý.
5. Controller kiểm tra dữ liệu đầu vào và các thông tin liên kết cần thiết.
6. Nếu dữ liệu hợp lệ, hệ thống tạo hoặc cập nhật bản ghi `Service` thông qua `ApplicationDbContext`.
7. Khi thay đổi trạng thái, chức năng bật/tắt trạng thái cập nhật trường `IsActive`.
8. Khi thực hiện xóa, hệ thống kiểm tra quan hệ dữ liệu để tránh xóa dịch vụ đã được sử dụng trong đơn hàng.

### 4.3. Quy trình quản lý cửa hàng

1. Quản trị viên truy cập trang quản lý cửa hàng.
2. `AdminShopsController` lấy danh sách cửa hàng từ cơ sở dữ liệu.
3. Dữ liệu được hiển thị trên View `Index.cshtml`.
4. Quản trị viên có thể mở biểu mẫu thêm mới hoặc chỉnh sửa thông tin cửa hàng.
5. Controller tiếp nhận dữ liệu, kiểm tra các thông tin cần thiết và lưu thay đổi thông qua `ApplicationDbContext`.
6. Hệ thống trả kết quả về giao diện để quản trị viên kiểm tra thông tin sau khi cập nhật.

### 4.4. Quy trình cập nhật cơ sở dữ liệu

1. Rà soát các Model và xác định những trường dữ liệu, bảng hoặc quan hệ cần bổ sung.
2. Cập nhật Model tương ứng.
3. Điều chỉnh `ApplicationDbContext` để khai báo DbSet và cấu hình quan hệ, chỉ mục hoặc ràng buộc.
4. Tạo Migration bằng Entity Framework Core.
5. Kiểm tra Migration và Model Snapshot để đảm bảo cấu trúc được ghi nhận đúng.
6. Áp dụng Migration vào SQLite khi cần cập nhật cơ sở dữ liệu.
7. Kiểm tra lại cấu trúc bảng và dữ liệu sau khi cập nhật.

## 5. Hướng dẫn kiểm thử

### 5.1. Chuẩn bị môi trường

Yêu cầu môi trường:

- .NET SDK 10.
- Visual Studio Code hoặc môi trường phát triển tương đương.
- SQLite.
- Entity Framework Core Tools.
- Mã nguồn dự án WASHUP đã được tải về.

Mở PowerShell tại thư mục gốc của dự án và thực hiện:

```powershell
dotnet restore
```

Kiểm tra khả năng biên dịch:

```powershell
dotnet build .\src\Washup.Web\Washup.Web.csproj
```

Chạy kiểm thử tự động:

```powershell
dotnet test .\tests\Washup.Tests\Washup.Tests.csproj
```

Chạy website:

```powershell
dotnet run --project .\src\Washup.Web\Washup.Web.csproj
```

Sau khi ứng dụng khởi động, đăng nhập bằng tài khoản có quyền quản trị để kiểm tra các chức năng trong khu vực Admin.

### 5.2. Kiểm thử quản lý danh mục dịch vụ

| STT | Nội dung kiểm thử | Kết quả mong đợi |
|---|---|---|
| 1 | Truy cập danh sách danh mục | Hiển thị các danh mục đã lưu. |
| 2 | Thêm danh mục hợp lệ | Danh mục được lưu vào Database. |
| 3 | Chỉnh sửa danh mục | Thông tin mới được cập nhật. |
| 4 | Nhập thiếu thông tin bắt buộc | Hệ thống thông báo lỗi và không lưu dữ liệu không hợp lệ. |
| 5 | Kiểm tra quan hệ với Service | Dịch vụ có thể được liên kết với danh mục tương ứng. |

### 5.3. Kiểm thử quản lý dịch vụ

| STT | Nội dung kiểm thử | Kết quả mong đợi |
|---|---|---|
| 1 | Truy cập danh sách dịch vụ | Hiển thị các dịch vụ đã lưu. |
| 2 | Thêm dịch vụ hợp lệ | Dịch vụ được lưu vào Database. |
| 3 | Chỉnh sửa thông tin dịch vụ | Thông tin được cập nhật chính xác. |
| 4 | Kiểm tra hình ảnh, đơn vị và thời gian xử lý | Các trường `ImageUrl`, `Unit`, `ProcessingTime` được lưu và hiển thị. |
| 5 | Thay đổi trạng thái dịch vụ | Trường `IsActive` được cập nhật. |
| 6 | Kiểm tra xóa dịch vụ đã có đơn hàng | Hệ thống không xóa dữ liệu đang được tham chiếu. |
| 7 | Kiểm tra liên kết cửa hàng và danh mục | Dịch vụ được gắn với dữ liệu liên quan phù hợp. |

### 5.4. Kiểm thử quản lý cửa hàng

| STT | Nội dung kiểm thử | Kết quả mong đợi |
|---|---|---|
| 1 | Truy cập danh sách cửa hàng | Hiển thị các cửa hàng đã lưu. |
| 2 | Thêm cửa hàng hợp lệ | Cửa hàng được lưu vào Database. |
| 3 | Chỉnh sửa thông tin cửa hàng | Thông tin được cập nhật. |
| 4 | Kiểm tra thông tin chủ sở hữu | Cửa hàng được liên kết với tài khoản người bán tương ứng. |
| 5 | Kiểm tra dữ liệu sau khi lưu | Thông tin trên giao diện khớp với dữ liệu trong SQLite. |

### 5.5. Kiểm tra cấu trúc Database

Có thể sử dụng các lệnh sau để kiểm tra lịch sử Migration:

```powershell
dotnet ef migrations list --project .\src\Washup.Web\Washup.Web.csproj
```

Kiểm tra trạng thái Git:

```powershell
git status
```

Ngoài ra, có thể mở tệp SQLite bằng công cụ quản lý SQLite để kiểm tra tên bảng, các trường dữ liệu, khóa chính, khóa ngoại và dữ liệu sau khi thực hiện thao tác trên giao diện.

## 6. Kết quả và hạn chế

### 6.1. Kết quả đạt được

Trong giai đoạn thực hiện dự án, các công việc chính đã đạt được gồm:

- Rà soát và cập nhật các Model phục vụ nghiệp vụ tài khoản, cửa hàng, đơn hàng, chi tiết đơn hàng và giao nhận.
- Bổ sung các thành phần dữ liệu `Promotion`, `Voucher` và `Payment` trong phạm vi cập nhật Database.
- Bổ sung bảng `ServiceCategory`, thiết lập quan hệ giữa danh mục và dịch vụ.
- Bổ sung các trường `ImageUrl`, `Unit`, `ProcessingTime` cho Model `Service`.
- Cập nhật `ApplicationDbContext`, Migration, Model Snapshot và `SeedData.cs` để đồng bộ cấu trúc dữ liệu.
- Xây dựng khu vực quản trị danh mục dịch vụ, dịch vụ và cửa hàng với các giao diện danh sách, thêm mới và chỉnh sửa.
- Bổ sung chức năng bật/tắt trạng thái dịch vụ và kiểm tra điều kiện xóa dịch vụ đã được sử dụng trong đơn hàng.
- Cập nhật điều hướng quản trị và giao diện liên quan.
- Hoàn thành commit `2ac35c4` cho nhóm chức năng quản lý danh mục, dịch vụ và cửa hàng; sau đó tiếp tục đồng bộ nhánh với `main` và ghi nhận commit `147928f`.
- Kiểm tra build thành công và kết quả kiểm thử tự động đạt 16/16 test Passed, 0 test Failed tại lần kiểm tra tương ứng.
- Rà soát cấu trúc Database, Migration và các quan hệ giữa 15 bảng để phục vụ việc xây dựng sơ đồ ERD và tài liệu báo cáo.

### 6.2. Hạn chế và nội dung cần lưu ý

- Một số nghiệp vụ quản lý có thể tiếp tục được điều chỉnh trong quá trình tích hợp với các nhánh chức năng khác của nhóm.
- Cần tiếp tục kiểm tra dữ liệu thực tế trong SQLite sau khi các thành viên cập nhật hoặc áp dụng Migration trên môi trường làm việc của mình.
- Dữ liệu mẫu trong `SeedData.cs` phục vụ phát triển và kiểm thử, không thay thế dữ liệu giao dịch thực tế.
- Một số trường thông tin trong Model được thiết kế cho khả năng mở rộng và hiển thị, nhưng việc sử dụng đầy đủ còn phụ thuộc vào các chức năng phía người dùng và người bán.
- Các cảnh báo nullable xuất hiện trong quá trình build cần được rà soát thêm, đặc biệt ở những thành phần ngoài phạm vi trực tiếp của phần quản lý danh mục và dịch vụ.
- Cần tiếp tục kiểm thử phối hợp giữa quản lý dịch vụ, đơn hàng, thanh toán và giao nhận để đảm bảo dữ liệu được liên kết thống nhất sau khi tích hợp toàn bộ chức năng.

Tài liệu này ghi nhận phạm vi công việc Database và Catalog đã thực hiện, làm cơ sở để các thành viên tiếp tục tích hợp, kiểm thử và bảo trì hệ thống WASHUP.
