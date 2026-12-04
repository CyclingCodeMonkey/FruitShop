using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Tests.Pricing;

/// <summary>
/// Liskov Substitution contract: every <see cref="IPricingStrategy"/>, decorated or not, must behave the same way
/// for the basic guarantees. Concrete fixtures supply the strategy under test.
/// </summary>
public abstract class PricingStrategyContractTests
{
    /// <summary>Creates the strategy under test.</summary>
    protected abstract IPricingStrategy CreateStrategy();

    /// <summary>A quantity the strategy under test accepts.</summary>
    protected abstract decimal ValidQuantity { get; }

    [Fact]
    public void Calculate_ZeroQuantity_ThrowsInvalidQuantity()
    {
        // Arrange
        var strategy = CreateStrategy();

        // Act
        var act = () => strategy.Calculate(0m);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Calculate_NegativeQuantity_ThrowsInvalidQuantity()
    {
        // Arrange
        var strategy = CreateStrategy();

        // Act
        var act = () => strategy.Calculate(-1m);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Calculate_ValidQuantity_TotalIsNeverNegative()
    {
        // Arrange
        var strategy = CreateStrategy();

        // Act
        var result = strategy.Calculate(ValidQuantity);

        // Assert
        Assert.True(result.Total.Amount >= 0m);
    }

    [Fact]
    public void Calculate_ValidQuantity_TotalEqualsSubtotalLessDiscounts()
    {
        // Arrange
        var strategy = CreateStrategy();

        // Act
        var result = strategy.Calculate(ValidQuantity);

        // Assert
        var discountTotal = result.Discounts.Sum(discount => discount.Amount.Amount);
        Assert.Equal(result.Subtotal.Amount - discountTotal, result.Total.Amount);
    }

    [Fact]
    public void Calculate_ValidQuantity_SubtotalIsUnitPriceTimesQuantity()
    {
        // Arrange
        var strategy = CreateStrategy();

        // Act
        var result = strategy.Calculate(ValidQuantity);

        // Assert
        Assert.Equal(result.UnitPrice * ValidQuantity, result.Subtotal);
    }
}
