using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;
using Origin.FruitShop.Core.Pricing.Schedules;
using Origin.FruitShop.Core.Tests.Builders;

namespace Origin.FruitShop.Core.Tests.Scenarios;

/// <summary>
/// Unplanned market change: bananas go from $0.30 per item to $3.99 per kg on Monday 7 December 2026,
/// then to $8.99 per kg on Wednesday 9 December 2026 after a storm and shortage.
/// </summary>
public sealed class BananaStormScenarioTests
{
    private static readonly FruitDefinition _banana = new("banana", "Banana");

    private readonly PriceSchedule _schedule = new(
        "banana",
        [
            new FruitPriceBuilder().ForFruit("banana").From(2026, 1, 1).PerItem().Priced(0.30m).WithReason("Baseline").Build(),
            new FruitPriceBuilder().ForFruit("banana").From(2026, 12, 7).PerKg().Priced(3.99m).WithReason("Market price").Build(),
            new FruitPriceBuilder().ForFruit("banana").From(2026, 12, 9).PerKg().Priced(8.99m).WithReason("Storm shortage").Build(),
        ]);

    private readonly PricingStrategyFactory _factory = new(
        [new PerKgPricingStrategyProvider(), new PerItemPricingStrategyProvider()],
        [new QuantityThresholdDiscountDecoratorProvider()]);

    private IPricingStrategy StrategyOn(int day) =>
        _factory.Create(_banana, _schedule.GetEffectivePrice(new DateOnly(2026, 12, day)));

    [Fact]
    public void Calculate_SundayBeforeChange_PricesPerItem()
    {
        // Arrange
        var strategy = StrategyOn(6);

        // Act
        var result = strategy.Calculate(6m);

        // Assert
        Assert.Equal(PricingMethod.PerItem, result.PricingMethod);
        Assert.Equal(new Money(1.80m), result.Total);
    }

    [Fact]
    public void Calculate_FractionalQuantityOnSunday_IsRejectedBecauseBananasAreSoldPerItem()
    {
        // Arrange
        var strategy = StrategyOn(6);

        // Act
        var act = () => strategy.Calculate(1.5m);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Calculate_FractionalQuantityOnMonday_IsAcceptedBecauseBananasAreNowSoldPerKg()
    {
        // Arrange
        var strategy = StrategyOn(7);

        // Act
        var result = strategy.Calculate(1.5m);

        // Assert
        Assert.Equal(PricingMethod.PerKg, result.PricingMethod);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    public void Calculate_MondayAndTuesday_PriceOneAndAHalfKilogramsAtThreeNinetyNine(int day)
    {
        // Arrange
        var strategy = StrategyOn(day);

        // Act
        var result = strategy.Calculate(1.5m);

        // Assert
        Assert.Equal(new Money(5.985m), result.Total);
        Assert.Equal(new Money(5.99m), result.Total.RoundToCents());
    }

    [Fact]
    public void Calculate_WednesdayShortage_PricesOneAndAHalfKilogramsAtEightNinetyNine()
    {
        // Arrange
        var strategy = StrategyOn(9);

        // Act
        var result = strategy.Calculate(1.5m);

        // Assert
        Assert.Equal(new Money(13.485m), result.Total);
        Assert.Equal(new Money(13.49m), result.Total.RoundToCents());
    }
}
