using Microsoft.eShopWeb.Web.Pages.Basket;

namespace Microsoft.eShopWeb.Web;

/// <summary>The shop's promo codes, and the cookie that remembers the one a shopper applied.</summary>
public static class PromoCodes
{
    public const string CookieName = "eShop.PromoCode";
    public const string ExpiredMessage = "This promo code has expired.";
    public const string UnknownMessage = "Unknown promo code.";

    private sealed record PromoCode(decimal Discount, DateOnly? ExpiresOn);

    private static readonly Dictionary<string, PromoCode> Codes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SAVE10"] = new(0.10m, ExpiresOn: null),
        ["EXPIRED20"] = new(0.20m, ExpiresOn: new DateOnly(2026, 6, 30)),
    };

    /// <summary>Why <paramref name="code"/> can't be applied, or null when it can.</summary>
    public static string? Validate(string? code)
    {
        if (!Codes.TryGetValue(Normalize(code), out var promo))
        {
            return UnknownMessage;
        }
        return promo.ExpiresOn < DateOnly.FromDateTime(DateTime.UtcNow) ? ExpiredMessage : null;
    }

    public static void Save(HttpResponse response, string code) =>
        response.Cookies.Append(CookieName, Normalize(code), BasketCookie.CreateOptions());

    public static void Clear(HttpResponse response) => response.Cookies.Delete(CookieName);

    /// <summary>Sets the shopper's saved code and its discount on <paramref name="basket"/>.</summary>
    public static BasketViewModel ApplyTo(BasketViewModel basket, HttpRequest request)
    {
        var code = request.Cookies[CookieName];
        if (Validate(code) == null)
        {
            basket.PromoCode = Normalize(code);
            basket.Discount = Codes[basket.PromoCode].Discount;
        }
        return basket;
    }

    private static string Normalize(string? code) => (code ?? string.Empty).Trim().ToUpperInvariant();
}
