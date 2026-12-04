using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Tests.Formatting;

public sealed class PriceHistoryFormatterTests
{
    private static readonly PriceSchedule _cherry = new(
        "cherry",
        [
            new FruitPrice("cherry", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 11), new Money(9.00m), PricingMethod.PerKg, "Season launch"),
            new FruitPrice("cherry", new DateOnly(2026, 1, 1), null, new Money(5.00m), PricingMethod.PerKg, "Baseline price"),
        ]);

    [Fact]
    public void Format_Entries_AreListedInDateOrderWithCurrentOneMarked()
    {
        // Arrange
        var formatter = new PriceHistoryFormatter();

        // Act
        var history = formatter.Format("Cherry", _cherry, new DateOnly(2026, 12, 3));

        // Assert
        Assert.Contains("* 01/12/2026  11/12/2026  $9.00 per kg", history, StringComparison.Ordinal);
        Assert.Contains("  01/01/2026  open        $5.00 per kg", history, StringComparison.Ordinal);
        Assert.True(history.IndexOf("01/01/2026", StringComparison.Ordinal) < history.IndexOf("01/12/2026", StringComparison.Ordinal));
    }

    [Fact]
    public void Format_NothingInEffectToday_MarksNoEntry()
    {
        // Arrange
        var formatter = new PriceHistoryFormatter();

        // Act
        var history = formatter.Format("Cherry", _cherry, new DateOnly(2025, 6, 1));

        // Assert
        Assert.DoesNotContain("* 0", history, StringComparison.Ordinal);
    }

    [Fact]
    public void Format_EmptySchedule_SaysNoPrices()
    {
        // Arrange
        var formatter = new PriceHistoryFormatter();

        // Act
        var history = formatter.Format("Durian", new PriceSchedule("durian"), new DateOnly(2026, 12, 3));

        // Assert
        Assert.Contains("No prices recorded.", history, StringComparison.Ordinal);
    }
}
