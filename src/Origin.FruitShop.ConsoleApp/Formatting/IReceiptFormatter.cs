using Origin.FruitShop.Core.Orders;

namespace Origin.FruitShop.ConsoleApp.Formatting;

/// <summary>Formats a priced order as receipt text.</summary>
public interface IReceiptFormatter
{
    /// <summary>Formats the receipt.</summary>
    /// <param name="result">The priced order.</param>
    string Format(OrderPriceResult result);
}
