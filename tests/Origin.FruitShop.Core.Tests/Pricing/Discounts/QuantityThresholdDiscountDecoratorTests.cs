using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;

namespace Origin.FruitShop.Core.Tests.Pricing.Discounts;

public sealed class QuantityThresholdDiscountDecoratorTests
{
    private static readonly DiscountRuleDefinition _inclusiveTenPercentAtTwo =
        new(DiscountType.QuantityThreshold, 2m, 10m, true);

    private static PerKgPricingStrategy CherryPerKg() => new PerKgPricingStrategy(new Money(5.00m));

    [Fact]
    public void Calculate_JustBelowThreshold_AppliesNoDiscount()
    {
        // Arrange
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);

        // Act
        var result = strategy.Calculate(1.99m);

        // Assert
        Assert.Equal(new Money(9.95m), result.Total);
        Assert.Empty(result.Discounts);
    }

    [Fact]
    public void Calculate_ExactlyAtInclusiveThreshold_AppliesDiscount()
    {
        // Arrange
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Equal(new Money(10.00m), result.Subtotal);
        Assert.Equal(new Money(1.00m), Assert.Single(result.Discounts).Amount);
        Assert.Equal(new Money(9.00m), result.Total);
    }

    [Fact]
    public void Calculate_AboveThreshold_AppliesDiscountToWholeSubtotal()
    {
        // Arrange
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);

        // Act
        var result = strategy.Calculate(2.5m);

        // Assert
        Assert.Equal(new Money(12.50m), result.Subtotal);
        Assert.Equal(new Money(1.25m), Assert.Single(result.Discounts).Amount);
        Assert.Equal(new Money(11.25m), result.Total);
    }

    [Fact]
    public void Calculate_ExactlyAtExclusiveThreshold_AppliesNoDiscount()
    {
        // Arrange
        var rule = _inclusiveTenPercentAtTwo with { Inclusive = false };
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), rule);

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Empty(result.Discounts);
        Assert.Equal(new Money(10.00m), result.Total);
    }

    [Fact]
    public void Calculate_JustAboveExclusiveThreshold_AppliesDiscount()
    {
        // Arrange
        var rule = _inclusiveTenPercentAtTwo with { Inclusive = false };
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), rule);

        // Act
        var result = strategy.Calculate(2.01m);

        // Assert
        Assert.Single(result.Discounts);
    }

    [Fact]
    public void Calculate_StackedDecorators_AppliesBothDiscountsInOrder()
    {
        // Arrange
        var tenPercentAtTwo = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);
        var fivePercentAtFive = new DiscountRuleDefinition(DiscountType.QuantityThreshold, 5m, 5m, true);
        var strategy = new QuantityThresholdDiscountDecorator(tenPercentAtTwo, fivePercentAtFive);

        // Act
        var result = strategy.Calculate(5m);

        // Assert
        Assert.Equal(new Money(25.00m), result.Subtotal);
        Assert.Equal(2, result.Discounts.Count);
        Assert.Equal(new Money(2.50m), result.Discounts[0].Amount);
        Assert.Equal(new Money(1.13m), result.Discounts[1].Amount);
        Assert.Equal(new Money(21.37m), result.Total);
    }

    [Fact]
    public void Calculate_HundredPercentDiscount_TotalIsZeroNotNegative()
    {
        // Arrange
        var rule = new DiscountRuleDefinition(DiscountType.QuantityThreshold, 1m, 100m, true);
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), rule);

        // Act
        var result = strategy.Calculate(3m);

        // Assert
        Assert.Equal(Money.Zero, result.Total);
    }

    [Fact]
    public void Calculate_FreeFruitAboveThreshold_ListsNoDiscount()
    {
        // Arrange
        var freeCherries = new PerKgPricingStrategy(Money.Zero);
        var strategy = new QuantityThresholdDiscountDecorator(freeCherries, _inclusiveTenPercentAtTwo);

        // Act
        var result = strategy.Calculate(3m);

        // Assert
        Assert.Empty(result.Discounts);
    }

    [Fact]
    public void Calculate_InvalidQuantity_DelegatesValidationToInnerStrategy()
    {
        // Arrange
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);

        // Act
        var act = () => strategy.Calculate(0m);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Calculate_DiscountApplied_DescriptionMentionsPercentageAndThreshold()
    {
        // Arrange
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Equal("10% off for quantities of 2 or more", Assert.Single(result.Discounts).Description);
    }

    public static TheoryData<decimal, decimal> InvalidRuleValues => new()
    {
        { 0m, 10m },
        { -1m, 10m },
        { 2m, 0m },
        { 2m, -10m },
        { 2m, 100.5m },
    };

    [Theory]
    [MemberData(nameof(InvalidRuleValues))]
    public void Constructor_InvalidRuleValues_Throws(decimal threshold, decimal percentageOff)
    {
        // Arrange
        var rule = new DiscountRuleDefinition(DiscountType.QuantityThreshold, threshold, percentageOff, true);

        // Act
        var act = () => new QuantityThresholdDiscountDecorator(CherryPerKg(), rule);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_NullInner_Throws()
    {
        // Arrange
        IPricingStrategy? missingInner = null;

        // Act
        var act = () => new QuantityThresholdDiscountDecorator(missingInner!, _inclusiveTenPercentAtTwo);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Calculate_DiscountOnEnormousSubtotal_ThrowsAmountTooLarge()
    {
        // Arrange
        var strategy = new QuantityThresholdDiscountDecorator(CherryPerKg(), _inclusiveTenPercentAtTwo);

        // Act
        var act = () => strategy.Calculate(10_000_000_000_000_000_000_000_000_000m);

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }
}
