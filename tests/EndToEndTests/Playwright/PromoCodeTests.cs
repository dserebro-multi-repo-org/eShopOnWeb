using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class PromoCodeTests(BrowserFixture browserFixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Checkout_WithValidPromoCode_ChargesDiscountedTotal()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        await page.GotoAsync($"{browserFixture.BaseUrl}/");
        ILocator mug = page.Locator("form").Filter(new() { Has = page.GetByText(".NET Black & White Mug", new() { Exact = true }) });
        await mug.GetByRole(AriaRole.Button, new() { Name = "[ ADD TO BASKET ]" }).ClickAsync();
        await Expect(page.GetByTestId("basket-total")).ToHaveTextAsync("$ 8.50");
        await browserFixture.RecordStepAsync(page, "add the mug to the basket", "click", target: "[ ADD TO BASKET ]");

        await page.GetByLabel("Promo code").FillAsync("SAVE10");
        await page.GetByRole(AriaRole.Button, new() { Name = "[ Apply ]" }).ClickAsync();
        await Expect(page.GetByTestId("basket-total")).ToHaveTextAsync("$ 7.65");
        await browserFixture.RecordStepAsync(page, "apply SAVE10", "fill", target: "Promo code", value: "SAVE10");

        await page.GetByText("[ Checkout ]").ClickAsync();
        await page.GetByLabel("Email").FillAsync("demouser@eshop.test");
        await page.GetByLabel("Password").FillAsync("Pass@word1");
        await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await Expect(page.GetByTestId("checkout-total")).ToHaveTextAsync("$ 7.65");
        await browserFixture.RecordStepAsync(page, "review the order at checkout", "see", target: "Total", value: "$ 7.65");

        await page.GetByRole(AriaRole.Button, new() { Name = "[ Pay Now ]" }).ClickAsync();
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Thanks for your Order!" })).ToBeVisibleAsync();
        await browserFixture.RecordStepAsync(page, "pay", "click", target: "[ Pay Now ]");

        await page.GotoAsync($"{browserFixture.BaseUrl}/order/my-orders");
        // No other e2e test places an order, and each run starts with an empty in-memory database.
        ILocator order = page.Locator("article.esh-orders-items");
        await Expect(order).ToHaveCountAsync(1);
        await browserFixture.RecordStepAsync(page, "open My Orders", "navigate", value: $"{browserFixture.BaseUrl}/order/my-orders");
        await Expect(order).ToContainTextAsync("$ 7.65");
    }
}
