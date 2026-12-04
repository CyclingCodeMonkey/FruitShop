namespace Origin.FruitShop.Core.Pricing;

/// <summary>
/// Calculates the price of a quantity of one fruit. This is the Strategy interface; decorated strategies must honour the same contract:
/// reject non-positive quantities, never return a negative total and never discount by more than the subtotal.
/// </summary>
public interface IPricingStrategy
{
    /// <summary>Prices a quantity.</summary>
    /// <param name="quantity">Kilograms or item count, depending on the pricing method.</param>
    /// <returns>The unrounded price breakdown. Rounding is applied once per order line by the caller.</returns>
    /// <exception cref="Common.InvalidQuantityException">The quantity is not valid for this pricing method.</exception>
    PriceResult Calculate(decimal quantity);
}
