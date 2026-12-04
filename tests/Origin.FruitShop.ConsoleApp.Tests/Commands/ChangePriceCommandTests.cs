using Origin.FruitShop.ConsoleApp.Tests.Fakes;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

public sealed class ChangePriceCommandTests
{
    [Fact]
    public async Task ExecuteAsync_ChangeThenOrder_UsesNewPriceAndMethod()
    {
        // Arrange
        string[] input =
        [
            "2", "2", "3.99", "1", "", "", "Storm warning", "y",
            "1", "2", "1.5", "done",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Price change saved.", io.Output, StringComparison.Ordinal);
        Assert.Contains("1.5 kg @ $3.99 per kg", io.Output, StringComparison.Ordinal);
        Assert.Contains("$5.99", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_InvalidValues_RepromptsUntilValid()
    {
        // Arrange
        string[] input =
        [
            "2", "3", "-1", "abc", "9.00", "7", "1",
            "1/12/2026", "10/12/2026",
            "5/12/2026", "20/12/2026",
            "", "Season launch", "maybe", "y",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter a price of zero or more", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a date of today or later", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a date after the start date", io.Output, StringComparison.Ordinal);
        Assert.Contains("A reason is required.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please answer y or n.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Cherry: $9.00 per kg from 10/12/2026 until 20/12/2026 (Season launch)", io.Output, StringComparison.Ordinal);
        Assert.Contains("Price change saved.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_FreePriceThenOrder_ChargesNothingAndShowsNoDiscount()
    {
        // Arrange
        string[] input =
        [
            "2", "3", "0", "1", "", "", "Giveaway", "y",
            "1", "3", "2.5", "done",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("2.5 kg @ $0.00 per kg", io.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("% off", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_NotConfirmed_DoesNotSave()
    {
        // Arrange
        string[] input = ["2", "1", "4.00", "1", "", "", "Trial", "n", "3", "1", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Price change cancelled.", io.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("Price change saved.", io.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("2", "cancel")]
    [InlineData("2", "1", "cancel")]
    [InlineData("2", "1", "4.00", "cancel")]
    [InlineData("2", "1", "4.00", "1", "cancel")]
    [InlineData("2", "1", "4.00", "1", "", "cancel")]
    [InlineData("2", "1", "4.00", "1", "", "", "cancel")]
    [InlineData("2", "1", "4.00", "1", "", "", "Trial", "cancel")]
    public async Task ExecuteAsync_CancelAtAnyPrompt_DoesNotSave(params string[] input)
    {
        // Arrange
        var now = ConsoleTestApp.Now;

        // Act
        var io = await ConsoleTestApp.RunAtAsync(now, input);

        // Assert
        Assert.Contains("Price change cancelled.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_SecondChangeStartingSameDay_ShowsDomainErrorAsFriendlyMessage()
    {
        // Arrange
        string[] input =
        [
            "2", "1", "2.50", "1", "", "", "First", "y",
            "2", "1", "2.75", "1", "", "", "Second", "y",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Sorry, that could not be done.", io.Output, StringComparison.Ordinal);
        Assert.Contains("already has a price starting", io.Output, StringComparison.Ordinal);
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
    }
}
