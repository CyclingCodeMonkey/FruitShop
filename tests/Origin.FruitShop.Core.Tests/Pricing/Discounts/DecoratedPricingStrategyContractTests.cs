using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;

namespace Origin.FruitShop.Core.Tests.Pricing.Discounts;

/// <summary>Runs the Liskov contract against a discounted strategy, using a quantity that triggers the discount.</summary>
public sealed class DecoratedPricingStrategyContractTests : PricingStrategyContractTests
{
    protected override decimal ValidQuantity => 2.5m;

    protected override IPricingStrategy CreateStrategy() =>
        new QuantityThresholdDiscountDecorator(
            new PerKgPricingStrategy(new Money(5.00m)),
            new DiscountRuleDefinition(DiscountType.QuantityThreshold, 2m, 10m, true));
}
