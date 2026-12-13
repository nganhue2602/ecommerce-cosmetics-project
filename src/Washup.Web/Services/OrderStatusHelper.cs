using Washup.Web.Models;

namespace Washup.Web.Services;

/// <summary>
/// Centralizes valid order status transitions, labels, and state updates
/// shared by Admin and Seller order management controllers.
/// </summary>
public static class OrderStatusHelper
{
    public static readonly string[] AllStatuses =
    {
        "Pending",
        "Confirmed",
        "PickedUp",
        "Processing",
        "Delivering",
        "Completed",
        "Cancelled"
    };

    private static readonly Dictionary<string, string[]> AllowedTransitions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Pending"] = new[] { "Confirmed", "Cancelled" },
        ["Confirmed"] = new[] { "PickedUp", "Cancelled" },
        ["PickedUp"] = new[] { "Processing", "Cancelled" },
        ["Processing"] = new[] { "Delivering" },
        ["Delivering"] = new[] { "Completed" },
        ["Completed"] = Array.Empty<string>(),
        ["Cancelled"] = Array.Empty<string>()
    };

    private static readonly Dictionary<string, string> StatusLabels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Pending"] = "Chờ xác nhận",
        ["Confirmed"] = "Đã xác nhận",
        ["PickedUp"] = "Đã nhận đồ giặt",
        ["Processing"] = "Đang xử lý",
        ["Delivering"] = "Đang giao trả đồ",
        ["Completed"] = "Hoàn thành",
        ["Cancelled"] = "Đã hủy"
    };

    public static string GetLabel(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return "Không xác định";

        return StatusLabels.TryGetValue(status, out var label)
            ? label
            : status;
    }

    public static string GetBadgeClass(string? status)
    {
        return (status ?? "").Trim().ToLowerInvariant() switch
        {
            "pending" => "status-pending",
            "confirmed" => "status-confirmed",
            "pickedup" => "status-pickedup",
            "processing" => "status-processing",
            "delivering" => "status-delivering",
            "completed" => "status-completed",
            "cancelled" => "status-cancelled",
            _ => "status-unpaid"
        };
    }

    public static IReadOnlyList<string> GetNextAllowedStatuses(string? currentStatus)
    {
        if (string.IsNullOrWhiteSpace(currentStatus))
            return Array.Empty<string>();

        return AllowedTransitions.TryGetValue(currentStatus.Trim(), out var next)
            ? next
            : Array.Empty<string>();
    }

    public static bool CanTransition(string? currentStatus, string? newStatus)
    {
        if (string.IsNullOrWhiteSpace(currentStatus) || string.IsNullOrWhiteSpace(newStatus))
            return false;

        return GetNextAllowedStatuses(currentStatus)
            .Any(x => string.Equals(x, newStatus.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public static bool TryApplyTransition(
        Order order,
        string newStatus,
        string? cancelReason,
        out string errorMessage)
    {
        var normalizedNew = AllStatuses.FirstOrDefault(
            x => string.Equals(x, newStatus?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (normalizedNew == null)
        {
            errorMessage = "Trạng thái đơn hàng không hợp lệ.";
            return false;
        }

        if (!CanTransition(order.Status, normalizedNew))
        {
            errorMessage = $"Không thể chuyển đơn hàng từ '{GetLabel(order.Status)}' sang '{GetLabel(normalizedNew)}'.";
            return false;
        }

        var now = DateTime.UtcNow;
        order.Status = normalizedNew;
        order.UpdatedAt = now;

        if (normalizedNew == "Completed")
        {
            order.CompletedAt ??= now;
            if (order.ShippingDetail != null)
            {
                order.ShippingDetail.DeliveredAt ??= now;
                order.ShippingDetail.UpdatedAt = now;
            }
        }
        else if (normalizedNew == "PickedUp" && order.ShippingDetail != null)
        {
            order.ShippingDetail.PickedUpAt ??= now;
            order.ShippingDetail.UpdatedAt = now;
        }
        else if (normalizedNew == "Cancelled")
        {
            order.CancelledAt ??= now;
            if (!string.IsNullOrWhiteSpace(cancelReason))
            {
                order.CancelReason = cancelReason.Trim();
            }
        }

        errorMessage = string.Empty;
        return true;
    }

    public static string GetPaymentBadgeClass(string? paymentStatus)
    {
        return (paymentStatus ?? "").Trim().ToLowerInvariant() switch
        {
            "paid" => "status-paid",
            "failed" or "cancelled" => "status-failed",
            _ => "status-unpaid"
        };
    }

    public static string GetLatestPaymentStatus(Order order)
    {
        var paid = order.Payments?.FirstOrDefault(p =>
            string.Equals(p.PaymentStatus, "Paid", StringComparison.OrdinalIgnoreCase));
        if (paid != null)
            return "Paid";

        var latest = order.Payments?
            .OrderByDescending(p => p.UpdatedAt ?? p.CreatedAt)
            .FirstOrDefault();

        return latest?.PaymentStatus ?? "Unpaid";
    }
}
