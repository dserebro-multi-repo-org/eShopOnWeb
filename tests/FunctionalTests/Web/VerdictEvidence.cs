using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;

namespace Microsoft.eShopWeb.FunctionalTests.Web;

/// <summary>Appends what the running test sent and saw to its Verdict evidence timeline. Does nothing outside Verdict.</summary>
public static class VerdictEvidence
{
    private const int Limit = 64 * 1024;
    private static readonly HashSet<string> SecretHeaders = new(StringComparer.OrdinalIgnoreCase) { "Authorization", "Cookie", "Set-Cookie" };
    private static readonly object Gate = new();

    public static bool Enabled =>
        !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VERDICT_EVIDENCE"))
        && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VERDICT_ARTIFACTS"));

    public static void Record(string kind, object data, string? step = null)
    {
        var test = TestContext.Current;
        if (!Enabled || test.TestClass is null || test.TestMethod is null)
        {
            return;
        }

        var directory = Path.Combine(Environment.GetEnvironmentVariable("VERDICT_ARTIFACTS")!,
            Regex.Replace($"{test.TestClass.TestClassName}#{test.TestMethod.MethodName}", @"[^\w.@-]", "_"));
        var line = JsonSerializer.Serialize(new { v = 1, kind, step, data, t = DateTime.UtcNow.ToString("o") });
        lock (Gate)
        {
            Directory.CreateDirectory(directory);
            File.AppendAllText(Path.Combine(directory, "evidence.jsonl"), line + "\n");
        }
    }

    internal static string Cut(string text) =>
        text.Length <= Limit ? text : text[..Limit] + $"\n[cut {text.Length - Limit} of {text.Length} characters]";

    internal static Dictionary<string, string> Headers(params HttpHeaders?[] all)
    {
        var headers = new Dictionary<string, string>();
        foreach (var group in all.OfType<HttpHeaders>())
        {
            foreach (var header in group)
            {
                headers[header.Key] = SecretHeaders.Contains(header.Key) ? "[redacted]" : string.Join(", ", header.Value);
            }
        }
        return headers;
    }
}

/// <summary>Records every request a test client sends to the app, and the app's answer.</summary>
public sealed class EvidenceHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!VerdictEvidence.Enabled)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        var requestBody = request.Content is null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);
        var stopwatch = Stopwatch.StartNew();
        var response = await base.SendAsync(request, cancellationToken);
        await response.Content.LoadIntoBufferAsync(cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        VerdictEvidence.Record("http", new
        {
            method = request.Method.Method,
            url = request.RequestUri?.ToString(),
            status = (int)response.StatusCode,
            ms = stopwatch.ElapsedMilliseconds,
            request = new
            {
                headers = VerdictEvidence.Headers(request.Headers, request.Content?.Headers),
                body = VerdictEvidence.Cut(Regex.Replace(requestBody, @"(__RequestVerificationToken=)[^&]+", "$1[redacted]"))
            },
            response = new
            {
                headers = VerdictEvidence.Headers(response.Headers, response.Content.Headers),
                body = VerdictEvidence.Cut(responseBody)
            }
        });
        return response;
    }
}
