using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Tests.Common;

public sealed class MoneyTests
{
    public static TheoryData<decimal, decimal> RoundingCases => new()
    {
        { 5.985m, 5.99m },
        { 13.485m, 13.49m },
        { 0.125m, 0.13m },
        { 0.124m, 0.12m },
        { 9.95m, 9.95m },
        { -0.125m, -0.13m },
    };

    [Fact]
    public void Add_TwoAmounts_ReturnsSum()
    {
        // Arrange
        var left = new Money(1.20m);
        var right = new Money(0.35m);

        // Act
        var result = left + right;

        // Assert
        Assert.Equal(new Money(1.55m), result);
    }

    [Fact]
    public void Subtract_SmallerFromLarger_ReturnsDifference()
    {
        // Arrange
        var total = new Money(10.00m);
        var discount = new Money(1.00m);

        // Act
        var result = total - discount;

        // Assert
        Assert.Equal(new Money(9.00m), result);
    }

    [Fact]
    public void Multiply_UnitPriceByQuantity_ReturnsSubtotal()
    {
        // Arrange
        var unitPrice = new Money(5.00m);

        // Act
        var result = unitPrice * 1.99m;

        // Assert
        Assert.Equal(new Money(9.95m), result);
    }

    [Fact]
    public void Multiply_QuantityOnTheLeft_MatchesQuantityOnTheRight()
    {
        // Arrange
        var unitPrice = new Money(0.30m);

        // Act
        var result = 6m * unitPrice;

        // Assert
        Assert.Equal(unitPrice * 6m, result);
    }

    [Fact]
    public void Percentage_TenPercentOfTwelveFifty_ReturnsOneTwentyFive()
    {
        // Arrange
        var money = new Money(12.50m);

        // Act
        var result = money.Percentage(10m);

        // Assert
        Assert.Equal(new Money(1.25m), result);
    }

    [Theory]
    [MemberData(nameof(RoundingCases))]
    public void RoundToCents_Amount_RoundsMidpointsAwayFromZero(decimal amount, decimal expected)
    {
        // Arrange
        var money = new Money(amount);

        // Act
        var result = money.RoundToCents();

        // Assert
        Assert.Equal(new Money(expected), result);
    }

    [Fact]
    public void Add_NamedMethod_ReturnsSum()
    {
        // Arrange
        var left = new Money(1.20m);
        var right = new Money(0.35m);

        // Act
        var result = Money.Add(left, right);

        // Assert
        Assert.Equal(new Money(1.55m), result);
    }

    [Fact]
    public void Subtract_NamedMethod_ReturnsDifference()
    {
        // Arrange
        var left = new Money(10.00m);
        var right = new Money(1.25m);

        // Act
        var result = Money.Subtract(left, right);

        // Assert
        Assert.Equal(new Money(8.75m), result);
    }

    [Fact]
    public void Multiply_NamedMethod_ReturnsProduct()
    {
        // Arrange
        var unitPrice = new Money(3.99m);

        // Act
        var result = Money.Multiply(unitPrice, 1.5m);

        // Assert
        Assert.Equal(new Money(5.985m), result);
    }

    [Fact]
    public void GreaterThan_LargerAmount_ReturnsTrue()
    {
        // Arrange
        var larger = new Money(2m);
        var smaller = new Money(1m);

        // Act
        var result = larger > smaller;

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void LessThanOrEqual_EqualAmounts_ReturnsTrue()
    {
        // Arrange
        var left = new Money(2m);
        var right = new Money(2.00m);

        // Act
        var result = left <= right;

        // Assert
        Assert.True(result);
    }

    public static TheoryData<decimal> ZeroOrMoreAmounts => new() { 0m, 0.01m, 5.00m, decimal.MaxValue };

    [Theory]
    [MemberData(nameof(ZeroOrMoreAmounts))]
    public void GreaterThanOrEqual_ZeroOrPositiveAmountAgainstZero_ReturnsTrue(decimal amount)
    {
        // Arrange
        var money = new Money(amount);

        // Act
        var result = money >= Money.Zero;

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void GreaterThanOrEqual_NegativeAmountAgainstZero_ReturnsFalse()
    {
        // Arrange
        var money = new Money(-0.01m);

        // Act
        var result = money >= Money.Zero;

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Add_ResultBeyondLargestAmount_ThrowsAmountTooLarge()
    {
        // Arrange
        var largest = new Money(decimal.MaxValue);

        // Act
        Func<object> act = () => Money.Add(largest, new Money(1m));

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    [Fact]
    public void Subtract_ResultBeyondSmallestAmount_ThrowsAmountTooLarge()
    {
        // Arrange
        var smallest = new Money(decimal.MinValue);

        // Act
        Func<object> act = () => Money.Subtract(smallest, new Money(1m));

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    [Fact]
    public void Multiply_ResultBeyondLargestAmount_ThrowsAmountTooLarge()
    {
        // Arrange
        var unitPrice = new Money(2m);

        // Act
        Func<object> act = () => Money.Multiply(unitPrice, decimal.MaxValue);

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    [Fact]
    public void Percentage_IntermediateResultTooLarge_ThrowsAmountTooLarge()
    {
        // Arrange
        var largest = new Money(decimal.MaxValue);

        // Act
        Func<object> act = () => largest.Percentage(10m);

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    [Fact]
    public void RoundToCents_LargestAmount_DoesNotThrow()
    {
        // Arrange
        var largest = new Money(decimal.MaxValue);

        // Act
        var result = largest.RoundToCents();

        // Assert
        Assert.Equal(largest, result);
    }

    [Fact]
    public void Zero_Always_HasZeroAmount()
    {
        // Arrange
        const decimal expected = 0m;

        // Act
        var zero = Money.Zero;

        // Assert
        Assert.Equal(expected, zero.Amount);
    }

    [Fact]
    public void CompareTo_SmallerAmount_ReturnsNegative()
    {
        // Arrange
        var smaller = new Money(1m);
        var larger = new Money(2m);

        // Act
        var result = smaller.CompareTo(larger);

        // Assert
        Assert.True(result < 0);
    }

    [Fact]
    public void ComparisonOperators_OrderedAmounts_ReflectOrdering()
    {
        // Arrange
        var smaller = new Money(1m);
        var larger = new Money(2m);

        // Act
        var lessThan = smaller < larger;
        var greaterOrEqual = smaller >= larger;

        // Assert
        Assert.True(lessThan);
        Assert.False(greaterOrEqual);
    }

    [Fact]
    public void ToString_Amount_FormatsAsAustralianDollars()
    {
        // Arrange
        var money = new Money(1234.5m);

        // Act
        var text = money.ToString();

        // Assert
        Assert.Equal("$1,234.50", text);
    }
}
