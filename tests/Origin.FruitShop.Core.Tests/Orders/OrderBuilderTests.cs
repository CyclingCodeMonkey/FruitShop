using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Orders;

namespace Origin.FruitShop.Core.Tests.Orders;

public sealed class OrderBuilderTests
{
    [Fact]
    public void Add_DifferentFruit_KeepsSeparateLinesInOrderAdded()
    {
        // Arrange
        var builder = new OrderBuilder();

        // Act
        var order = builder.Add("Banana", 6m).Add("Apple", 1.5m).Build();

        // Assert
        Assert.Equal(["Banana", "Apple"], order.Lines.Select(line => line.FruitName));
    }

    [Fact]
    public void Add_SameFruitTwice_MergesIntoOneLineWithSummedQuantity()
    {
        // Arrange
        var builder = new OrderBuilder();

        // Act
        var order = builder.Add("Apple", 1m).Add("Apple", 0.5m).Build();

        // Assert
        var line = Assert.Single(order.Lines);
        Assert.Equal(1.5m, line.Quantity);
    }

    [Fact]
    public void Add_SameFruitWithDifferentCasing_MergesAndKeepsFirstSpelling()
    {
        // Arrange
        var builder = new OrderBuilder();

        // Act
        var order = builder.Add("Cherry", 1m).Add("  cHERRY ", 1m).Build();

        // Assert
        var line = Assert.Single(order.Lines);
        Assert.Equal("Cherry", line.FruitName);
        Assert.Equal(2m, line.Quantity);
    }

    public static TheoryData<decimal> NonPositiveQuantities => new() { 0m, -0.001m, -2m, decimal.MinValue };

    [Theory]
    [MemberData(nameof(NonPositiveQuantities))]
    public void Add_ZeroOrNegativeQuantity_ThrowsInvalidQuantity(decimal quantity)
    {
        // Arrange
        var builder = new OrderBuilder();

        // Act
        var act = () => builder.Add("Apple", quantity);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Add_BlankName_Throws()
    {
        // Arrange
        var builder = new OrderBuilder();

        // Act
        var act = () => builder.Add(" ", 1m);

        // Assert
        Assert.ThrowsAny<ArgumentException>(act);
    }

    [Fact]
    public void Build_WithPricingDate_CarriesDateOnOrder()
    {
        // Arrange
        var builder = new OrderBuilder().Add("Apple", 1m);

        // Act
        var order = builder.Build(new DateOnly(2026, 12, 1));

        // Assert
        Assert.Equal(new DateOnly(2026, 12, 1), order.PricingDate);
    }

    [Fact]
    public void Build_WithoutPricingDate_LeavesDateNull()
    {
        // Arrange
        var builder = new OrderBuilder().Add("Apple", 1m);

        // Act
        var order = builder.Build();

        // Assert
        Assert.Null(order.PricingDate);
    }

    [Fact]
    public void Build_ThenAddMore_DoesNotChangeEarlierOrder()
    {
        // Arrange
        var builder = new OrderBuilder().Add("Apple", 1m);
        var order = builder.Build();

        // Act
        builder.Add("Banana", 2m);

        // Assert
        Assert.Single(order.Lines);
    }

    [Fact]
    public void Add_MergedQuantityTooLarge_ThrowsInvalidQuantity()
    {
        // Arrange
        var builder = new OrderBuilder().Add("Apple", decimal.MaxValue);

        // Act
        var act = () => builder.Add("Apple", decimal.MaxValue);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }
}
