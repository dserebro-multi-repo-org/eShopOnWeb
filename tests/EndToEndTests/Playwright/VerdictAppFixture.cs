using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Xunit;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

/// <summary>
/// Browser fixture for tests that drive an already running Web app (VERDICT_APP_URL),
/// so the same tests can run against the target and the original app.
/// Records screenshots, video and an evidence timeline under VERDICT_ARTIFACTS when it is set.
/// </summary>
public sealed class VerdictAppFixture : IAsyncLifetime
{
    private IPlaywright? _playwright;

    public IBrowser Browser { get; private set; } = default!;
    public string BaseUrl { get; private set; } = string.Empty;

    public async ValueTask InitializeAsync()
    {
        BaseUrl = (Environment.GetEnvironmentVariable("VERDICT_APP_URL")
            ?? throw new InvalidOperationException("VERDICT_APP_URL is not set; run these tests through verdict.")).TrimEnd('/');
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
    }

    public async ValueTask DisposeAsync()
    {
        if (Browser is not null)
        {
            await Browser.DisposeAsync();
        }
        _playwright?.Dispose();
    }

    public async Task<VerdictSession> NewSessionAsync(string testId)
    {
        string? folder = EvidenceFolder(testId);
        var options = new BrowserNewContextOptions { IgnoreHTTPSErrors = true };
        if (folder is not null)
        {
            options.RecordVideoDir = folder;
        }
        IBrowserContext context = await Browser.NewContextAsync(options);
        IPage page = await context.NewPageAsync();
        return new VerdictSession(context, page, folder);
    }

    private static string? EvidenceFolder(string testId)
    {
        string? root = Environment.GetEnvironmentVariable("VERDICT_ARTIFACTS");
        if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VERDICT_EVIDENCE")))
        {
            return null;
        }
        string folder = Path.Combine(root, Regex.Replace(testId, "[^A-Za-z0-9_.@-]", "_"));
        Directory.CreateDirectory(folder);
        return folder;
    }
}

public sealed class VerdictSession(IBrowserContext context, IPage page, string? folder) : IAsyncDisposable
{
    private int _shots;

    public IPage Page => page;

    /// <summary>Appends a `ui` observation, with a screenshot, to the test's evidence timeline.</summary>
    public async Task SeeAsync(string action, string? target = null, string? value = null)
    {
        if (folder is null)
        {
            return;
        }
        string shot = $"step-{++_shots}.png";
        await page.ScreenshotAsync(new PageScreenshotOptions { Path = Path.Combine(folder, shot) });
        var line = new
        {
            v = 1,
            kind = "ui",
            data = new { action, target, value, url = page.Url },
            files = new[] { shot }
        };
        await File.AppendAllTextAsync(Path.Combine(folder, "evidence.jsonl"), JsonSerializer.Serialize(line) + "\n");
    }

    public async ValueTask DisposeAsync() => await context.CloseAsync();
}
