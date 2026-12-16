using Microsoft.eShopWeb.Web;
using Microsoft.eShopWeb.Web.Pages.Basket;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Web.Pages.Basket;

public class BasketViewModelTotals
{
    private static BasketViewModel TwoMugs(decimal discount) => new()
    {
        Discount = discount,
        Items = [new BasketItemViewModel { UnitPrice = 8.50m, Quantity = 2 }],
    };

    [Fact]
    public void TotalEqualsSubtotalGivenNoDiscount()
    {
        var basket = TwoMugs(discount: 0);

        Assert.Equal(17.00m, basket.Subtotal());
        Assert.Equal(17.00m, basket.Total());
    }

    [Fact]
    public void TotalTakesDiscountOffGivenTenPercent()
    {
        var basket = TwoMugs(discount: 0.10m);

        Assert.Equal(15.30m, basket.Total());
        Assert.Equal(1.70m, basket.PromoDiscount());
    }

    [Theory]
    [InlineData("SAVE10", null)]
    [InlineData(" save10 ", null)]
    [InlineData("EXPIRED20", PromoCodes.ExpiredMessage)]
    [InlineData("NOSUCHCODE", PromoCodes.UnknownMessage)]
    [InlineData("", PromoCodes.UnknownMessage)]
    public void ValidateExplainsWhyACodeIsRejected(string code, string? expected) =>
        Assert.Equal(expected, PromoCodes.Validate(code));
}
