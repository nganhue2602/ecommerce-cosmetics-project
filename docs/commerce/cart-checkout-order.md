# WASHUP - Cart, Checkout and Order Management

## 1. Contributor

- Member: Ngan Hue
- Branch: ngan-hue/integration
- Module: Cart, Checkout, Order Management and Integration

## 2. Objectives

- Integrate the original WASHUP frontend with ASP.NET Core MVC.
- Replace localStorage cart processing with server-side Session.
- Retrieve service information and prices from SQLite.
- Integrate voucher and shipping calculations.
- Implement checkout and order persistence.
- Provide customer order history and order details.

## 3. Implemented Features

### Shopping Cart

- Add services to cart.
- Update service quantity.
- Remove services from cart.
- Retrieve service prices from the database.
- Calculate subtotal on the server.
- Maintain cart data during the browser session.
- Preserve the original WASHUP interface.

### Voucher and Shipping

- Integrate VoucherService.
- Integrate ShippingService.
- Validate voucher conditions.
- Calculate shipping fees, discounts and total amount.
- Recalculate costs when cart quantity changes.

### Checkout

- Require Customer authentication.
- Collect customer and pickup information.
- Validate phone number, address, pickup date and time slot.
- Recalculate order costs on the server.
- Support Cash on Delivery (COD).

### Order Management

- Create Order and OrderItem records.
- Create ShippingDetail and Payment records.
- Update voucher usage within a database transaction.
- Clear the cart after successful order creation.
- Display order confirmation, history and details.

## 4. Main Source Files

- Controllers/CartController.cs
- Controllers/CartApiController.cs
- Controllers/CartQuoteController.cs
- Controllers/CheckoutController.cs
- Controllers/OrdersController.cs
- ViewModels/CartViewModel.cs
- ViewModels/CheckoutViewModel.cs
- Views/Checkout/
- Views/Orders/
- wwwroot/cart.html
- wwwroot/service-detail.html
- wwwroot/js/cart.js
- wwwroot/js/cart-voucher.js
- wwwroot/css/checkout.css

## 5. Business Workflow

Customer selects service
-> Cart API
-> Session and SQLite
-> Voucher and shipping calculation
-> Checkout
-> Server-side validation
-> Database transaction
-> Order confirmation
-> Order history

## 6. Database Integration

Existing shared entities:

- User
- Shop
- Service
- Order
- OrderItem
- ShippingDetail
- Voucher
- Payment

No additional database migration is introduced by this module.

## 7. Security

- Customer role authorization for checkout and order history.
- Anti-forgery token validation for cart mutations and checkout.
- Server-side service price calculation.
- Server-side input validation.
- Order ownership validation to prevent unauthorized access.
- Transaction-based order persistence.

## 8. Testing

Manual test coverage includes:

- Add, update and remove cart items.
- Calculate subtotal using database prices.
- Apply valid and invalid voucher codes.
- Calculate shipping fees.
- Validate checkout information.
- Create and retrieve orders.
- Inspect persisted database records.
- Check responsive layouts.

Evidence is maintained separately in the project report.

Final test results must be verified before release.

## 9. Current Limitations

- Checkout currently supports one shop per order.
- Online payment gateway integration is pending.
- Catalog and service detail data require full database synchronization.
- Session cart is stored in server memory.
- Concurrent duplicate order submission requires additional protection.
- Full integration and deployment testing remain necessary.

## 10. AI Usage

ChatGPT was used to assist with implementation planning,
code generation, debugging and test preparation.

The contributor is responsible for reviewing generated code,
executing tests and validating the implementation.

## 11. Multi-shop Checkout

The checkout module supports services from multiple shops.

- Group cart items by ShopId.
- Calculate shipping fees separately for each shop.
- Validate voucher eligibility for each shop.
- Display individual shop totals and the combined total.
- Create separate orders for each shop.
- Save all orders within a shared database transaction.
- Roll back all changes if order creation fails.
- Display multiple order IDs after successful checkout.

### Additional source files

- Services/MultiShopCheckoutService.cs
- ViewModels/ShopCheckoutViewModel.cs
- Views/Checkout/MultiSuccess.cshtml

### Current limitations

- Online payment for multiple orders requires further integration.
- Duplicate submission protection is currently client-side.
- Each eligible shop order consumes one voucher usage.
- No parent order entity is introduced.

### Report evidence

- NH28-MultiShop-Cart.png
- NH29-MultiShop-Checkout.png
- NH30-MultiShop-Success.png


## 12. Payment UI Preparation

- Added COD and VNPay payment options to Checkout.
- COD remains the default payment method.
- VNPay is temporarily disabled pending backend integration.
- Preserved existing checkout validation and multi-shop order splitting.
- Completed seven manual UI verification scenarios.
- Full VNPay Sandbox integration and callback testing are pending.


## 13. Checkout Idempotency

- Generate a unique CheckoutToken for each checkout form.
- Submit the token through a hidden form field.
- Validate the token on the server.
- Check existing orders before and inside the database transaction.
- Add a unique composite index on UserId, CheckoutToken and ShopId.
- Preserve multi-shop order splitting.
- Preserve existing orders through a nullable CheckoutToken.
- Prevent duplicate orders for repeated submissions using the same token.

### Migration

AddCheckoutIdempotency

### Manual testing

- Submit two concurrent checkout requests using the same token.
- Verify both responses reference the same order IDs.
- Verify only one order per shop exists for the tested token.

### Limitation

Different checkout tokens represent separate checkout requests.


## 14. Unified Service Detail Integration

- Unified legacy and MVC service detail pages.
- Preserved WASHUP visual identity.
- Added quantity selection and estimated cost.
- Integrated database-driven service information.
- Added breadcrumbs and related service cards.
- Preserved Review, Helpful and Report functionality.
- Integrated Recently Viewed from PR #95.
- Integrated Seller Shipping from PR #94.
- Redirected legacy detail URLs to MVC.
- Verified 20 manual integration scenarios.
- Added catalog script versioning to reduce stale cache issues.

