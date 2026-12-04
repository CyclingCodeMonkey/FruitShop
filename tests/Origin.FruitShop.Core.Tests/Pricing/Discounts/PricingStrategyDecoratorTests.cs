using NSubstitute;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;

namespace Origin.FruitShop.Core.Tests.Pricing.Discounts;

public sealed class PricingStrategyDecoratorTests
{
    private sealed class PassThroughDecorator(IPricingStrategy inner) : PricingStrategyDecorator(inner);

    [Fact]
    public void Calculate_DefaultImplementation_DelegatesToInnerStrategy()
    {
        // Arrange
        var expected = new PriceResult(new Money(1m), PricingMethod.PerKg, new Money(2m));
        var inner = Substitute.For<IPricingStrategy>();
        inner.Calculate(2m).Returns(expected);
        var decorator = new PassThroughDecorator(inner);

        // Act
        var result = decorator.Calculate(2m);

        // Assert
        Assert.Same(expected, result);
    }

    [Fact]
    public void Constructor_NullInner_Throws()
    {
        // Arrange
        IPricingStrategy? missingInner = null;

        // Act
        var act = () => new PassThroughDecorator(missingInner!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
