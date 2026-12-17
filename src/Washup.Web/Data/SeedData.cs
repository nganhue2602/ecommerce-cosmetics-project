using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Models;

namespace Washup.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext db, string? catalogPath = null)
    {
        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var hasher = new PasswordHasher<User>();

        var demoPassword =
            Environment.GetEnvironmentVariable("WASHUP_DEMO_PASSWORD")
            ?? "WashupDemo@2026";

        var emptyCatalog = catalogPath != null && !await db.Shops.AnyAsync();
        // 1. USER

        string GetDemoPassword(string role)
        {
            return Environment.GetEnvironmentVariable(
                "WASHUP_" + role.ToUpperInvariant() + "_PASSWORD")
                ?? demoPassword;
        }

        async Task<User> GetUser(
            string name, string email, string role)
        {
            var existing = await db.Users
                .SingleOrDefaultAsync(x => x.Email == email);

            if (existing != null)
                return existing;

            var user = new User
            {
                FullName = name,
                Email = email,
                Role = role,
                IsActive = true
            };

            user.PasswordHash =
                hasher.HashPassword(user, GetDemoPassword(role));

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return user;
        }

        var admin = await GetUser(
            "Quản trị viên WASHUP",
            "admin@washup.test", "Admin");
        admin.PasswordHash = hasher.HashPassword(admin, GetDemoPassword("Admin"));
        admin.IsActive = true;
        await db.SaveChangesAsync();

        var seller1 = await GetUser(
            "Chủ cửa hàng 1",
            "seller1@washup.test", "Seller");

        var seller2 = await GetUser(
            "Chủ cửa hàng 2",
            "seller2@washup.test", "Seller");

        var customer = await GetUser(
            "Khách hàng WASHUP",
            "customer@washup.test", "Customer");

        var customerB = await GetUser(
            "Khách hàng B",
            "customerb@washup.test", "Customer");

        var customerC = await GetUser(
            "Khách hàng C",
            "customerc@washup.test", "Customer");

        // 2. SHOP

        async Task<Shop> GetShop(
            User owner, string name, string address)
        {
            var shop = await db.Shops.FirstOrDefaultAsync(
                x => x.OwnerId == owner.UserId &&
                     x.ShopName == name);

            if (shop != null)
                return shop;

            shop = new Shop
            {
                OwnerId = owner.UserId,
                ShopName = name,
                Address = address,
                Phone = "0900000000",
                IsActive = true
            };

            db.Shops.Add(shop);
            await db.SaveChangesAsync();

            return shop;
        }

        var shop1 = await GetShop(
            seller1, "WASHUP Demo 1", "Quận 3, TP.HCM");

        var shop2 = await GetShop(
            seller2, "WASHUP Demo 2", "Quận 10, TP.HCM");

        // 3. SERVICE

                // 3. SERVICE

        async Task<ServiceCategory> GetCategory(string name)
        {
            var category = await db.ServiceCategories
                .FirstOrDefaultAsync(
                    x => x.CategoryName == name);

            if (category != null)
                return category;

            category = new ServiceCategory
            {
                CategoryName = name
            };

            db.ServiceCategories.Add(category);
            await db.SaveChangesAsync();

            return category;
        }

        async Task<Service> GetService(
            Shop shop,
            string name,
            decimal price,
            string categoryName,
            string unit,
            string processingTime,
            string description,
            string imageUrl,
            string? oldName = null)
        {
            var category = await GetCategory(categoryName);

            var service = await db.Services
                .FirstOrDefaultAsync(x =>
                    x.ShopId == shop.ShopId &&
                    (x.ServiceName == name ||
                     (oldName != null &&
                      x.ServiceName == oldName)));

            if (service == null)
            {
                service = new Service
                {
                    ShopId = shop.ShopId,
                    ServiceName = name,
                    Price = price,
                    IsActive = true
                };

                db.Services.Add(service);
            }

            service.ServiceName = name;
            service.ServiceCategoryId ??= category.ServiceCategoryId;

            if (string.IsNullOrWhiteSpace(service.Unit))
                service.Unit = unit;

            if (string.IsNullOrWhiteSpace(service.ProcessingTime))
                service.ProcessingTime = processingTime;

            if (string.IsNullOrWhiteSpace(service.ImageUrl))
                service.ImageUrl = imageUrl;

            if (string.IsNullOrWhiteSpace(service.Description) ||
                service.Description == "Dịch vụ mẫu phục vụ kiểm thử.")
            {
                service.Description = description;
            }

            await db.SaveChangesAsync();

            return service;
        }

        var laundry = await GetService(
            shop1,
            "Giặt sấy quần áo",
            50000m,
            "Giặt thường",
            "kg",
            "24",
            "Giặt sạch và sấy khô quần áo hằng ngày, tiện lợi cho lịch trình bận rộn.",
            "/images/dich-vu-giat-say-chuyen-nghiep-cua-chung-toi.jpg");

        var dryClean = await GetService(
            shop1,
            "Giặt hấp quần áo",
            80000m,
            "Chăm sóc chuyên biệt",
            "món",
            "48",
            "Chăm sóc các loại trang phục cần phương pháp làm sạch chuyên biệt.",
            "https://images.unsplash.com/photo-1598033129183-c4f50c736f10?auto=format&fit=crop&w=700&q=80",
            "Giặt hấp");

        var shoes = await GetService(
            shop2,
            "Vệ sinh giày thể thao",
            100000m,
            "Chăm sóc giày",
            "đôi",
            "48",
            "Làm sạch và chăm sóc giày thể thao, giúp giày giữ vẻ ngoài sạch sẽ và gọn gàng.",
            "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=700&q=80",
            "Vệ sinh giày");

        await GetService(
            shop2,
            "Giặt chăn mền",
            60000m,
            "Đồ gia dụng",
            "món",
            "48",
            "Làm sạch chăn mền và các đồ dùng giường ngủ.",
            "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?auto=format&fit=crop&w=700&q=80");

        await GetService(
            shop2,
            "Giặt rèm cửa",
            35000m,
            "Đồ gia dụng",
            "kg",
            "72",
            "Vệ sinh rèm cửa phù hợp với chất liệu và hướng dẫn chăm sóc.",
            "https://images.unsplash.com/photo-1618221195710-dd6b41faaea6?auto=format&fit=crop&w=700&q=80");

        await GetService(
            shop2,
            "Giặt thú bông",
            30000m,
            "Đồ dùng cá nhân",
            "món",
            "48",
            "Làm sạch thú bông bằng phương pháp chăm sóc phù hợp với chất liệu.",
            "https://images.unsplash.com/photo-1559454403-b8fb88521f11?auto=format&fit=crop&w=700&q=80");

        await GetService(
            shop1,
            "Giặt nhanh",
            25000m,
            "Tiết kiệm thời gian",
            "kg",
            "4",
            "Dịch vụ giặt ủi dành cho khách hàng cần xử lý quần áo trong thời gian ngắn.",
            "https://images.unsplash.com/photo-1521656693074-0ef32e80a5d5?auto=format&fit=crop&w=700&q=80");

        await GetService(
            shop1,
            "Ủi quần áo",
            10000m,
            "Hoàn thiện trang phục",
            "món",
            "12",
            "Giúp trang phục phẳng phiu, gọn gàng và sẵn sàng sử dụng.",
            "https://images.unsplash.com/photo-1489274495757-95c7c837b101?auto=format&fit=crop&w=700&q=80");



        // 4. PROMOTION

        var promotion = await db.Promotions
            .FirstOrDefaultAsync(
                x => x.PromotionName == "Khuyến mãi WASHUP");

        if (promotion == null)
        {
            promotion = new Promotion
            {
                PromotionName = "Khuyến mãi WASHUP",
                Description = "Chương trình ưu đãi dành cho khách hàng WASHUP.",
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2027, 12, 31),
                IsActive = true
            };

            db.Promotions.Add(promotion);
            await db.SaveChangesAsync();
        }

        // 5. VOUCHER

        async Task<Voucher> GetVoucher(
            string code,
            string name,
            string description,
            string discountType,
            decimal discountValue,
            decimal minOrderAmount,
            decimal? maxDiscountAmount)
        {
            var voucher = await db.Vouchers
                .FirstOrDefaultAsync(x => x.Code == code);

            if (voucher != null)
                return voucher;

            voucher = new Voucher
            {
                PromotionId = promotion.PromotionId,
                Code = code,
                Name = name,
                Description = description,
                DiscountType = discountType,
                DiscountValue = discountValue,
                MinOrderAmount = minOrderAmount,
                MaxDiscountAmount = maxDiscountAmount,
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2027, 12, 31),
                UsageLimit = 100,
                UsedCount = 0,
                IsActive = true
            };

            db.Vouchers.Add(voucher);
            await db.SaveChangesAsync();

            return voucher;
        }

        await GetVoucher(
            "GIAM10",
            "Giảm 10%",
            "Giảm 10% giá trị đơn hàng.",
            "Percentage",
            10m,
            0m,
            50000m);

        await GetVoucher(
            "GIAM20K",
            "Giảm 20.000đ",
            "Giảm trực tiếp 20.000đ cho đơn hàng đủ điều kiện.",
            "FixedAmount",
            20000m,
            150000m,
            null);

        await GetVoucher(
            "FREESHIP",
            "Miễn phí giao nhận",
            "Miễn phí giao nhận cho đơn hàng đủ điều kiện.",
            "FreeShipping",
            0m,
            200000m,
            null);

        // 6. SHIPPING FEE

        decimal CalculateShippingFee(decimal amount)
        {
            if (amount < 100000m)
                return 30000m;

            if (amount < 300000m)
                return 20000m;

            return 0m;
        }

        // 7. ORDER AND ORDER ITEM

        async Task<OrderItem> GetOrderItem(
            User user,
            Service service,
            string status,
            int marker)
        {
            var date = new DateTime(
                2026, 11, 20, 8, 0, 0, DateTimeKind.Utc)
                .AddMinutes(marker);

            var existing = await db.OrderItems
                .Include(x => x.Order)
                .FirstOrDefaultAsync(x =>
                    x.Order.UserId == user.UserId &&
                    x.Order.OrderDate == date &&
                    x.ServiceId == service.ServiceId);

            if (existing != null)
                return existing;

            var subtotal = service.Price;
            var shippingFee = CalculateShippingFee(subtotal);
            var discount = 0m;

            var order = new Order
            {
                UserId = user.UserId,
                ShopId = service.ShopId,
                OrderDate = date,
                Status = status,
                Subtotal = subtotal,
                ShippingFee = shippingFee,
                Discount = discount,
                TotalAmount = subtotal + shippingFee - discount
            };

            db.Orders.Add(order);
            await db.SaveChangesAsync();

            var item = new OrderItem
            {
                OrderId = order.OrderId,
                ServiceId = service.ServiceId,
                Quantity = 1m,
                UnitPrice = service.Price,
                TotalPrice = service.Price
            };

            db.OrderItems.Add(item);
            await db.SaveChangesAsync();

            return item;
        }

        // 8. REVIEW

        async Task<Review> GetReview(
            User user,
            Service service,
            int rating,
            string comment,
            string status,
            int day,
            int marker)
        {
            var item = await GetOrderItem(
                user, service, "Completed", marker);

            var existing = await db.Reviews
                .SingleOrDefaultAsync(
                    x => x.OrderItemId == item.OrderItemId);

            if (existing != null)
                return existing;

            var review = new Review
            {
                OrderItemId = item.OrderItemId,
                UserId = user.UserId,
                Rating = rating,
                Comment = comment,
                Status = status,
                CreatedAt = new DateTime(
                    2026, 11, day, 10, 0, 0,
                    DateTimeKind.Utc)
            };

            db.Reviews.Add(review);
            await db.SaveChangesAsync();

            return review;
        }

        var reviewA = await GetReview(
            customer, laundry, 5,
            "Quần áo sạch, thơm và giao đúng hẹn.",
            "Approved", 26, 1);

        await GetReview(customerB, laundry, 4,
            "Dịch vụ tốt, nhân viên nhiệt tình.",
            "Approved", 25, 2);

        await GetReview(customerC, laundry, 2,
            "Thời gian giao nhận hơi chậm.",
            "Pending", 27, 3);

        await GetReview(customer, dryClean, 4,
            "Quần áo được xử lý khá tốt.",
            "Approved", 24, 4);

        await GetReview(customerB, dryClean, 2,
            "Chất lượng chưa như mong đợi.",
            "Approved", 25, 5);

        await GetReview(customerC, dryClean, 1,
            "Dịch vụ chưa đáp ứng yêu cầu.",
            "Approved", 26, 6);

        await GetReview(customer, shoes, 5,
            "Giày sạch đẹp, rất hài lòng.",
            "Approved", 24, 7);

        await GetReview(customerB, shoes, 3,
            "Chất lượng ở mức trung bình.",
            "Approved", 26, 8);

        await GetReview(customerC, shoes, 2,
            "Một số vết bẩn vẫn còn.",
            "Approved", 27, 9);

        await GetReview(customerB, laundry, 1,
            "Nội dung mẫu bị từ chối.",
            "Rejected", 27, 10);

        await GetReview(customerC, shoes, 3,
            "Nội dung mẫu đã được ẩn.",
            "Hidden", 27, 11);

        // Đơn hàng dùng để kiểm tra điều kiện review.
        await GetOrderItem(customer, laundry, "Completed", 101);
        await GetOrderItem(customer, dryClean, "Processing", 102);
        await GetOrderItem(customer, shoes, "Cancelled", 103);
        await GetOrderItem(customerB, laundry, "Completed", 104);
        await GetOrderItem(customer, shoes, "Completed", 105);

        // 9. HELPFUL VOTES

        foreach (var voter in new[] { customerB, customerC })
        {
            if (!await db.HelpfulVotes.AnyAsync(x =>
                x.ReviewId == reviewA.ReviewId &&
                x.UserId == voter.UserId))
            {
                db.HelpfulVotes.Add(new HelpfulVote
                {
                    ReviewId = reviewA.ReviewId,
                    UserId = voter.UserId
                });
            }
        }

        // 10. REVIEW REPORT

        if (!await db.ReviewReports.AnyAsync(x =>
            x.ReviewId == reviewA.ReviewId &&
            x.UserId == customerC.UserId))
        {
            db.ReviewReports.Add(new ReviewReport
            {
                ReviewId = reviewA.ReviewId,
                UserId = customerC.UserId,
                Reason = "Nội dung cần xác minh",
                Description = "Báo cáo mẫu phục vụ kiểm thử.",
                Status = "Pending"
            });
        }

        // 11. ADMIN REPLY
           if (!await db.AdminReplies.AnyAsync(
            x => x.ReviewId == reviewA.ReviewId))
        {
            db.AdminReplies.Add(new AdminReply
            {
                ReviewId = reviewA.ReviewId,
                AdminId = admin.UserId,
                ReplyContent = "Cảm ơn bạn đã sử dụng WASHUP."
            });
        }

        await db.SaveChangesAsync();
        // Optional public demo catalog, only supplied by the Development --seed-demo path.
        if (catalogPath != null)
        {
            using var demoDoc = System.Text.Json.JsonDocument.Parse(
                await System.IO.File.ReadAllTextAsync(catalogPath));
            var demoRoot = demoDoc.RootElement;
            var demoShops = demoRoot.GetProperty("shops").EnumerateArray().ToArray();
            var demoServices = demoRoot.GetProperty("services").EnumerateArray().ToArray();
            if (demoShops.Length != 6 || demoServices.Length != 36)
                throw new InvalidOperationException("Incomplete catalog.");
            foreach (var location in demoShops)
            {
                var label = location.GetProperty("shopName").GetString()!;
                var place = location.GetProperty("address").GetString()!;
                Shop target;
                if (label == shop1.ShopName) target = shop1;
                else if (label == shop2.ShopName) target = shop2;
                else
                {
                    var key = location.GetProperty("shopId").GetInt32();
                    var demoOwner = await GetUser($"Demo Seller {key}",
                        $"catalog-{key}@washup.test", "Seller");
                    target = await GetShop(demoOwner, label, place);
                }
                target.Latitude ??= location.GetProperty("latitude").GetDouble();
                target.Longitude ??= location.GetProperty("longitude").GetDouble();
                target.Description ??= location.GetProperty("description").GetString();
                var offers = demoServices.Where(x =>
                    x.GetProperty("shopName").GetString() == label).ToList();
                if (offers.Count != 6)
                    throw new InvalidOperationException($"Expected six services for {label}.");
                foreach (var offer in offers)
                {
                    string Field(string prop) => offer.GetProperty(prop).ToString();
                    var startName = Field("name");
                    var available = await GetService(target, startName,
                        offer.GetProperty("price").GetDecimal(), Field("category"),
                        Field("unit"), Field("processingTime"), Field("description"), Field("imageUrl"));
                    // Match the snapshot on a fresh install. Preserve existing custom data.
                    if (emptyCatalog)
                    {
                        available.Price = offer.GetProperty("price").GetDecimal();
                        available.ImageUrl = Field("imageUrl");
                        available.Description = Field("description");
                        available.Unit = Field("unit");
                        available.ProcessingTime = Field("processingTime");
                        available.ServiceCategoryId = (await GetCategory(Field("category"))).ServiceCategoryId;
                    }
                }
                await db.SaveChangesAsync();
            }
            if (emptyCatalog && (await db.Shops.CountAsync() != 6 ||
                await db.Services.CountAsync() != 36))
                throw new InvalidOperationException("Catalog conflicts with default seed. Transaction cancelled.");
        }
        await transaction.CommitAsync();

        Console.WriteLine("WASHUP Seed Data completed.");
    }
}
