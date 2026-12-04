using Origin.FruitShop.ConsoleApp.Tests.Fakes;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

public sealed class ViewPriceHistoryCommandTests
{
    [Fact]
    public async Task ExecuteAsync_SeededFruit_ShowsBaselineMarkedAsCurrent()
    {
        // Arrange
        string[] input = ["3", "2", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Price history for Banana", io.Output, StringComparison.Ordinal);
        Assert.Contains("* 01/01/2026", io.Output, StringComparison.Ordinal);
        Assert.Contains("Baseline price", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_Cancel_ReturnsToMenuWithoutHistory()
    {
        // Arrange
        string[] input = ["3", "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.DoesNotContain("Price history for", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }
}
