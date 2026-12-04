using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>
/// Knows how to build the base strategy for one <see cref="Pricing.PricingMethod"/>. The factory discovers providers through
/// dependency injection, so a new pricing model needs a new provider and registration but no change to the factory.
/// </summary>
public interface IBasePricingStrategyProvider
{
    /// <summary>Gets the pricing method this provider handles. Each method may have only one provider.</summary>
    PricingMethod PricingMethod { get; }

    /// <summary>Creates the strategy for a base price.</summary>
    /// <param name="basePrice">The price per unit.</param>
    IPricingStrategy Create(Money basePrice);
}
