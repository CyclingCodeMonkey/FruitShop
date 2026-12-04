using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing.Discounts;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>
/// Factory that is open for extension: providers arrive through constructor injection and are indexed once,
/// so new pricing methods and discounts are added without editing this class.
/// </summary>
internal sealed class PricingStrategyFactory : IPricingStrategyFactory
{
    private readonly Dictionary<PricingMethod, IBasePricingStrategyProvider> _baseProviders = [];
    private readonly Dictionary<DiscountType, IDiscountDecoratorProvider> _discountProviders = [];

    public PricingStrategyFactory(
        IEnumerable<IBasePricingStrategyProvider> baseProviders,
        IEnumerable<IDiscountDecoratorProvider> discountProviders)
    {
        ArgumentNullException.ThrowIfNull(baseProviders);
        ArgumentNullException.ThrowIfNull(discountProviders);

        foreach (var provider in baseProviders)
        {
            if (!_baseProviders.TryAdd(provider.PricingMethod, provider))
            {
                throw new DuplicateProviderException(
                    $"More than one pricing strategy provider is registered for {provider.PricingMethod}.");
            }
        }

        foreach (var provider in discountProviders)
        {
            if (!_discountProviders.TryAdd(provider.DiscountType, provider))
            {
                throw new DuplicateProviderException(
                    $"More than one discount provider is registered for {provider.DiscountType}.");
            }
        }
    }

    public IPricingStrategy Create(FruitDefinition fruit, FruitPrice price)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        ArgumentNullException.ThrowIfNull(price);

        if (!string.Equals(fruit.Id, price.FruitId, StringComparison.Ordinal))
        {
            throw new ArgumentException($"Price entry for '{price.FruitId}' cannot be used for '{fruit.Id}'.", nameof(price));
        }

        if (!_baseProviders.TryGetValue(price.PricingMethod, out var baseProvider))
        {
            throw new UnsupportedPricingMethodException($"Pricing method {price.PricingMethod} is not supported.");
        }

        var strategy = baseProvider.Create(price.BasePrice);

        foreach (var rule in fruit.DiscountRules)
        {
            if (!_discountProviders.TryGetValue(rule.Type, out var discountProvider))
            {
                throw new UnsupportedDiscountTypeException($"Discount type {rule.Type} is not supported.");
            }

            strategy = discountProvider.Decorate(strategy, rule);
        }

        return strategy;
    }
}
