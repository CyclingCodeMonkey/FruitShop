using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Orders;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.ConsoleApp.Tests.Formatting;

public sealed class ReceiptFormatterTests
{
    private static OrderPriceResult CherryResult() => new(
        new DateOnly(2026, 12, 1),
        [
            new PricedOrderLine(
                "Cherry",
                2m,
                new Money(9.00m),
                PricingMethod.PerKg,
                "Season launch",
                new Money(18.00m),
                [new AppliedDiscount("10% off for quantities of 2 or more", new Money(1.80m))],
                new Money(16.20m)),
        ]);

    [Fact]
    public void Format_DiscountedLine_ShowsDateQuantityPriceDiscountAndTotals()
    {
        // Arrange
        var formatter = new ReceiptFormatter();

        // Act
        var receipt = formatter.Format(CherryResult());

        // Assert
        Assert.Contains("Pricing date: Tuesday 1 December 2026", receipt, StringComparison.Ordinal);
        Assert.Contains("2 kg @ $9.00 per kg", receipt, StringComparison.Ordinal);
        Assert.Contains("$18.00", receipt, StringComparison.Ordinal);
        Assert.Contains("10% off for quantities of 2 or more", receipt, StringComparison.Ordinal);
        Assert.Contains("-$1.80", receipt, StringComparison.Ordinal);
        Assert.Contains("TOTAL", receipt, StringComparison.Ordinal);
        Assert.Contains("$16.20", receipt, StringComparison.Ordinal);
    }

    [Fact]
    public void Format_EmptyOrder_ShowsNoItemsAndZeroTotal()
    {
        // Arrange
        var formatter = new ReceiptFormatter();

        // Act
        var receipt = formatter.Format(new OrderPriceResult(new DateOnly(2026, 12, 1), []));

        // Assert
        Assert.Contains("No items.", receipt, StringComparison.Ordinal);
        Assert.Contains("$0.00", receipt, StringComparison.Ordinal);
    }

    [Fact]
    public void Format_NullResult_Throws()
    {
        // Arrange
        var formatter = new ReceiptFormatter();

        // Act
        var act = () => formatter.Format(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
