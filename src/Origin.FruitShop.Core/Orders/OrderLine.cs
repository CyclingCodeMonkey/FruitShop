namespace Origin.FruitShop.Core.Orders;

/// <summary>One fruit and quantity in an order.</summary>
/// <param name="FruitName">The fruit name, matched case-insensitively against the catalogue.</param>
/// <param name="Quantity">Kilograms or item count, depending on the fruit's pricing method on the pricing date.</param>
public sealed record OrderLine(string FruitName, decimal Quantity);
