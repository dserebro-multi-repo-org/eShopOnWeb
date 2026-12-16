namespace Microsoft.eShopWeb.Web.Pages.Basket;

public class BasketViewModel
{
    public int Id { get; set; }
    public List<BasketItemViewModel> Items { get; set; } = new List<BasketItemViewModel>();
    public string? BuyerId { get; set; }

    /// <summary>The applied promo code, or null when there is none.</summary>
    public string? PromoCode { get; set; }

    /// <summary>The applied promo code's discount, as a fraction (0.10 for 10% off).</summary>
    public decimal Discount { get; set; }

    public decimal Subtotal() => Items.Sum(x => x.LineTotal(0));

    public decimal PromoDiscount() => Subtotal() - Total();

    public decimal Total() => Items.Sum(x => x.LineTotal(Discount));
}
