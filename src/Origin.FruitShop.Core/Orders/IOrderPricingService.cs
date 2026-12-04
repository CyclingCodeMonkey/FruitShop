namespace Origin.FruitShop.Core.Orders;

/// <summary>Prices orders using the prices in effect on the order's pricing date.</summary>
public interface IOrderPricingService
{
    /// <summary>Prices an order.</summary>
    /// <param name="order">The order to price. An empty order prices to a zero total rather than throwing.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="Common.UnknownFruitException">A line names a fruit that is not in the catalogue.</exception>
    /// <exception cref="Common.PriceNotAvailableException">No price is in effect for a fruit on the pricing date.</exception>
    /// <exception cref="Common.InvalidQuantityException">A quantity is not valid for the fruit's pricing method.</exception>
    Task<OrderPriceResult> PriceAsync(Order order, CancellationToken cancellationToken = default);
}
