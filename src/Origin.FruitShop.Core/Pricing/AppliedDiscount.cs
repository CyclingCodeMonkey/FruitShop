using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>A discount that was applied to a priced quantity.</summary>
/// <param name="Description">A human-readable description, shown on the receipt.</param>
/// <param name="Amount">The positive amount taken off the subtotal.</param>
public sealed record AppliedDiscount(string Description, Money Amount);
