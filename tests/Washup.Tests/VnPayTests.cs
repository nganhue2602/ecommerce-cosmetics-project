using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Washup.Web.Controllers;
using Washup.Web.Data;
using Washup.Web.Models;
using Washup.Web.Services;

namespace Washup.Tests;

public class VnPayTests : IAsyncLifetime
{
    private const string Secret = "LOCAL_TEST_SECRET_ONLY";
    private const string TmnCode = "TEST0001";

    private readonly SqliteConnection _connection =
        new("Data Source=:memory:");

    private ApplicationDbContext _db = null!;
    private Payment _payment = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

        _db = new ApplicationDbContext(options);

        await _db.Database.MigrateAsync();
        await SeedData.InitializeAsync(_db);

        var customer = await _db.Users.FirstAsync(
            x => x.Email == "customer@washup.test");

        var shop = await _db.Shops.FirstAsync();

        var order = new Order
        {
            UserId = customer.UserId,
            ShopId = shop.ShopId,
            Subtotal = 80000m,
            ShippingFee = 20000m,
            Discount = 0m,
            TotalAmount = 100000m,
            Status = "Pending"
        };

        _db.Orders.Add(order);

        _payment = new Payment
        {
            Order = order,
            PaymentMethod = "VNPay",
            PaymentProvider = "VNPay Sandbox",
            PaymentReference = Guid.NewGuid().ToString("N"),
            PaymentStatus = "Pending",
            Amount = 100000m
        };

        _db.Payments.Add(_payment);
        await _db.SaveChangesAsync();
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    private PaymentController CreateController(
        string responseCode = "00",
        string transactionStatus = "00",
        long amount = 10000000,
        bool validSignature = true,
        string? reference = null)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["VnPay:HashSecret"] = Secret,
                    ["VnPay:TmnCode"] = TmnCode,
                    ["VnPay:Enabled"] = "true"
                })
            .Build();

        var data = new SortedDictionary<string, string>(
            StringComparer.Ordinal)
        {
            ["vnp_TmnCode"] = TmnCode,
            ["vnp_TxnRef"] =
                reference ?? _payment.PaymentReference!,
            ["vnp_Amount"] =
                amount.ToString(CultureInfo.InvariantCulture),
            ["vnp_ResponseCode"] = responseCode,
            ["vnp_TransactionStatus"] = transactionStatus,
            ["vnp_TransactionNo"] = "12345678"
        };

        var query = string.Join("&", data.Select(x =>
            WebUtility.UrlEncode(x.Key) + "=" +
            WebUtility.UrlEncode(x.Value)));

        using var hmac = new HMACSHA512(
            Encoding.UTF8.GetBytes(Secret));

        var hash = Convert.ToHexString(
            hmac.ComputeHash(
                Encoding.UTF8.GetBytes(query)))
            .ToLowerInvariant();

        var context = new DefaultHttpContext();

        context.Request.QueryString = new QueryString(
            "?" + query + "&vnp_SecureHash=" +
            (validSignature ? hash : "invalid"));

        return new PaymentController(config, _db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = context
            }
        };
    }

    private static string GetCode(IActionResult result)
    {
        var json = Assert.IsType<JsonResult>(result);

        return json.Value!
            .GetType()
            .GetProperty("RspCode")!
            .GetValue(json.Value)!
            .ToString()!;
    }

    private async Task<string> ReadStatus()
    {
        return await _db.Payments
            .AsNoTracking()
            .Where(x => x.PaymentId == _payment.PaymentId)
            .Select(x => x.PaymentStatus)
            .SingleAsync();
    }

    [Fact]
    public async Task Ipn_RejectsInvalidSignature()
    {
        var result = await CreateController(
            validSignature: false).Ipn();

        Assert.Equal("97", GetCode(result));
        Assert.Equal("Pending", await ReadStatus());
    }

    [Fact]
    public async Task Ipn_RejectsUnknownReference()
    {
        var result = await CreateController(
            reference: "UNKNOWN").Ipn();

        Assert.Equal("01", GetCode(result));
        Assert.Equal("Pending", await ReadStatus());
    }

    [Fact]
    public async Task Ipn_RejectsIncorrectAmount()
    {
        var result = await CreateController(
            amount: 100).Ipn();

        Assert.Equal("04", GetCode(result));
        Assert.Equal("Pending", await ReadStatus());
    }

    [Fact]
    public async Task Ipn_RecordsSuccessfulPayment()
    {
        var result = await CreateController().Ipn();

        Assert.Equal("00", GetCode(result));
        Assert.Equal("Paid", await ReadStatus());

        var saved = await _db.Payments
            .AsNoTracking()
            .SingleAsync(x =>
                x.PaymentId == _payment.PaymentId);

        Assert.Equal("12345678", saved.TransactionId);
        Assert.NotNull(saved.PaidAt);
    }

    [Fact]
    public async Task Ipn_RecordsFailedPayment()
    {
        var result = await CreateController(
            responseCode: "51",
            transactionStatus: "02").Ipn();

        Assert.Equal("00", GetCode(result));
        Assert.Equal("Failed", await ReadStatus());
    }

    [Fact]
    public async Task Ipn_RecordsCancelledPayment()
    {
        var result = await CreateController(
            responseCode: "24",
            transactionStatus: "02").Ipn();

        Assert.Equal("00", GetCode(result));
        Assert.Equal("Cancelled", await ReadStatus());
    }

    [Fact]
    public async Task Ipn_RejectsDuplicateConfirmation()
    {
        var first = await CreateController().Ipn();
        var second = await CreateController().Ipn();

        Assert.Equal("00", GetCode(first));
        Assert.Equal("02", GetCode(second));
        Assert.Equal("Paid", await ReadStatus());
    }

    [Fact]
    public async Task Ipn_DoesNotOverwritePaidPayment()
    {
        await CreateController().Ipn();

        var result = await CreateController(
            responseCode: "24",
            transactionStatus: "02").Ipn();

        Assert.Equal("02", GetCode(result));
        Assert.Equal("Paid", await ReadStatus());
    }

    [Fact]
    public async Task Callback_DoesNotConfirmPendingPayment()
    {
        var result = await CreateController().Callback();

        var view = Assert.IsType<ViewResult>(result);

        Assert.Equal("Failure", view.ViewName);
        Assert.Equal("Pending", await ReadStatus());
    }

    [Fact]
    public async Task Callback_DisplaysConfirmedPayment()
    {
        await CreateController().Ipn();

        var result = await CreateController().Callback();

        var view = Assert.IsType<ViewResult>(result);

        Assert.Equal("Success", view.ViewName);
        Assert.Equal("Paid", await ReadStatus());
    }
}
