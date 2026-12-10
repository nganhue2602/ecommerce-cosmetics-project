using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;

namespace Washup.Web.Services;

public record VoucherQuote(int? VoucherId, decimal ShippingFee, decimal Discount, decimal TotalAmount, string? Error);

public class VoucherService(ApplicationDbContext db)
{
    public const string Percentage = "Percentage";
    public const string FixedAmount = "FixedAmount";
    public const string FreeShipping = "FreeShipping";
    public const int CodeMaxLength = 50;

    public async Task<VoucherQuote> QuoteAsync(
        string? code, decimal subtotal, decimal shippingFee, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotal);
        ArgumentOutOfRangeException.ThrowIfNegative(shippingFee);

        if (string.IsNullOrWhiteSpace(code))
            return new(null, shippingFee, 0, subtotal + shippingFee, null);

        VoucherQuote Invalid(string error) => new(null, shippingFee, 0, subtotal + shippingFee, error);

        var normalized = code.Trim().ToUpperInvariant();
        var voucher = await db.Vouchers.AsNoTracking().Include(x => x.Promotion)
            .SingleOrDefaultAsync(x => x.Code == normalized, cancellationToken);

        if (voucher is null)
            return Invalid("Mã voucher không tồn tại.");

        var today = DateTime.UtcNow.AddHours(7).Date;
        if (!voucher.IsActive || voucher.Promotion is { IsActive: false })
            return Invalid("Voucher đang ngừng kích hoạt.");
        if (today < voucher.StartDate.Date || today > voucher.EndDate.Date ||
            voucher.Promotion is { } promotion &&
            (today < promotion.StartDate.Date || today > promotion.EndDate.Date))
            return Invalid("Voucher chưa đến ngày áp dụng hoặc đã hết hạn.");
        if (voucher.UsedCount >= voucher.UsageLimit)
            return Invalid("Voucher đã hết lượt sử dụng.");
        if (subtotal < voucher.MinOrderAmount)
            return Invalid($"Đơn chưa đạt tối thiểu {voucher.MinOrderAmount:N0} đ tiền dịch vụ.");

        if (voucher.DiscountType == VoucherService.FreeShipping)
            return new(voucher.VoucherId, 0, 0, subtotal, null);

        var discount = voucher.DiscountType switch
        {
            VoucherService.Percentage => subtotal * voucher.DiscountValue / 100m,
            VoucherService.FixedAmount => voucher.DiscountValue,
            _ => 0m
        };
        discount = Math.Clamp(discount, 0, Math.Min(subtotal, voucher.MaxDiscountAmount ?? subtotal));
        return new(voucher.VoucherId, shippingFee, discount, subtotal + shippingFee - discount, null);
    }

    // Call before saving a new tracked Order. Checkout owns the transaction and commits
    // only after saving the order and its items with these server-calculated amounts.
    public async Task<VoucherQuote> ApplyToNewOrderAsync(
        Order order, string? code, decimal subtotal, decimal shippingFee,
        CancellationToken cancellationToken = default)
    {
        if (db.Database.CurrentTransaction is null || db.Entry(order).State != EntityState.Added)
            throw new InvalidOperationException("Checkout must add the order and open a database transaction.");

        if (order.VoucherId.HasValue)
            throw new InvalidOperationException("This order already has a voucher.");

        var quote = await QuoteAsync(code, subtotal, shippingFee, cancellationToken);
        if (quote.Error is not null)
            return quote;

        if (quote.VoucherId is int id)
        {
            var changed = await db.Vouchers.Where(x => x.VoucherId == id && x.UsedCount < x.UsageLimit)
                .ExecuteUpdateAsync(x => x.SetProperty(v => v.UsedCount, v => v.UsedCount + 1), cancellationToken);
            if (changed == 0)
                return new(null, shippingFee, 0, subtotal + shippingFee, "Voucher đã hết lượt sử dụng.");
        }

        order.Subtotal = subtotal;
        order.VoucherId = quote.VoucherId;
        order.Discount = quote.Discount;
        order.ShippingFee = quote.ShippingFee;
        order.TotalAmount = quote.TotalAmount;
        return quote;
    }
}
