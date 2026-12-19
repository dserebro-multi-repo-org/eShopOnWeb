using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class ShopFlowTests(BrowserFixture browserFixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Basket_AddItem_ListsItemInBasket()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        await page.GotoAsync(browserFixture.BaseUrl);
        await page.GetByRole(AriaRole.Button, new() { Name = "[ ADD TO BASKET ]" }).First.ClickAsync();
        await page.WaitForURLAsync("**/Basket**");

        await Expect(page).ToHaveTitleAsync("Basket - Microsoft.eShopOnWeb");
        await Expect(page.Locator("input.esh-basket-input")).ToHaveCountAsync(1);
        await Expect(page.Locator(".esh-basket-items").First).ToContainTextAsync("$");
        await browserFixture.RecordAsync(page, "see", "basket");
    }

    [Fact]
    public async Task Catalog_FilterByBrand_ShowsOnlyThatBrand()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        await page.GotoAsync(browserFixture.BaseUrl);
        int all = await page.Locator(".esh-catalog-item").CountAsync();
        await page.Locator("select.esh-catalog-filter").First.SelectOptionAsync(new SelectOptionValue { Label = ".NET" });
        await page.Locator("input.esh-catalog-send").ClickAsync();
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        int filtered = await page.Locator(".esh-catalog-item").CountAsync();
        Assert.InRange(filtered, 1, all - 1);
        await browserFixture.RecordAsync(page, "see", "filtered catalog");
    }

    [Fact]
    public async Task PrivacyPage_Renders()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        IResponse? response = await page.GotoAsync($"{browserFixture.BaseUrl}/Privacy");

        Assert.Equal(200, response?.Status);
        await Expect(page).ToHaveTitleAsync("Privacy Policy - Microsoft.eShopOnWeb");
        await browserFixture.RecordAsync(page, "see", "privacy");
    }
}
