using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class PromoCodeTests(BrowserFixture browserFixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Basket_ApplyValidPromoCode_ShowsDiscountedTotal()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        await page.GotoAsync($"{browserFixture.BaseUrl}/");
        await browserFixture.RecordStepAsync(page, "open the catalog", "navigate", value: browserFixture.BaseUrl);

        ILocator mug = page.Locator("form").Filter(new() { Has = page.GetByText(".NET Black & White Mug", new() { Exact = true }) });
        await mug.GetByRole(AriaRole.Button, new() { Name = "[ ADD TO BASKET ]" }).ClickAsync();
        await Expect(page.GetByTestId("basket-total")).ToHaveTextAsync("$ 8.50");
        await browserFixture.RecordStepAsync(page, "add the mug to the basket", "click", target: "[ ADD TO BASKET ]");

        await page.GetByLabel("Promo code").FillAsync("SAVE10");
        await browserFixture.RecordStepAsync(page, "type the promo code", "fill", target: "Promo code", value: "SAVE10");
        await page.GetByRole(AriaRole.Button, new() { Name = "[ Apply ]" }).ClickAsync();

        await Expect(page.GetByTestId("basket-total")).ToHaveTextAsync("$ 7.65");
        await browserFixture.RecordStepAsync(page, "see the discounted total", "see", target: "Total", value: "$ 7.65");
    }
}
