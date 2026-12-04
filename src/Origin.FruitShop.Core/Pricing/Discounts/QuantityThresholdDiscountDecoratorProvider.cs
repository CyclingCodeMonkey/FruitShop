using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.Core.Pricing.Discounts;

internal sealed class QuantityThresholdDiscountDecoratorProvider : IDiscountDecoratorProvider
{
    public DiscountType DiscountType => DiscountType.QuantityThreshold;

    public IPricingStrategy Decorate(IPricingStrategy inner, DiscountRuleDefinition rule) =>
        new QuantityThresholdDiscountDecorator(inner, rule);
}
