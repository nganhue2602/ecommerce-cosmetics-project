namespace Washup.Web.ViewModels;

public class AdminHubViewModel
{
    public int TotalUsers { get; set; }
    public int TotalShops { get; set; }
    public int TotalServices { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int PendingReviews { get; set; }
    public int OpenReports { get; set; }
    public decimal TotalRevenue { get; set; }
    public int TotalCustomers { get; set; }
    public List<RecentOrderSummary> RecentOrders { get; set; } = new();
    public List<RecentCustomerSummary> RecentCustomers { get; set; } = new();
}

public class RecentOrderSummary
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = "";
    public string ShopName { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal TotalAmount { get; set; }
}

public class RecentCustomerSummary
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class BusinessDashboardViewModel
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PaidOrders { get; set; }
    public int PendingDeliveryOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int TotalCustomers { get; set; }
    public int ActiveOrderingCustomers { get; set; }
    public List<OrderStatusCountItem> StatusBreakdown { get; set; } = new();
    public List<TopServiceItem> TopServices { get; set; } = new();
    public List<ShopRevenueItem> RevenueByShop { get; set; } = new();
}

public class OrderStatusCountItem
{
    public string Status { get; set; } = "";
    public string Label { get; set; } = "";
    public int Count { get; set; }
}

public class TopServiceItem
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";
    public string ShopName { get; set; } = "";
    public decimal TotalQuantity { get; set; }
    public decimal TotalRevenue { get; set; }
    public int OrderCount { get; set; }
}

public class ShopRevenueItem
{
    public int ShopId { get; set; }
    public string ShopName { get; set; } = "";
    public int TotalOrders { get; set; }
    public int PaidOrders { get; set; }
    public decimal PaidRevenue { get; set; }
}
