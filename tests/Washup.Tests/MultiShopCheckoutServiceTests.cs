
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;
using Washup.Web.ViewModels;

namespace Washup.Tests;

public class MultiShopCheckoutServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private ApplicationDbContext _db = null!;
    private MultiShopCheckoutService _service = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new ApplicationDbContext(options);
        await _db.Database.MigrateAsync();
        await SeedData.InitializeAsync(_db);

        _service = new MultiShopCheckoutService(new VoucherService(_db));
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task QuoteAsync_SplitsCartByShopAndCalculatesShippingSeparately()
    {
        var cart = new CartViewModel
        {
            Items =
            [
                new CartItemViewModel
                {
                    ServiceId = 1,
                    ShopId = 1,
                    ShopName = "Shop A",
                    UnitPrice = 50000,
                    Quantity = 1
                },
                new CartItemViewModel
                {
                    ServiceId = 2,
                    ShopId = 1,
                    ShopName = "Shop A",
                    UnitPrice = 60000,
                    Quantity = 1
                },
                new CartItemViewModel
                {
                    ServiceId = 3,
                    ShopId = 2,
                    ShopName = "Shop B",
                    UnitPrice = 300000,
                    Quantity = 1
                }
            ]
        };

        var result = await _service.QuoteAsync(cart, null);

        Assert.Equal(2, result.Count);

        var shopA = result.Single(x => x.ShopId == 1);
        Assert.Equal(110000m, shopA.Subtotal);
        Assert.Equal(20000m, shopA.ShippingFee);
        Assert.Equal(130000m, shopA.TotalAmount);

        var shopB = result.Single(x => x.ShopId == 2);
        Assert.Equal(300000m, shopB.Subtotal);
        Assert.Equal(0m, shopB.ShippingFee);
        Assert.Equal(300000m, shopB.TotalAmount);
    }

    [Fact]
    public async Task QuoteAsync_AppliesVoucherIndependentlyToEachShop()
    {
        var cart = new CartViewModel
        {
            Items =
            [
                new CartItemViewModel
                {
                    ServiceId = 1,
                    ShopId = 1,
                    ShopName = "Shop A",
                    UnitPrice = 200000,
                    Quantity = 1
                },
                new CartItemViewModel
                {
                    ServiceId = 2,
                    ShopId = 2,
                    ShopName = "Shop B",
                    UnitPrice = 200000,
                    Quantity = 1
                }
            ]
        };

        var result = await _service.QuoteAsync(cart, "FREESHIP");

        Assert.Equal(2, result.Count);

        Assert.All(result, shop =>
        {
            Assert.Equal(200000m, shop.Subtotal);
            Assert.Equal(0m, shop.ShippingFee);
            Assert.Equal(200000m, shop.TotalAmount);
            Assert.True(shop.VoucherApplied);
        });
    }
}
