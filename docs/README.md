# WASHUP – DOCUMENTATION

**Hệ thống tài liệu đồ án Phát triển ứng dụng Thương mại điện tử – Nhóm 06**

[Trang chủ GitHub](../README.md) · [Website Demo](https://ecommerce-cosmetics-project-production.up.railway.app/)

---

## 1. Phân tích hệ thống

| STT | Tài liệu | Đường dẫn |
|---|---|---|
| 01 | Yêu cầu hệ thống | [Requirements](../REQUIREMENTS.md) |
| 02 | Kế hoạch dự án | [Project Plan](../PROJECT_PLAN.md) |
| 03 | Phân tích đối thủ cạnh tranh | [Competitor Analysis](01-analysis/competitor-analysis.md) |
| 04 | Quy trình nghiệp vụ | [Business Workflow](01-analysis/business-workflow.md) |
| 05 | Vai trò người dùng | [User Roles](01-analysis/user-roles.md) |

## 2. Thiết kế hệ thống

| STT | Tài liệu | Đường dẫn |
|---|---|---|
| 01 | Thiết kế giao diện | [UI/UX Design](02-design/ui-design.md) |
| 02 | Sơ đồ quy trình nghiệp vụ | [BPMN](02-design/BPMN.drawio.png) |
| 03 | Figma Desktop | [Desktop](https://www.figma.com/design/p4EBFAqGgOjcB507kXeW5z/Washup_figma_N6_Desktop?node-id=15-65) |
| 04 | Figma Mobile | [Mobile](https://www.figma.com/design/p31vt4Q6LlRB4zYHKwZi2B/Washup_figma_N6_Mobile?node-id=0-1) |

## 3. Phát triển chức năng

| STT | Tài liệu | Đường dẫn |
|---|---|---|
| 01 | Database và danh mục | [Database Catalog](final-project/01-database-catalog.md) |
| 02 | Giao diện danh mục | [Catalog UI](final-project/02-catalog-ui.md) |
| 03 | Giỏ hàng và đặt hàng | [Cart & Checkout](commerce/cart-checkout-order.md) |
| 04 | Voucher và khuyến mãi | [Voucher](commerce/voucher-promotion.md) |
| 05 | Triển khai voucher | [Voucher Implementation](final-project/03-voucher-promotion.md) |
| 06 | Thanh toán | [Payment](final-project/04-payment.md) |
| 07 | Giao nhận | [Shipping](final-project/05-shipping.md) |
| 08 | Quản trị hệ thống | [Admin Business](final-project/07-admin-business.md) |
| 09 | Hệ thống đánh giá | [Review System](review-system/) |
| 10 | Báo cáo phân hệ đánh giá | [Review Documentation](hethongdanhgia/) |

## 4. Kiểm thử và minh chứng

| STT | Tài liệu | Đường dẫn |
|---|---|---|
| 01 | Ma trận kiểm thử | [Test Matrix](qa/yt03-test-matrix.md) |
| 02 | Kiểm thử bảo mật | [Security Testing](qa/yt05-security-testing.md) |
| 03 | Kiểm tra giá và số lượng | [Price & Quantity](qa/yt06-price-quantity-tampering.md) |
| 04 | Kiểm tra quyền sở hữu | [Order Ownership](qa/yt07-order-ownership-testing.md) |
| 05 | Kiểm thử tự động | [Automated Tests](../tests/Washup.Tests/) |
| 06 | Hình ảnh minh chứng | [Screenshots](YT-MinhChung/) |

## 5. Mã nguồn và triển khai

| Nội dung | Đường dẫn |
|---|---|
| Mã nguồn chính thức | [Washup.Web](../src/Washup.Web/) |
| Cơ sở dữ liệu | [Database](../src/Washup.Web/Data/) |
| Migration | [Migrations](../src/Washup.Web/Data/Migrations/) |
| Docker | [Dockerfile](../Dockerfile) |
| Hướng dẫn cài đặt | [README](../README.md) |
| Website | [Railway](https://ecommerce-cosmetics-project-production.up.railway.app/) |

## 6. Phụ lục và quản lý dự án

| Phụ lục | Nội dung | Đường dẫn |
|---|---|---|
| A | Mã nguồn và website triển khai | [Repository](../README.md) |
| B | Cơ sở dữ liệu | [Database](../src/Washup.Web/Data/) |
| C | Hướng dẫn cài đặt | [Setup Guide](../README.md) |
| D | Tài khoản Demo | [Demo Accounts](../README.md#demo-accounts) |
| E | Hình ảnh minh chứng | [Screenshots](YT-MinhChung/) |
| F | Test Case và kết quả kiểm thử | [Testing](qa/) |
| G | Nhật ký sử dụng AI | [AI Usage Log](../AI_USAGE_LOG.md) |
| H | Danh sách nguồn kế thừa | [Source Inventory](../SOURCE_INVENTORY.md) |
| I | Lịch sử đóng góp | [Commit History](https://github.com/nganhue2602/ecommerce-cosmetics-project/commits/main/) |
| J | Nhật ký thay đổi phạm vi | [Change Log](../CHANGELOG.md) |

---

**WASHUP – Nhóm 06 | Đại học Kinh tế Thành phố Hồ Chí Minh**