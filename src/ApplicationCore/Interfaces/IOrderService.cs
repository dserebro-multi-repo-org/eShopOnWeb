using System.Threading.Tasks;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;

namespace Microsoft.eShopWeb.ApplicationCore.Interfaces;

public interface IOrderService
{
    /// <summary>Places an order for the basket, taking <paramref name="discount"/> (0.10 for 10%) off each unit price.</summary>
    Task CreateOrderAsync(int basketId, Address shippingAddress, decimal discount = 0);
}
