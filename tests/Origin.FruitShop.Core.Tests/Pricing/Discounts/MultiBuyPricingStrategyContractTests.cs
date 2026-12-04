using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;

namespace Origin.FruitShop.Core.Tests.Pricing.Discounts;

/// <summary>Runs the Liskov contract against a multi-buy strategy, using a quantity that triggers the discount.</summary>
public sealed class MultiBuyPricingStrategyContractTests : PricingStrategyContractTests
{
    protected override decimal ValidQuantity => 5m;

    protected override IPricingStrategy CreateStrategy() =>
        new MultiBuyDiscountDecorator(
            new PerItemPricingStrategy(new Money(4.00m)),
            DiscountRuleDefinition.MultiBuy(2, 7.00m));
}
