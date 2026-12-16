using Microsoft.EntityFrameworkCore;
using Washup.Web.Models;

namespace Washup.Web.Data;

public static class ReviewTestData
{
    public static async Task InitializeAsync(
        ApplicationDbContext db)
    {
        var user = await db.Users.FirstAsync(
            x => x.Email == "customer@washup.test");

        var services = await db.Services
            .OrderBy(x => x.ServiceId)
            .Take(3)
            .ToListAsync();

        foreach (var service in services)
        {
            var date = new DateTime(
                2026, 12, 1, 8, 0, 0,
                DateTimeKind.Utc)
                .AddMinutes(service.ServiceId);

            var exists = await db.Orders.AnyAsync(
                x => x.UserId == user.UserId &&
                     x.OrderDate == date);

            if (exists)
                continue;

            var order = new Order
            {
                UserId = user.UserId,
                ShopId = service.ShopId,
                OrderDate = date,
                Status = "Completed",
                Subtotal = service.Price,
                TotalAmount = service.Price
            };

            db.Orders.Add(order);
            await db.SaveChangesAsync();

            db.OrderItems.Add(new OrderItem
            {
                OrderId = order.OrderId,
                ServiceId = service.ServiceId,
                Quantity = 1,
                UnitPrice = service.Price,
                TotalPrice = service.Price
            });

            await db.SaveChangesAsync();
        }

        Console.WriteLine(
            "Review test orders are ready.");
    }
}
