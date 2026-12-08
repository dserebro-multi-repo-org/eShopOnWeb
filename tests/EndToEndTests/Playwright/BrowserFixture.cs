using System.Net.Http;
using Microsoft.Playwright;
using Xunit;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class BrowserFixture : IAsyncLifetime
{
    private readonly HttpClient _httpClient;
    private string _solutionRoot = string.Empty;
    private IPlaywright? _playwright;

    public IBrowser Browser { get; private set; } = default!;
    public string BaseUrl { get; private set; } = string.Empty;
    public string ArtifactsRootPath { get; private set; } = string.Empty;

    public BrowserFixture()
    {
        _httpClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        })
        {
            Timeout = TimeSpan.FromSeconds(1)
        };
    }

    public async ValueTask InitializeAsync()
    {
        _solutionRoot = FindSolutionRoot();
        ArtifactsRootPath = Path.Combine(_solutionRoot, "TestResults", "PlaywrightArtifacts");
        Directory.CreateDirectory(ArtifactsRootPath);

        // The lifecycle starts the app and exports WEB_BASE_URL; the tests only consume it.
        BaseUrl = ReadBaseUrl();
        await WaitForServerAsync(BaseUrl, TimeSpan.FromSeconds(30));

        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
    }

    public async Task<(IBrowserContext Context, string OutputDirectory)> CreateDebugContextAsync(string testName)
    {
        string testDirectory = Path.Combine(
            ArtifactsRootPath,
            $"{SanitizePathSegment(testName)}-{DateTime.UtcNow:yyyyMMdd-HHmmss}");
        Directory.CreateDirectory(testDirectory);

        string videoDirectory = Path.Combine(testDirectory, "video");
        Directory.CreateDirectory(videoDirectory);

        IBrowserContext context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true,
            RecordVideoDir = videoDirectory
        });

        await context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        return (context, testDirectory);
    }

    public async Task CaptureFailureArtifactsAsync(IBrowserContext context, IPage page, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);

        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(outputDirectory, "failure.png"),
            FullPage = true
        });

        await context.Tracing.StopAsync(new TracingStopOptions
        {
            Path = Path.Combine(outputDirectory, "trace.zip")
        });
    }

    public async ValueTask DisposeAsync()
    {
        if (Browser is not null)
        {
            await Browser.DisposeAsync();
        }

        _playwright?.Dispose();

        _httpClient.Dispose();
    }

    private static string ReadBaseUrl()
    {
        string? value = Environment.GetEnvironmentVariable("WEB_BASE_URL");
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                "WEB_BASE_URL is not set. The end-to-end tests do not start the Web app; " +
                "start it through the lifecycle and export WEB_BASE_URL (e.g. http://localhost:5010).");
        }

        return value.TrimEnd('/');
    }

    private async Task WaitForServerAsync(string baseUrl, TimeSpan timeout)
    {
        DateTimeOffset deadline = DateTimeOffset.UtcNow.Add(timeout);

        while (DateTimeOffset.UtcNow < deadline)
        {
            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(baseUrl);
                if ((int)response.StatusCode > 0)
                {
                    return;
                }
            }
            catch
            {
                // App is not answering yet.
            }

            await Task.Delay(250);
        }

        throw new TimeoutException(
            $"Web app at {baseUrl} (WEB_BASE_URL) did not answer within {timeout.TotalSeconds} seconds. " +
            "The tests never start the app; make sure the lifecycle started it.");
    }

    private static string SanitizePathSegment(string value)
    {
        char[] invalidChars = Path.GetInvalidFileNameChars();
        Span<char> buffer = stackalloc char[value.Length];

        int i = 0;
        foreach (char c in value)
        {
            buffer[i++] = invalidChars.Contains(c) ? '-' : c;
        }

        return buffer[..i].ToString();
    }

    private static string FindSolutionRoot()
    {
        string? current = AppContext.BaseDirectory;
        while (!string.IsNullOrWhiteSpace(current))
        {
            if (File.Exists(Path.Combine(current, "eShopOnWeb.slnx")))
            {
                return current;
            }

            current = Directory.GetParent(current)?.FullName;
        }

        throw new DirectoryNotFoundException("Could not locate repository root containing eShopOnWeb.slnx.");
    }
}
