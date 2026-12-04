using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Tests.Pricing;

public sealed class PriceResultTests
{
    [Fact]
    public void Total_NoDiscounts_EqualsSubtotal()
    {
        // Arrange
        var result = new PriceResult(new Money(5m), PricingMethod.PerKg, new Money(10m));

        // Act
        var total = result.Total;

        // Assert
        Assert.Equal(new Money(10m), total);
    }

    [Fact]
    public void WithDiscount_AddsDiscountAndLeavesOriginalUnchanged()
    {
        // Arrange
        var original = new PriceResult(new Money(5m), PricingMethod.PerKg, new Money(10m));

        // Act
        var discounted = original.WithDiscount(new AppliedDiscount("10% off", new Money(1m)));

        // Assert
        Assert.Empty(original.Discounts);
        Assert.Single(discounted.Discounts);
        Assert.Equal(new Money(9m), discounted.Total);
    }

    [Fact]
    public void WithDiscount_NullDiscount_Throws()
    {
        // Arrange
        var result = new PriceResult(new Money(5m), PricingMethod.PerKg, new Money(10m));

        // Act
        var act = () => result.WithDiscount(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
