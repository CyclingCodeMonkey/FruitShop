using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Tests.Pricing;

public sealed class PerKgPricingStrategyContractTests : PricingStrategyContractTests
{
    protected override decimal ValidQuantity => 1.5m;

    protected override IPricingStrategy CreateStrategy() => new PerKgPricingStrategy(new Money(2.00m));
}
