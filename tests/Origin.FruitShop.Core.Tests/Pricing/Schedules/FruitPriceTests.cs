using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;
using Origin.FruitShop.Core.Tests.Builders;

namespace Origin.FruitShop.Core.Tests.Pricing.Schedules;

public sealed class FruitPriceTests
{
    [Fact]
    public void Constructor_EndOnOrBeforeStart_Throws()
    {
        // Arrange
        var start = new DateOnly(2026, 12, 1);

        // Act
        var act = () => new FruitPrice("cherry", start, start, new Money(5m), PricingMethod.PerKg, "Bad range");

        // Assert
        Assert.Throws<InvalidPriceChangeException>(act);
    }

    public static TheoryData<decimal> NegativePrices => new() { -0.01m, -1m, decimal.MinValue };

    [Fact]
    public void Constructor_ZeroPrice_IsAccepted()
    {
        // Arrange
        var price = Money.Zero;

        // Act
        var entry = new FruitPrice("cherry", new DateOnly(2026, 1, 1), null, price, PricingMethod.PerKg, "Giveaway");

        // Assert
        Assert.Equal(Money.Zero, entry.BasePrice);
    }

    [Theory]
    [MemberData(nameof(NegativePrices))]
    public void Constructor_NegativePrice_Throws(decimal amount)
    {
        // Arrange
        var price = new Money(amount);

        // Act
        var act = () => new FruitPrice("cherry", new DateOnly(2026, 1, 1), null, price, PricingMethod.PerKg, "Bad price");

        // Assert
        Assert.Throws<InvalidPriceChangeException>(act);
    }

    [Fact]
    public void Constructor_BlankReason_Throws()
    {
        // Arrange
        const string blankReason = " ";

        // Act
        var act = () => new FruitPrice("cherry", new DateOnly(2026, 1, 1), null, new Money(5m), PricingMethod.PerKg, blankReason);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Covers_DateOnEffectiveFrom_ReturnsTrue()
    {
        // Arrange
        var price = new FruitPriceBuilder().From(2026, 12, 1).Until(2026, 12, 11).Build();

        // Act
        var covers = price.Covers(new DateOnly(2026, 12, 1));

        // Assert
        Assert.True(covers);
    }

    [Fact]
    public void Covers_DateOnEffectiveTo_ReturnsFalseBecauseEndIsExclusive()
    {
        // Arrange
        var price = new FruitPriceBuilder().From(2026, 12, 1).Until(2026, 12, 11).Build();

        // Act
        var covers = price.Covers(new DateOnly(2026, 12, 11));

        // Assert
        Assert.False(covers);
    }

    [Fact]
    public void Covers_DateBeforeEffectiveFrom_ReturnsFalse()
    {
        // Arrange
        var price = new FruitPriceBuilder().From(2026, 12, 1).Build();

        // Act
        var covers = price.Covers(new DateOnly(2026, 11, 30));

        // Assert
        Assert.False(covers);
    }

    [Fact]
    public void Covers_OpenEndedEntryFarInFuture_ReturnsTrue()
    {
        // Arrange
        var price = new FruitPriceBuilder().From(2026, 1, 1).OpenEnded().Build();

        // Act
        var covers = price.Covers(new DateOnly(2099, 1, 1));

        // Assert
        Assert.True(covers);
    }

    [Fact]
    public void Constructor_OneCentPrice_IsAccepted()
    {
        // Arrange
        var price = new Money(0.01m);

        // Act
        var entry = new FruitPrice("cherry", new DateOnly(2026, 1, 1), null, price, PricingMethod.PerKg, "Clearance");

        // Assert
        Assert.True(entry.BasePrice >= Money.Zero);
    }
}
