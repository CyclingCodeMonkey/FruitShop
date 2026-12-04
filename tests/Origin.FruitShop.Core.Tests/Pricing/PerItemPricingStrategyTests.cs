using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Tests.Pricing;

public sealed class PerItemPricingStrategyTests
{
    public static TheoryData<decimal, decimal> ItemCases => new()
    {
        { 1m, 0.30m },
        { 6m, 1.80m },
        { 10m, 3.00m },
    };

    [Theory]
    [MemberData(nameof(ItemCases))]
    public void Calculate_WholeItemCount_ReturnsPricePerItemTimesCount(decimal items, decimal expectedTotal)
    {
        // Arrange
        var strategy = new PerItemPricingStrategy(new Money(0.30m));

        // Act
        var result = strategy.Calculate(items);

        // Assert
        Assert.Equal(new Money(expectedTotal), result.Total);
    }

    [Fact]
    public void Calculate_ValidCount_ReportsPerItemMethod()
    {
        // Arrange
        var strategy = new PerItemPricingStrategy(new Money(0.30m));

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Equal(PricingMethod.PerItem, result.PricingMethod);
    }

    public static TheoryData<decimal> FractionalCounts => new() { 1.5m, 0.5m, 2.01m };

    [Theory]
    [MemberData(nameof(FractionalCounts))]
    public void Calculate_FractionalCount_ThrowsInvalidQuantity(decimal items)
    {
        // Arrange
        var strategy = new PerItemPricingStrategy(new Money(0.30m));

        // Act
        var act = () => strategy.Calculate(items);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Calculate_WholeNumberWithTrailingZeros_IsAccepted()
    {
        // Arrange
        var strategy = new PerItemPricingStrategy(new Money(0.30m));

        // Act
        var result = strategy.Calculate(3.0m);

        // Assert
        Assert.Equal(new Money(0.90m), result.Total);
    }

    [Fact]
    public void Calculate_CountTooLargeToPrice_ThrowsAmountTooLarge()
    {
        // Arrange
        var strategy = new PerItemPricingStrategy(new Money(2.00m));

        // Act
        var act = () => strategy.Calculate(decimal.MaxValue);

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    public static TheoryData<decimal> NegativePrices => new() { -0.01m, -0.30m };

    [Fact]
    public void Calculate_ZeroPrice_TotalIsZero()
    {
        // Arrange
        var strategy = new PerItemPricingStrategy(Money.Zero);

        // Act
        var result = strategy.Calculate(6m);

        // Assert
        Assert.Equal(Money.Zero, result.Total);
    }

    [Theory]
    [MemberData(nameof(NegativePrices))]
    public void Constructor_NegativePrice_Throws(decimal amount)
    {
        // Arrange
        var price = new Money(amount);

        // Act
        var act = () => new PerItemPricingStrategy(price);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }
}
