using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;
using Origin.FruitShop.Core.Pricing.Schedules;
using Origin.FruitShop.Core.Tests.Builders;

namespace Origin.FruitShop.Core.Tests.Scenarios;

/// <summary>
/// Planned seasonal pricing: cherries launch at $9.00 per kg for 10 days from 1 December 2026 over the $5.00 baseline.
/// </summary>
public sealed class CherrySeasonScenarioTests
{
    private static readonly FruitDefinition _cherry = new(
        "cherry",
        "Cherry",
        [new DiscountRuleDefinition(DiscountType.QuantityThreshold, 2m, 10m, true)]);

    private readonly PriceSchedule _schedule = new(
        "cherry",
        [
            new FruitPriceBuilder().From(2026, 1, 1).Priced(5.00m).WithReason("Baseline").Build(),
            new FruitPriceBuilder().From(2026, 12, 1).Until(2026, 12, 11).Priced(9.00m).WithReason("Season launch").Build(),
        ]);

    private readonly PricingStrategyFactory _factory = new(
        [new PerKgPricingStrategyProvider(), new PerItemPricingStrategyProvider()],
        [new QuantityThresholdDiscountDecoratorProvider()]);

    public static TheoryData<DateOnly, decimal> UnitPriceByDate => new()
    {
        { new DateOnly(2026, 11, 30), 5.00m },
        { new DateOnly(2026, 12, 1), 9.00m },
        { new DateOnly(2026, 12, 10), 9.00m },
        { new DateOnly(2026, 12, 11), 5.00m },
    };

    [Theory]
    [MemberData(nameof(UnitPriceByDate))]
    public void Calculate_OneKilogramOnDate_UsesPriceInEffect(DateOnly date, decimal expectedUnitPrice)
    {
        // Arrange
        var price = _schedule.GetEffectivePrice(date);
        var strategy = _factory.Create(_cherry, price);

        // Act
        var result = strategy.Calculate(1m);

        // Assert
        Assert.Equal(new Money(expectedUnitPrice), result.Total);
    }

    [Fact]
    public void Calculate_TwoKilogramsOnLaunchDay_StillGetsQuantityDiscountOnLaunchPrice()
    {
        // Arrange
        var price = _schedule.GetEffectivePrice(new DateOnly(2026, 12, 1));
        var strategy = _factory.Create(_cherry, price);

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Equal(new Money(18.00m), result.Subtotal);
        Assert.Equal(new Money(1.80m), Assert.Single(result.Discounts).Amount);
        Assert.Equal(new Money(16.20m), result.Total);
    }
}
