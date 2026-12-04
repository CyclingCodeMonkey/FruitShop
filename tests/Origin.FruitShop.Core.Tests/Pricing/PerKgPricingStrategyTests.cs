using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Tests.Pricing;

public sealed class PerKgPricingStrategyTests
{
    public static TheoryData<decimal, decimal> WeightCases => new()
    {
        { 1m, 2.00m },
        { 3m, 6.00m },
        { 1.5m, 3.00m },
        { 0.25m, 0.50m },
    };

    [Theory]
    [MemberData(nameof(WeightCases))]
    public void Calculate_WholeAndFractionalWeights_ReturnsPricePerKgTimesWeight(decimal kilograms, decimal expectedSubtotal)
    {
        // Arrange
        var strategy = new PerKgPricingStrategy(new Money(2.00m));

        // Act
        var result = strategy.Calculate(kilograms);

        // Assert
        Assert.Equal(new Money(expectedSubtotal), result.Total);
    }

    [Fact]
    public void Calculate_ValidWeight_ReportsPerKgMethodAndUnitPrice()
    {
        // Arrange
        var strategy = new PerKgPricingStrategy(new Money(2.00m));

        // Act
        var result = strategy.Calculate(1m);

        // Assert
        Assert.Equal(PricingMethod.PerKg, result.PricingMethod);
        Assert.Equal(new Money(2.00m), result.UnitPrice);
        Assert.Empty(result.Discounts);
    }

    [Fact]
    public void Constructor_NegativePrice_Throws()
    {
        // Arrange
        var negativePrice = new Money(-0.01m);

        // Act
        var act = () => new PerKgPricingStrategy(negativePrice);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Calculate_ZeroPrice_TotalIsZero()
    {
        // Arrange
        var strategy = new PerKgPricingStrategy(Money.Zero);

        // Act
        var result = strategy.Calculate(2.5m);

        // Assert
        Assert.Equal(Money.Zero, result.Total);
    }

    [Fact]
    public void Calculate_WeightTooLargeToPrice_ThrowsAmountTooLarge()
    {
        // Arrange
        var strategy = new PerKgPricingStrategy(new Money(2.00m));

        // Act
        var act = () => strategy.Calculate(decimal.MaxValue);

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    [Fact]
    public void Calculate_SmallestPositiveWeight_TotalIsNotBelowZero()
    {
        // Arrange
        var strategy = new PerKgPricingStrategy(new Money(0.01m));

        // Act
        var result = strategy.Calculate(0.0000000000000000000000000001m);

        // Assert
        Assert.True(result.Total >= Money.Zero);
    }
}
