using Origin.FruitShop.ConsoleApp.Tests.Fakes;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

public sealed class NewOrderCommandTests
{
    [Fact]
    public async Task ExecuteAsync_HappyPathOrder_PrintsItemisedReceipt()
    {
        // Arrange
        string[] input = ["1", "1", "1.5", "2", "6", "3", "2.5", "done", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Pricing date: Thursday 3 December 2026", io.Output, StringComparison.Ordinal);
        Assert.Contains("1.5 kg @ $2.00 per kg", io.Output, StringComparison.Ordinal);
        Assert.Contains("6 item(s) @ $0.30 per item", io.Output, StringComparison.Ordinal);
        Assert.Contains("-$1.25", io.Output, StringComparison.Ordinal);
        Assert.Contains("$16.05", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_PriceList_ShowsTodaysPriceAndUnit()
    {
        // Arrange
        string[] input = ["1", "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("2. Banana, $0.30 per item", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_InvalidInput_RepromptsAndCompletesOrder()
    {
        // Arrange
        string[] input = ["1", "abc", "9", "2", "1.5", "-1", "1,5", "6", "done", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter one of the numbers listed, 'done' or 'cancel'.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a whole number greater than zero.", io.Output, StringComparison.Ordinal);
        Assert.Contains("$1.80", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_SameFruitTwice_MergesIntoOneLine()
    {
        // Arrange
        string[] input = ["1", "3", "1", "3", "1", "done", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("2 kg @ $5.00 per kg", io.Output, StringComparison.Ordinal);
        Assert.Contains("$9.00", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_CancelAtFruitPrompt_AbandonsOrderWithoutReceipt()
    {
        // Arrange
        string[] input = ["1", "1", "1.5", "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Order cancelled.", io.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("--- Receipt ---", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_CancelAtQuantityPrompt_AbandonsOrder()
    {
        // Arrange
        string[] input = ["1", "1", "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Order cancelled.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_DoneWithNoLines_PrintsZeroTotal()
    {
        // Arrange
        string[] input = ["1", "done", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("No items.", io.Output, StringComparison.Ordinal);
        Assert.Contains("$0.00", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_DateBeforeAnyPrices_OffersNoFruit()
    {
        // Arrange
        var beforeTrading = new DateTimeOffset(2025, 6, 1, 0, 0, 0, TimeSpan.Zero);

        // Act
        var io = await ConsoleTestApp.RunAtAsync(beforeTrading, "1", "done", "5");

        // Assert
        Assert.DoesNotContain("Banana,", io.Output, StringComparison.Ordinal);
    }
}
