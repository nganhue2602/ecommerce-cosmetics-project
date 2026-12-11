using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Controllers;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;
using Washup.Web.ViewModels;

namespace Washup.Tests;

public class AdminSellerOrderTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private ApplicationDbContext _db = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options;
        _db = new ApplicationDbContext(options);
        await _db.Database.MigrateAsync();
        await SeedData.InitializeAsync(_db);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private static ControllerContext BuildUserContext(int userId, string role)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        }, "TestAuth");

        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    private static ITempDataDictionary CreateTempData()
    {
        return new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider());
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    [Fact]
    public void OrderStatusHelper_AllowsValidFlowAndBlocksInvalidSkip()
    {
        var order = new Order
        {
            Status = "Pending",
            ShippingDetail = new ShippingDetail
            {
                FullName = "Test",
                PhoneNumber = "0900000001",
                Address = "HCM",
                PickupDate = DateTime.UtcNow.Date.AddDays(1),
                PickupTimeSlot = "08:00 - 10:00"
            }
        };

        Assert.False(OrderStatusHelper.TryApplyTransition(order, "Completed", null, out _));
        Assert.Equal("Pending", order.Status);

        Assert.True(OrderStatusHelper.TryApplyTransition(order, "Confirmed", null, out _));
        Assert.True(OrderStatusHelper.TryApplyTransition(order, "PickedUp", null, out _));
        Assert.NotNull(order.ShippingDetail.PickedUpAt);

        Assert.True(OrderStatusHelper.TryApplyTransition(order, "Processing", null, out _));
        Assert.True(OrderStatusHelper.TryApplyTransition(order, "Delivering", null, out _));
        Assert.True(OrderStatusHelper.TryApplyTransition(order, "Completed", null, out _));

        Assert.Equal("Completed", order.Status);
        Assert.NotNull(order.CompletedAt);
        Assert.NotNull(order.ShippingDetail.DeliveredAt);
        Assert.False(OrderStatusHelper.TryApplyTransition(order, "Cancelled", "Late", out _));
    }

    [Fact]
    public async Task SellerOrders_BlocksIdorAccessToAnotherSellersOrder()
    {
        var seller1 = await _db.Users.SingleAsync(u => u.Email == "seller1@washup.test");
        var seller2 = await _db.Users.SingleAsync(u => u.Email == "seller2@washup.test");
        var customer = await _db.Users.SingleAsync(u => u.Email == "customer@washup.test");
        var shop2 = await _db.Shops.FirstAsync(s => s.OwnerId == seller2.UserId);

        var orderOfShop2 = new Order
        {
            UserId = customer.UserId,
            ShopId = shop2.ShopId,
            Subtotal = 100000m,
            ShippingFee = 20000m,
            Discount = 0m,
            TotalAmount = 120000m,
            Status = "Pending"
        };
        _db.Orders.Add(orderOfShop2);
        await _db.SaveChangesAsync();

        var controller = new SellerOrdersController(_db)
        {
            ControllerContext = BuildUserContext(seller1.UserId, "Seller"),
            TempData = CreateTempData()
        };

        var detailsResult = await controller.Details(orderOfShop2.OrderId);
        Assert.IsType<ForbidResult>(detailsResult);

        var updateResult = await controller.UpdateStatus(orderOfShop2.OrderId, "Confirmed");
        Assert.IsType<ForbidResult>(updateResult);
    }

    [Fact]
    public async Task BusinessDashboard_CountsOnlyPaidOrdersInRevenue()
    {
        var customer = await _db.Users.SingleAsync(u => u.Email == "customer@washup.test");
        var shop1 = await _db.Shops.FirstAsync(s => s.ShopName == "WASHUP Demo 1");
        var service1 = await _db.Services.FirstAsync(s => s.ShopId == shop1.ShopId);

        var paidOrder = new Order
        {
            UserId = customer.UserId,
            ShopId = shop1.ShopId,
            Subtotal = 100000m,
            ShippingFee = 20000m,
            Discount = 0m,
            TotalAmount = 120000m,
            Status = "Completed",
            CompletedAt = DateTime.UtcNow
        };
        var unpaidOrder = new Order
        {
            UserId = customer.UserId,
            ShopId = shop1.ShopId,
            Subtotal = 80000m,
            ShippingFee = 30000m,
            Discount = 0m,
            TotalAmount = 110000m,
            Status = "Pending"
        };

        _db.Orders.AddRange(paidOrder, unpaidOrder);
        await _db.SaveChangesAsync();

        _db.OrderItems.Add(new OrderItem
        {
            OrderId = paidOrder.OrderId,
            ServiceId = service1.ServiceId,
            Quantity = 2m,
            UnitPrice = 50000m,
            TotalPrice = 100000m
        });

        _db.Payments.AddRange(
            new Payment
            {
                OrderId = paidOrder.OrderId,
                PaymentMethod = "VNPay",
                Amount = 120000m,
                PaymentStatus = "Paid",
                PaidAt = DateTime.UtcNow
            },
            new Payment
            {
                OrderId = unpaidOrder.OrderId,
                PaymentMethod = "COD",
                Amount = 110000m,
                PaymentStatus = "Unpaid"
            });

        await _db.SaveChangesAsync();

        var admin = await _db.Users.SingleAsync(u => u.Email == "admin@washup.test");
        var controller = new AdminController(_db)
        {
            ControllerContext = BuildUserContext(admin.UserId, "Admin")
        };

        var result = await controller.BusinessDashboard();
        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<BusinessDashboardViewModel>(view.Model);

        Assert.Equal(120000m, model.TotalRevenue);
        Assert.Equal(1, model.PaidOrders);
        Assert.True(model.TotalOrders >= 2);
        Assert.Contains(model.TopServices, s => s.ServiceId == service1.ServiceId && s.TotalQuantity >= 2m);
        Assert.Contains(model.RevenueByShop, s => s.ShopId == shop1.ShopId && s.PaidRevenue == 120000m);
    }

    [Fact]
    public async Task AdminUsers_ToggleActive_TogglesOtherUserAndPreventsSelfLock()
    {
        var admin = await _db.Users.SingleAsync(u => u.Email == "admin@washup.test");
        var customer = await _db.Users.SingleAsync(u => u.Email == "customer@washup.test");

        var controller = new AdminUsersController(_db)
        {
            ControllerContext = BuildUserContext(admin.UserId, "Admin"),
            TempData = CreateTempData()
        };

        await controller.ToggleActive(admin.UserId);
        Assert.True((await _db.Users.AsNoTracking().SingleAsync(u => u.UserId == admin.UserId)).IsActive);

        await controller.ToggleActive(customer.UserId);
        Assert.False((await _db.Users.AsNoTracking().SingleAsync(u => u.UserId == customer.UserId)).IsActive);

        await controller.ToggleActive(customer.UserId);
        Assert.True((await _db.Users.AsNoTracking().SingleAsync(u => u.UserId == customer.UserId)).IsActive);
    }
}
