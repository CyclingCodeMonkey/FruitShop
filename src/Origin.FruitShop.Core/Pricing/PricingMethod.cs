namespace Origin.FruitShop.Core.Pricing;

/// <summary>How a fruit's base price is applied to a quantity.</summary>
/// <remarks>
/// Adding a value here is a small edit, but the behaviour for it is added through a new
/// <c>IBasePricingStrategyProvider</c> without touching the factory.
/// </remarks>
public enum PricingMethod
{
    /// <summary>Priced per kilogram; fractional weights are allowed.</summary>
    PerKg,

    /// <summary>Priced per item; only whole counts are allowed.</summary>
    PerItem,
}
