using System.Text.RegularExpressions;
using Xunit;
using static Microsoft.eShopWeb.FunctionalTests.Web.WebPageHelpers;

namespace Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket;

[Collection(WebTestCollection.Name)]
public class PromoCodeTest(TestApplication factory)
{
    // Each test gets its own client, so its own anonymous basket and promo code cookies.
    private readonly HttpClient _client = factory.CreateClient(allowAutoRedirect: true);

    [Fact]
    public async Task ApplyPromoTakesTenPercentOffGivenSave10()
    {
        var ct = TestContext.Current.CancellationToken;
        var basketPage = await AddItemToBasketAsync(_client);

        var response = await ApplyPromoCodeAsync(basketPage, "SAVE10");

        var page = await response.Content.ReadAsStringAsync(ct);
        var total = GetAmount(page, "basket-total");
        VerdictEvidence.Record("check", new { what = "the basket total after SAVE10", expected = "7.65", actual = total, ok = total == "7.65" });
        Assert.Equal(MugUnitPrice.ToString("N2"), GetAmount(page, "basket-subtotal"));
        Assert.Contains("Promo SAVE10 (10% off)", page);
        Assert.Equal("0.85", GetAmount(page, "basket-promo-discount"));
        Assert.Equal("7.65", total);
        Assert.Equal("7.65", GetAmount(await _client.GetStringAsync("/basket", ct), "basket-total"));
    }

    [Fact]
    public async Task PlacedOrderIsChargedDiscountedTotalGivenSave10()
    {
        var ct = TestContext.Current.CancellationToken;
        await LoginAsync(_client, await CreateUserAsync(factory));
        await ApplyPromoCodeAsync(await AddItemToBasketAsync(_client), "SAVE10");
        var checkoutPage = await _client.GetStringAsync("/basket/checkout", ct);
        Assert.Equal("7.65", GetAmount(checkoutPage, "checkout-total"));

        var checkoutResponse = await PostFormAsync(_client, "/basket/checkout", checkoutPage,
            new("Items[0].Id", GetId(checkoutPage)),
            new("Items[0].Quantity", "1"));
        Assert.Contains("Thanks for your Order!", await checkoutResponse.Content.ReadAsStringAsync(ct));

        // A new user, so the only order listed is the one just placed.
        var orderTotal = GetOnlyOrderTotal(await _client.GetStringAsync("/order/my-orders", ct));
        VerdictEvidence.Record("check", new { what = "the order's total after paying $ 7.65 at checkout", expected = "7.65", actual = orderTotal, ok = orderTotal == "7.65" });
        Assert.Equal("7.65", orderTotal);
    }

    [Fact]
    public async Task ApplyPromoShowsExpiredMessageGivenExpiredCode()
    {
        var basketPage = await AddItemToBasketAsync(_client);

        var response = await ApplyPromoCodeAsync(basketPage, "EXPIRED20");

        var page = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        VerdictEvidence.Record("check", new { what = "the expired code's message", expected = "This promo code has expired.", ok = page.Contains("This promo code has expired.") });
        Assert.Contains("This promo code has expired.", page);
        Assert.DoesNotContain("Promo EXPIRED20", page);
        Assert.Equal(MugUnitPrice.ToString("N2"), GetAmount(page, "basket-total"));
    }

    [Fact]
    public async Task ApplyPromoShowsErrorGivenUnknownCode()
    {
        var basketPage = await AddItemToBasketAsync(_client);

        var response = await ApplyPromoCodeAsync(basketPage, "NOSUCHCODE");

        var page = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        VerdictEvidence.Record("check", new { what = "the unknown code's message", expected = "Unknown promo code.", ok = page.Contains("Unknown promo code.") });
        Assert.Contains("Unknown promo code.", page);
        Assert.Equal(MugUnitPrice.ToString("N2"), GetAmount(page, "basket-total"));
    }

    private Task<HttpResponseMessage> ApplyPromoCodeAsync(string basketPage, string promoCode) =>
        PostFormAsync(_client, "/basket/applypromo", basketPage, KeyValuePair.Create("promoCode", promoCode));

    /// <summary>The dollar amount in the element with <paramref name="testId"/>, or "" when there is none.</summary>
    private static string GetAmount(string page, string testId) =>
        Regex.Match(page, $@"data-testid=""{testId}"">(?:- )?\$ ([\d,.]+)<").Groups[1].Value;

    private static string GetOnlyOrderTotal(string myOrdersPage) =>
        Assert.Single(Regex.Matches(myOrdersPage, @"<section class=""esh-orders-item col-xs-2"">\$ ([\d,.]+)</section>")).Groups[1].Value;
}
