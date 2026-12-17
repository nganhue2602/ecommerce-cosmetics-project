using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Services;
using Washup.Web.ViewModels;

namespace Washup.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var paidAmounts = await _db.Orders
            .AsNoTracking()
            .Where(o => o.Payments.Any(p => p.PaymentStatus == "Paid"))
            .Select(o => o.TotalAmount)
            .ToListAsync();

        var recentOrders = await _db.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.OrderId)
            .Take(6)
            .Select(o => new RecentOrderSummary
            {
                OrderId = o.OrderId,
                CustomerName = o.User.FullName,
                ShopName = o.Shop.ShopName,
                Status = o.Status,
                TotalAmount = o.TotalAmount
            })
            .ToListAsync();

        var recentCustomers = await _db.Users
            .AsNoTracking()
            .Where(u => u.Role == "Customer")
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .Select(u => new RecentCustomerSummary
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        var model = new AdminHubViewModel
        {
            TotalUsers = await _db.Users.CountAsync(),
            TotalCustomers = await _db.Users.CountAsync(u => u.Role == "Customer"),
            TotalShops = await _db.Shops.CountAsync(),
            TotalServices = await _db.Services.CountAsync(),
            TotalOrders = await _db.Orders.CountAsync(),
            PendingOrders = await _db.Orders.CountAsync(o =>
                o.Status != "Completed" && o.Status != "Cancelled"),
            PendingReviews = await _db.Reviews.CountAsync(r => r.Status == "Pending"),
            OpenReports = await _db.ReviewReports.CountAsync(r => r.Status == "Pending"),
            TotalRevenue = paidAmounts.Sum(),
            RecentOrders = recentOrders,
            RecentCustomers = recentCustomers
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> BusinessDashboard()
    {
        var orders = await _db.Orders
            .AsNoTracking()
            .Select(o => new
            {
                o.OrderId,
                o.UserId,
                o.ShopId,
                ShopName = o.Shop.ShopName,
                o.Status,
                o.TotalAmount,
                IsPaid = o.Payments.Any(p => p.PaymentStatus == "Paid")
            })
            .ToListAsync();

        var paidOrders = orders.Where(o => o.IsPaid).ToList();

        var orderItems = await _db.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.Status != "Cancelled")
            .Select(oi => new
            {
                oi.ServiceId,
                ServiceName = oi.Service.ServiceName,
                ShopName = oi.Service.Shop.ShopName,
                oi.Quantity,
                oi.TotalPrice,
                oi.OrderId
            })
            .ToListAsync();

        var statusBreakdown = OrderStatusHelper.AllStatuses
            .Select(status => new OrderStatusCountItem
            {
                Status = status,
                Label = OrderStatusHelper.GetLabel(status),
                Count = orders.Count(o => string.Equals(o.Status, status, StringComparison.OrdinalIgnoreCase))
            })
            .ToList();

        var topServices = orderItems
            .GroupBy(x => new { x.ServiceId, x.ServiceName, x.ShopName })
            .Select(g => new TopServiceItem
            {
                ServiceId = g.Key.ServiceId,
                ServiceName = g.Key.ServiceName,
                ShopName = g.Key.ShopName,
                TotalQuantity = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.TotalPrice),
                OrderCount = g.Select(x => x.OrderId).Distinct().Count()
            })
            .OrderByDescending(x => x.TotalQuantity)
            .ThenByDescending(x => x.TotalRevenue)
            .Take(8)
            .ToList();

        var allShops = await _db.Shops
            .AsNoTracking()
            .Select(s => new { s.ShopId, s.ShopName })
            .ToListAsync();

        var revenueByShop = allShops
            .Select(s =>
            {
                var shopOrders = orders.Where(o => o.ShopId == s.ShopId).ToList();
                var shopPaidOrders = shopOrders.Where(o => o.IsPaid).ToList();
                return new ShopRevenueItem
                {
                    ShopId = s.ShopId,
                    ShopName = s.ShopName,
                    TotalOrders = shopOrders.Count,
                    PaidOrders = shopPaidOrders.Count,
                    PaidRevenue = shopPaidOrders.Sum(o => o.TotalAmount)
                };
            })
            .OrderByDescending(x => x.PaidRevenue)
            .ThenByDescending(x => x.TotalOrders)
            .ToList();

        var model = new BusinessDashboardViewModel
        {
            TotalRevenue = paidOrders.Sum(o => o.TotalAmount),
            TotalOrders = orders.Count,
            PaidOrders = paidOrders.Count,
            PendingDeliveryOrders = orders.Count(o =>
                !string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(o.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)),
            CompletedOrders = orders.Count(o =>
                string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase)),
            CancelledOrders = orders.Count(o =>
                string.Equals(o.Status, "Cancelled", StringComparison.OrdinalIgnoreCase)),
            TotalCustomers = await _db.Users.CountAsync(u => u.Role == "Customer"),
            ActiveOrderingCustomers = orders.Select(o => o.UserId).Distinct().Count(),
            StatusBreakdown = statusBreakdown,
            TopServices = topServices,
            RevenueByShop = revenueByShop
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ServicesByStatus(string status)
    {
        var key = OrderStatusHelper.AllStatuses.FirstOrDefault(s =>
            string.Equals(s, status, StringComparison.OrdinalIgnoreCase));
        if (key is null) return BadRequest("Trạng thái không hợp lệ.");

        var rows = await _db.OrderItems.AsNoTracking()
            .Where(i => EF.Functions.Collate(i.Order.Status, "NOCASE") == key)
            .Select(i => new { i.ServiceId, i.Service.ServiceName, i.Order.Shop.ShopName,
                               i.OrderId, i.Quantity, i.TotalPrice })
            .ToListAsync();
        var services = rows.GroupBy(i => new { i.ServiceId, i.ServiceName, i.ShopName })
            .Select(g => new TopServiceItem {
                ServiceId = g.Key.ServiceId, ServiceName = g.Key.ServiceName,
                ShopName = g.Key.ShopName, TotalQuantity = g.Sum(i => i.Quantity),
                TotalRevenue = g.Sum(i => i.TotalPrice),
                OrderCount = g.Select(i => i.OrderId).Distinct().Count()
            }).OrderByDescending(s => s.OrderCount).ThenBy(s => s.ServiceName).ToList();
        ViewBag.StatusLabel = OrderStatusHelper.GetLabel(key);
        ViewBag.StatusKey = key;
        return View(services);
    }
}
