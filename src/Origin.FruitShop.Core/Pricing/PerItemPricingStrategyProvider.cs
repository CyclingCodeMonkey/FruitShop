using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

internal sealed class PerItemPricingStrategyProvider : IBasePricingStrategyProvider
{
    public PricingMethod PricingMethod => PricingMethod.PerItem;

    public IPricingStrategy Create(Money basePrice) => new PerItemPricingStrategy(basePrice);
}
