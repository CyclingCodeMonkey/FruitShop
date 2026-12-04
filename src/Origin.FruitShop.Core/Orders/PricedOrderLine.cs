using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Orders;

/// <summary>A priced order line. Money amounts are already rounded to cents.</summary>
/// <param name="FruitName">The fruit's catalogue name.</param>
/// <param name="Quantity">Kilograms or items.</param>
/// <param name="UnitPrice">The price per kg or per item in effect on the pricing date.</param>
/// <param name="PricingMethod">The unit the price is quoted in.</param>
/// <param name="PriceReason">Why that price was in effect, for example "Cherry season launch".</param>
/// <param name="Subtotal">The unit price times the quantity, before discounts.</param>
/// <param name="Discounts">Discounts applied to the line.</param>
/// <param name="LineTotal">The subtotal less discounts.</param>
public sealed record PricedOrderLine(
    string FruitName,
    decimal Quantity,
    Money UnitPrice,
    PricingMethod PricingMethod,
    string PriceReason,
    Money Subtotal,
    IReadOnlyList<AppliedDiscount> Discounts,
    Money LineTotal);
