using Origin.FruitShop.ConsoleApp.Tests.Fakes;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

/// <summary>Proves the running application stays usable when a user types numbers far beyond anything sensible.</summary>
public sealed class OversizedInputTests
{
    private const string LargestDecimal = "79228162514264337593543950335";

    private static readonly string _beyondDouble = "1" + new string('0', 400);

    [Fact]
    public async Task NewOrder_QuantityLargerThanADouble_RepromptsAndCompletesOrder()
    {
        // Arrange
        string[] input = ["1", "1", _beyondDouble, "1.5", "done", "4"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter a number greater than zero.", io.Output, StringComparison.Ordinal);
        Assert.Contains("$3.00", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task NewOrder_QuantityTooLargeToPrice_ShowsFriendlyMessageAndKeepsRunning()
    {
        // Arrange
        string[] input = ["1", "3", LargestDecimal, "done", "4"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Sorry, that could not be done. That amount is too large", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task NewOrder_MergedQuantityTooLarge_ShowsFriendlyMessageAndKeepsRunning()
    {
        // Arrange
        string[] input = ["1", "1", LargestDecimal, "1", LargestDecimal, "4"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("The combined quantity is too large.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ChangePrice_PriceLargerThanADouble_Reprompts()
    {
        // Arrange
        string[] input = ["2", "1", _beyondDouble, "cancel", "4"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter a price of zero or more", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task NewOrder_AfterEnormousPriceIsSaved_ShowsFriendlyMessageAndKeepsRunning()
    {
        // Arrange
        string[] input = ["2", "1", LargestDecimal, "1", "", "", "Typing error", "y", "1", "1", "2", "done", "4"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Sorry, that could not be done. That amount is too large", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task MainMenu_OptionLargerThanADouble_IsReportedAsUnknown()
    {
        // Arrange
        string[] input = [_beyondDouble, "4"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("That is not a menu option.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }
}
