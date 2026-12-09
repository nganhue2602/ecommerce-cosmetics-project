using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Models;

namespace Washup.Web.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext db)
    {
        await using var transaction =
            await db.Database.BeginTransactionAsync();

        var hasher = new PasswordHasher<User>();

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
                Role = role
            };

            user.PasswordHash =
                hasher.HashPassword(user, "WashupDemo@2026");

            db.Users.Add(user);
            await db.SaveChangesAsync();
            return user;
        }

        var admin = await GetUser(
            "Quản trị viên WASHUP",
            "admin@washup.test", "Admin");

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
                Phone = "0900000000"
            };

            db.Shops.Add(shop);
            await db.SaveChangesAsync();
            return shop;
        }

        var shop1 = await GetShop(
            seller1, "WASHUP Demo 1", "Quận 3, TP.HCM");

        var shop2 = await GetShop(
            seller2, "WASHUP Demo 2", "Quận 10, TP.HCM");

        async Task<Service> GetService(
            Shop shop, string name, decimal price)
        {
            var service = await db.Services.FirstOrDefaultAsync(
                x => x.ShopId == shop.ShopId &&
                     x.ServiceName == name);

            if (service != null)
                return service;

            service = new Service
            {
                ShopId = shop.ShopId,
                ServiceName = name,
                Description = "Dịch vụ mẫu phục vụ kiểm thử.",
                Price = price
            };

            db.Services.Add(service);
            await db.SaveChangesAsync();
            return service;
        }

        var laundry = await GetService(
            shop1, "Giặt sấy quần áo", 50000);

        var dryClean = await GetService(
            shop1, "Giặt hấp", 80000);

        var shoes = await GetService(
            shop2, "Vệ sinh giày", 100000);

        async Task<OrderItem> GetOrderItem(
            User user, Service service,
            string status, int marker)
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

            var order = new Order
            {
                UserId = user.UserId,
                OrderDate = date,
                Status = status,
                TotalAmount = service.Price
            };

            db.Orders.Add(order);
            await db.SaveChangesAsync();

            var item = new OrderItem
            {
                OrderId = order.OrderId,
                ServiceId = service.ServiceId,
                Quantity = 1,
                UnitPrice = service.Price,
                Subtotal = service.Price
            };

            db.OrderItems.Add(item);
            await db.SaveChangesAsync();
            return item;
        }

        async Task<Review> GetReview(
            User user, Service service,
            int rating, string comment,
            string status, int day, int marker)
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

        // Don hang dung de kiem tra dieu kien review.
        await GetOrderItem(customer, laundry, "Completed", 101);
        await GetOrderItem(customer, dryClean, "Processing", 102);
        await GetOrderItem(customer, shoes, "Cancelled", 103);
        await GetOrderItem(customerB, laundry, "Completed", 104);
        await GetOrderItem(customer, shoes, "Completed", 105);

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

        var today = DateTime.UtcNow.AddHours(7).Date;
        var promotion = await db.Promotions.SingleOrDefaultAsync(x => x.PromotionName == "Ưu đãi trải nghiệm WashUp");
        if (promotion is null)
        {
            promotion = new Promotion
            {
                PromotionName = "Ưu đãi trải nghiệm WashUp",
                Description = "Chương trình dùng để chạy thử chức năng voucher.",
                StartDate = today.AddDays(-1),
                EndDate = today.AddDays(90)
            };
            db.Promotions.Add(promotion);
        }

        foreach (var voucher in new[]
        {
            new Voucher { Code = "GIAM10", Name = "Giảm 10%", Description = "Giảm tối đa 50.000đ.",
                DiscountType = Voucher.Percentage, DiscountValue = 10m, MaxDiscountAmount = 50000m },
            new Voucher { Code = "GIAM20K", Name = "Giảm 20.000đ", Description = "Đơn từ 150.000đ tiền dịch vụ.",
                DiscountType = Voucher.FixedAmount, DiscountValue = 20000m, MinOrderAmount = 150000m },
            new Voucher { Code = "FREESHIP", Name = "Miễn phí giao nhận", Description = "Đơn từ 200.000đ tiền dịch vụ.",
                DiscountType = Voucher.FreeShipping, MinOrderAmount = 200000m }
        })
        {
            if (await db.Vouchers.AnyAsync(x => x.Code == voucher.Code))
                continue;

            voucher.Promotion = promotion;
            voucher.StartDate = today.AddDays(-1);
            voucher.EndDate = today.AddDays(90);
            voucher.UsageLimit = 100;
            db.Vouchers.Add(voucher);
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        Console.WriteLine("WASHUP Seed Data completed.");
    }
}
