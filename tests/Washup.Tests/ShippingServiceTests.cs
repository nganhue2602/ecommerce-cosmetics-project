
using Washup.Web.Services;

namespace Washup.Tests;

public class ShippingServiceTests
{
    private readonly ShippingService _service = new();

    [Theory]
    [InlineData(0, 30000)]
    [InlineData(99999, 30000)]
    [InlineData(100000, 20000)]
    [InlineData(299999, 20000)]
    [InlineData(300000, 0)]
    [InlineData(500000, 0)]
    public void CalculateShippingFee_ReturnsExpectedFee(
        decimal amount, decimal expectedFee)
    {
        var fee = _service.CalculateShippingFee(amount);

        Assert.Equal(expectedFee, fee);
    }

    [Fact]
    public void CalculateShippingFee_RejectsNegativeAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.CalculateShippingFee(-1));
    }

    [Theory]
    [InlineData(50000, 80000)]
    [InlineData(150000, 170000)]
    [InlineData(300000, 300000)]
    public void CalculateTotalAmount_ReturnsServiceAmountPlusShipping(
        decimal amount, decimal expectedTotal)
    {
        var total = _service.CalculateTotalAmount(amount);

        Assert.Equal(expectedTotal, total);
    }

    [Theory]
    [InlineData(299999, false)]
    [InlineData(300000, true)]
    [InlineData(500000, true)]
    public void IsFreeShipping_ReturnsExpectedResult(
        decimal amount, bool expected)
    {
        Assert.Equal(expected, _service.IsFreeShipping(amount));
    }
}
