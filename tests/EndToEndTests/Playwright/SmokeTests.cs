using Microsoft.Playwright;
using Xunit;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class SmokeTests(BrowserFixture browserFixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task HomePage_ShowsExpectedProductData()
    {
        await using IBrowserContext context = await browserFixture.NewContextAsync();
        IPage page = await context.NewPageAsync();

        await page.GotoAsync($"{browserFixture.BaseUrl}/");
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await browserFixture.RecordStepAsync(page, "open the home page", "navigate", value: browserFixture.BaseUrl);

        string pageText = await page.InnerTextAsync("body");
        Assert.Contains("SQL Server", pageText);
        Assert.Contains("Visual Studio", pageText);
    }
}
