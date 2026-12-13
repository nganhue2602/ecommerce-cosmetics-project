using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;

namespace Washup.Tests;

public class VoucherTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private ApplicationDbContext _db = null!;
    private VoucherService _service = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_connection).Options;
        _db = new ApplicationDbContext(options);
        await _db.Database.MigrateAsync();
        await SeedData.InitializeAsync(_db);
        _service = new VoucherService(_db);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Theory]
    [InlineData(" giam10 ", 600000, 0, 50000, 550000)]
    [InlineData("GIAM20K", 150000, 20000, 20000, 150000)]
    [InlineData("FREESHIP", 200000, 20000, 0, 200000)]
    [InlineData("FREESHIP", 300000, 0, 0, 300000)]
    [InlineData("GIAM10", 150000, 20000, 15000, 155000)]
    public async Task QuotesValidVouchersWithoutRecordingUsage(
        string code, int subtotal, int shipping, int discount, int total)
    {
        var quote = await _service.QuoteAsync(code, subtotal, shipping);
        Assert.Null(quote.Error);
        Assert.NotNull(quote.VoucherId);
        Assert.Equal(discount, quote.Discount);
        Assert.Equal(total, quote.TotalAmount);
        Assert.Equal(total + discount - subtotal, quote.ShippingFee);
        Assert.Equal(0, await _db.Vouchers.Where(x => x.VoucherId == quote.VoucherId).Select(x => x.UsedCount).SingleAsync());
    }

    [Theory]
    [InlineData("BOGUS", 200000, "không tồn tại")]
    [InlineData("GIAM20K", 149999, "chưa đạt")]
    [InlineData("FREESHIP", 199999, "chưa đạt")]
    public async Task InvalidQuoteDoesNotChangeAmounts(string code, int subtotal, string error)
    {
        var quote = await _service.QuoteAsync(code, subtotal, 20000);
        Assert.Contains(error, quote.Error);
        Assert.Null(quote.VoucherId);
        Assert.Equal(subtotal + 20000, quote.TotalAmount);
    }

    [Theory]
    [InlineData("expired", "hết hạn")]
    [InlineData("not yet", "chưa đến ngày")]
    [InlineData("inactive", "ngừng kích hoạt")]
    [InlineData("promotion inactive", "ngừng kích hoạt")]
    [InlineData("used up", "hết lượt")]
    public async Task RejectsIneligibleVoucher(string situation, string error)
    {
        var voucher = await _db.Vouchers.Include(x => x.Promotion).SingleAsync(x => x.Code == "GIAM10");
        switch (situation)
        {
            case "expired": voucher.EndDate = DateTime.UtcNow.AddDays(-2); break;
            case "not yet": voucher.StartDate = DateTime.UtcNow.AddDays(2); break;
            case "inactive": voucher.IsActive = false; break;
            case "promotion inactive": voucher.Promotion!.IsActive = false; break;
            case "used up": voucher.UsedCount = voucher.UsageLimit; break;
        }
        await _db.SaveChangesAsync();
        Assert.Contains(error, (await _service.QuoteAsync("GIAM10", 200000, 20000)).Error);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UsageAndOrderCommitOrRollBackTogether(bool commit)
    {
        var userId = await _db.Users.Select(x => x.UserId).FirstAsync();
        var shopId = await _db.Shops.Select(x => x.ShopId).FirstAsync();
        var order = new Order { UserId = userId, ShopId = shopId };
        await using (var transaction = await _db.Database.BeginTransactionAsync())
        {
            _db.Orders.Add(order);
            var quote = await _service.ApplyToNewOrderAsync(order, "FREESHIP", 250000, 20000);
            Assert.Null(quote.Error);
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.ApplyToNewOrderAsync(order, "FREESHIP", 250000, 20000));
            await _db.SaveChangesAsync();
            if (commit)
                await transaction.CommitAsync();
            else
                await transaction.RollbackAsync();
        }

        _db.ChangeTracker.Clear();
        Assert.Equal(commit ? 1 : 0, await _db.Vouchers.Where(x => x.Code == "FREESHIP").Select(x => x.UsedCount).SingleAsync());
        var stored = await _db.Orders.FindAsync(order.OrderId);
        if (commit)
        {
            Assert.NotNull(stored);
            Assert.Equal(250000m, stored.TotalAmount);
            Assert.Equal(250000m, stored.Subtotal);
            Assert.Equal(0m, stored.Discount);
            Assert.Equal(0m, stored.ShippingFee);
            Assert.NotNull(stored.VoucherId);
        }
        else
        {
            Assert.Null(stored);
        }
    }
}
