using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Xunit;
using static Microsoft.Playwright.Assertions;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

// Storefront behavior as a user sees it, against the app verdict runs (VERDICT_APP_URL).
// Elements are found by role, label and visible text so the tests also run on the original app.
public sealed class FrontEndTests(VerdictAppFixture app) : IClassFixture<VerdictAppFixture>
{
    private const string Prefix = "Microsoft.eShopWeb.EndToEndTests.Playwright.FrontEndTests#";

    private ILocator AddToBasket(IPage page) =>
        page.GetByRole(AriaRole.Button, new() { Name = "[ ADD TO BASKET ]" });

    [Fact]
    public async Task Catalog_ListsProductsWithAddToBasket()
    {
        await using var s = await app.NewSessionAsync(Prefix + nameof(Catalog_ListsProductsWithAddToBasket));
        IPage page = s.Page;
        await page.GotoAsync($"{app.BaseUrl}/");
        await Expect(page).ToHaveTitleAsync("Catalog - Microsoft.eShopOnWeb");
        await Expect(AddToBasket(page).First).ToBeVisibleAsync();
        Assert.True(await AddToBasket(page).CountAsync() > 1);
        await Expect(page.Locator("body")).ToContainTextAsync("Visual Studio");
        await s.SeeAsync("see", "catalog with products");
    }

    [Fact]
    public async Task Basket_AddItem_ListsItemWithTotal()
    {
        await using var s = await app.NewSessionAsync(Prefix + nameof(Basket_AddItem_ListsItemWithTotal));
        IPage page = s.Page;
        await page.GotoAsync($"{app.BaseUrl}/");
        await AddToBasket(page).First.ClickAsync();
        await Expect(page).ToHaveURLAsync(new Regex("/Basket"));
        await Expect(page).ToHaveTitleAsync(new Regex("^Basket"));
        await Expect(page.GetByText("Total", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(page.GetByRole(AriaRole.Button, new() { Name = "[ Update ]" })).ToBeVisibleAsync();
        await Expect(page.GetByRole(AriaRole.Link, new() { Name = "[ Checkout ]" })).ToBeVisibleAsync();
        await Expect(page.Locator("input[type=number]")).ToHaveValueAsync("1");
        await s.SeeAsync("see", "basket with one item");
    }

    [Fact]
    public async Task Basket_UpdateQuantity_RecomputesTotal()
    {
        await using var s = await app.NewSessionAsync(Prefix + nameof(Basket_UpdateQuantity_RecomputesTotal));
        IPage page = s.Page;
        await page.GotoAsync($"{app.BaseUrl}/");
        await AddToBasket(page).First.ClickAsync();
        await Expect(page).ToHaveURLAsync(new Regex("/Basket"));
        ILocator quantity = page.Locator("input[type=number]");
        await quantity.FillAsync("3");
        await s.SeeAsync("fill", "quantity", "3");
        await page.GetByRole(AriaRole.Button, new() { Name = "[ Update ]" }).ClickAsync();
        await Expect(page.Locator("input[type=number]")).ToHaveValueAsync("3");
        // unit price, cost and total all show "$ x.xx"; cost and total are equal for one line and 3x the unit price
        var amounts = await page.GetByText(new Regex(@"^\$ \d+\.\d{2}$")).AllInnerTextsAsync();
        decimal unit = decimal.Parse(amounts[0].Substring(2));
        Assert.Equal(unit * 3, decimal.Parse(amounts[1].Substring(2)));
        Assert.Equal(unit * 3, decimal.Parse(amounts[2].Substring(2)));
        await s.SeeAsync("see", "updated basket");
    }

    [Fact]
    public async Task Login_DemoUser_SignsIn()
    {
        await using var s = await app.NewSessionAsync(Prefix + nameof(Login_DemoUser_SignsIn));
        IPage page = s.Page;
        await page.GotoAsync($"{app.BaseUrl}/Identity/Account/Login");
        await page.GetByLabel("Email").FillAsync("demouser@eshop.test");
        await page.GetByLabel("Password").FillAsync("Pass@word1");
        await s.SeeAsync("fill", "login form");
        await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await Expect(page.GetByText("demouser@eshop.test").First).ToBeVisibleAsync();
        await Expect(page.GetByRole(AriaRole.Link, new() { Name = "Login" })).ToHaveCountAsync(0);
        await s.SeeAsync("see", "signed in");
    }

    [Fact]
    public async Task Login_WrongPassword_ShowsError()
    {
        await using var s = await app.NewSessionAsync(Prefix + nameof(Login_WrongPassword_ShowsError));
        IPage page = s.Page;
        await page.GotoAsync($"{app.BaseUrl}/Identity/Account/Login");
        await page.GetByLabel("Email").FillAsync("demouser@eshop.test");
        await page.GetByLabel("Password").FillAsync("not-the-password");
        await page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await Expect(page.GetByText("Invalid login attempt.")).ToBeVisibleAsync();
        await s.SeeAsync("see", "login error");
    }

    [Fact]
    public async Task Layout_ServesBootstrap53WithWorkingJavaScript()
    {
        await using var s = await app.NewSessionAsync(Prefix + nameof(Layout_ServesBootstrap53WithWorkingJavaScript));
        IPage page = s.Page;
        var failed = new List<string>();
        page.Response += (_, r) => { if (r.Status >= 400) failed.Add($"{r.Status} {r.Url}"); };
        await page.GotoAsync($"{app.BaseUrl}/", new() { WaitUntil = WaitUntilState.NetworkIdle });
        string version = await page.EvaluateAsync<string>("() => window.bootstrap ? bootstrap.Tooltip.VERSION : ''");
        Assert.StartsWith("5.3.", version);
        Assert.Empty(failed);
        await s.SeeAsync("see", "home page assets loaded", version);
    }
}
