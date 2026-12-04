using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

internal sealed class PerKgPricingStrategyProvider : IBasePricingStrategyProvider
{
    public PricingMethod PricingMethod => PricingMethod.PerKg;

    public IPricingStrategy Create(Money basePrice) => new PerKgPricingStrategy(basePrice);
}
