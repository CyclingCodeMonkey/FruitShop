using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.Core.Pricing.Discounts;

internal sealed class MultiBuyDiscountDecoratorProvider : IDiscountDecoratorProvider
{
    public DiscountType DiscountType => DiscountType.MultiBuy;

    public IPricingStrategy Decorate(IPricingStrategy inner, DiscountRuleDefinition rule) =>
        new MultiBuyDiscountDecorator(inner, rule);
}
