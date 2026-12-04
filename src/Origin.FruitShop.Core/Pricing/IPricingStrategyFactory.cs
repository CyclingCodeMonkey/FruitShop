using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>Builds the complete pricing strategy (base strategy plus discount decorators) for a fruit at a given price.</summary>
public interface IPricingStrategyFactory
{
    /// <summary>Creates the strategy for <paramref name="fruit"/> using the price entry in effect.</summary>
    /// <param name="fruit">The fruit, supplying its discount rules.</param>
    /// <param name="price">The price entry in effect, supplying the base price and pricing method.</param>
    /// <exception cref="Common.UnsupportedPricingMethodException">No provider handles the price's pricing method.</exception>
    /// <exception cref="Common.UnsupportedDiscountTypeException">No provider handles one of the fruit's discount rules.</exception>
    IPricingStrategy Create(FruitDefinition fruit, FruitPrice price);
}
