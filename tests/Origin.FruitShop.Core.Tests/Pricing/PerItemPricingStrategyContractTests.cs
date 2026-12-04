using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Tests.Pricing;

public sealed class PerItemPricingStrategyContractTests : PricingStrategyContractTests
{
    protected override decimal ValidQuantity => 6m;

    protected override IPricingStrategy CreateStrategy() => new PerItemPricingStrategy(new Money(0.30m));
}
