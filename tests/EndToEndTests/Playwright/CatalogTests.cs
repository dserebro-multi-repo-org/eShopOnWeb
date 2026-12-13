using Microsoft.eShopWeb.EndToEndTests.Playwright.Pages;
using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class CatalogTests(BrowserFixture browserFixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task HomePage_ShowsCatalog()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        var catalogPage = new CatalogPage(page);

        await catalogPage.GotoAsync(browserFixture.BaseUrl);
        await browserFixture.RecordStepAsync(page, "open the catalog", "navigate", value: browserFixture.BaseUrl);

        await catalogPage.AssertPageTitleAsync();
        await Expect(catalogPage.AddToBasketButton).ToBeVisibleAsync();
        await browserFixture.RecordStepAsync(page, "see the Add to basket button", "see", target: "[ ADD TO BASKET ]");
    }
}
