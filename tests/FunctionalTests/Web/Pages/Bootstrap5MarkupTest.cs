using System.Text.RegularExpressions;
using Xunit;

namespace Microsoft.eShopWeb.FunctionalTests.Web.Pages;

[Collection(WebTestCollection.Name)]
public class Bootstrap5MarkupTest(TestApplication factory)
{
    public HttpClient Client { get; } = factory.CreateClient();

    private async Task<string> GetStringAsync(string url)
    {
        var response = await Client.GetAsync(url, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task HomePageLoadsBootstrap5StylesheetAndBundleScript()
    {
        var page = await GetStringAsync("/");

        Assert.Contains("/lib/bootstrap/dist/css/bootstrap.css", page);
        Assert.Contains("/lib/bootstrap/dist/js/bootstrap.bundle.js", page);
        Assert.Contains("/lib/jquery/dist/jquery.js", page);
    }

    [Fact]
    public async Task ServesBootstrap5StylesheetAndBundleFromLocalLibrary()
    {
        var css = await GetStringAsync("/lib/bootstrap/dist/css/bootstrap.css");
        var js = await GetStringAsync("/lib/bootstrap/dist/js/bootstrap.bundle.js");

        Assert.Matches(@"Bootstrap\s+v5\.3\.\d+", css);
        Assert.Matches(@"Bootstrap\s+v5\.3\.\d+", js);
    }

    [Fact]
    public async Task ServesJQuery3_7FromLocalLibrary()
    {
        var js = await GetStringAsync("/lib/jquery/dist/jquery.js");

        Assert.Matches(@"jQuery JavaScript Library v3\.7\.\d+", js);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/identity/account/login")]
    public async Task PageHasNoBootstrap3Markup(string url)
    {
        var page = await GetStringAsync(url);

        Assert.DoesNotMatch(@"glyphicon", page);
        Assert.DoesNotMatch(@"data-toggle=", page);
        Assert.DoesNotMatch(@"\bbtn-default\b", page);
        Assert.DoesNotMatch(@"\bsr-only\b", page);
    }

    [Fact]
    public async Task HomePageDoesNotReferenceRemovedBundleOrSignalr()
    {
        var page = await GetStringAsync("/");

        Assert.DoesNotMatch(@"signalr", page);
    }
}
