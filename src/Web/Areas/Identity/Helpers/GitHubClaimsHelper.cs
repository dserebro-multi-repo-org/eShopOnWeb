using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using Ardalis.GuardClauses;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OAuth;

namespace Microsoft.eShopWeb.Web.Areas.Identity.Helpers;

public class GitHubClaimsHelper
{
    public static async Task OnOAuthCreatingTicket(OAuthCreatingTicketContext context)
    {
        // No JWT coming back from GitHub
        // Need to call the UserInformationEndpoint manually
        // And then build the claims from there.
        Guard.Against.Null(context);
        Guard.Against.Null(context.Identity);
        if (context.Identity.IsAuthenticated)
        {
            // Store the tokens
            var tokens = context.Properties.GetTokens().ToList();
            context.Properties.StoreTokens(tokens);
            // Get the GitHub user
            var request = new HttpRequestMessage(HttpMethod.Get, context.Options.UserInformationEndpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", context.AccessToken);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var response = await context.Backchannel.SendAsync(request, context.HttpContext.RequestAborted);
            response.EnsureSuccessStatusCode();

            using var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            AddClaims(context, user.RootElement);
        }
    }

    private static void AddClaims(OAuthCreatingTicketContext context, JsonElement user)
    {
        Guard.Against.Null(context.Identity);
        var identifier = GetString(user, "id");
        if (!string.IsNullOrEmpty(identifier))
        {
            context.Identity.AddClaim(new Claim(
                ClaimTypes.NameIdentifier, identifier,
                ClaimValueTypes.String, context.Options.ClaimsIssuer));
        }

        var userName = GetString(user, "login");
        if (!string.IsNullOrEmpty(userName))
        {
            context.Identity.AddClaim(new Claim(
                ClaimsIdentity.DefaultNameClaimType, userName,
                ClaimValueTypes.String, context.Options.ClaimsIssuer));
        }

        var name = GetString(user, "name");
        if (!string.IsNullOrEmpty(name))
        {
            context.Identity.AddClaim(new Claim(
                "urn:github:name", name,
                ClaimValueTypes.String, context.Options.ClaimsIssuer));
        }

        var link = GetString(user, "url");
        if (!string.IsNullOrEmpty(link))
        {
            context.Identity.AddClaim(new Claim(
                "urn:github:url", link,
                ClaimValueTypes.String, context.Options.ClaimsIssuer));
        }
    }

    private static string? GetString(JsonElement user, string propertyName)
    {
        if (!user.TryGetProperty(propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.GetRawText(),
            _ => null,
        };
    }
}
