using Origin.FruitShop.ConsoleApp.Tests.Fakes;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

public sealed class AddFruitCommandTests
{
    [Fact]
    public async Task ExecuteAsync_NewFruit_CanBeOrderedStraightAway()
    {
        // Arrange
        string[] input =
        [
            "4", "Mango", "2.50", "1", "", "n", "y",
            "1", "4", "2", "done",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Mango added.", io.Output, StringComparison.Ordinal);
        Assert.Contains("2 kg @ $2.50 per kg", io.Output, StringComparison.Ordinal);
        Assert.Contains("$5.00", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_WithDiscount_IsAppliedAtTheThreshold()
    {
        // Arrange
        string[] input =
        [
            "4", "Mango", "1.00", "2", "", "y", "1", "3", "50%", "y",
            "1", "4", "3", "done",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Mango: $1.00 per item from 03/12/2026, 50% off for quantities of 3 or more", io.Output, StringComparison.Ordinal);
        Assert.Contains("50% off for quantities of 3 or more", io.Output, StringComparison.Ordinal);
        Assert.Contains("-$1.50", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_WithMultiBuy_NewFruitIsSoldInBundles()
    {
        // Arrange
        string[] input =
        [
            "4", "Mango", "4.00", "2", "", "y", "2", "2", "7.00", "y",
            "1", "4", "5", "done",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Mango: $4.00 per item from 03/12/2026, 2 for $7.00", io.Output, StringComparison.Ordinal);
        Assert.Contains("Multi-buy: 2 for $7.00", io.Output, StringComparison.Ordinal);
        Assert.Contains("-$2.00", io.Output, StringComparison.Ordinal);
        Assert.Contains("$18.00", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_InvalidMultiBuyValues_RepromptsUntilValid()
    {
        // Arrange
        string[] input =
        [
            "4", "Mango", "4.00", "2", "", "y", "3", "2", "1", "2.5", "2", "8.00", "9.00", "7.999", "-1", "7.99", "y",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter one of the numbers listed.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a whole number of 2 or more.", io.Output, StringComparison.Ordinal);
        Assert.Contains("less than $8.00, the cost of buying 2 singly", io.Output, StringComparison.Ordinal);
        Assert.Contains("2 for $7.99", io.Output, StringComparison.Ordinal);
        Assert.Contains("Mango added.", io.Output, StringComparison.Ordinal);
        Assert.Equal(0, io.UnreadLines);
    }

    [Theory]
    [InlineData("1.00", "1")]
    [InlineData("0", "2")]
    public async Task ExecuteAsync_SoldByWeightOrFree_IsNotOfferedMultiBuy(string price, string method)
    {
        // Arrange
        string[] input = ["4", "Mango", price, method, "", "y", "3", "10", "y", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.DoesNotContain("Multi-buy", io.Output, StringComparison.Ordinal);
        Assert.Contains("Mango added.", io.Output, StringComparison.Ordinal);
        Assert.Equal(0, io.UnreadLines);
    }

    [Fact]
    public async Task ExecuteAsync_FutureStartDate_IsListedInHistoryButNotYetOnSale()
    {
        // Arrange
        string[] input =
        [
            "4", "Mango", "2.50", "1", "10/12/2026", "n", "y",
            "1", "6", "cancel",
            "3", "4",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter one of the numbers listed, 'done' or 'cancel'.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Price history for Mango", io.Output, StringComparison.Ordinal);
        Assert.Contains("10/12/2026", io.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Apple")]
    [InlineData("  bANANA ")]
    [InlineData("Apples")]
    [InlineData("Cherries")]
    public async Task ExecuteAsync_DuplicateName_IsReportedAndAskedAgain(string duplicate)
    {
        // Arrange
        string[] input = ["4", duplicate, "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("is already sold as", io.Output, StringComparison.Ordinal);
        Assert.Contains("New fruit cancelled.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_SameFruitAddedTwice_SecondIsRejected()
    {
        // Arrange
        string[] input =
        [
            "4", "Blood Orange", "1.00", "2", "", "n", "y",
            "4", "blood    oranges", "cancel",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("'blood oranges' is already sold as 'Blood Orange'.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_InvalidValues_RepromptsUntilValid()
    {
        // Arrange
        string[] input =
        [
            "4", "", "123", "M", "Mango", "-1", "2.999", "2.50", "9", "1", "1/12/2026", "",
            "maybe", "y", "0", "2", "101", "10", "perhaps", "y",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Please enter a name containing at least 2 letters.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a price of zero or more", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a date of today or later", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a number above zero", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please enter a percentage above 0 and up to 100", io.Output, StringComparison.Ordinal);
        Assert.Contains("Please answer y or n.", io.Output, StringComparison.Ordinal);
        Assert.Contains("Mango added.", io.Output, StringComparison.Ordinal);
        Assert.Equal(0, io.UnreadLines);
    }

    [Theory]
    [InlineData("4", "cancel")]
    [InlineData("4", "Mango", "cancel")]
    [InlineData("4", "Mango", "1.00", "cancel")]
    [InlineData("4", "Mango", "1.00", "1", "cancel")]
    [InlineData("4", "Mango", "1.00", "1", "", "cancel")]
    [InlineData("4", "Mango", "1.00", "1", "", "y", "cancel")]
    [InlineData("4", "Mango", "1.00", "1", "", "y", "2", "cancel")]
    [InlineData("4", "Mango", "1.00", "1", "", "n", "cancel")]
    [InlineData("4", "Mango", "1.00", "1", "", "n", "n")]
    [InlineData("4", "Mango", "1.00", "2", "", "y", "cancel")]
    [InlineData("4", "Mango", "1.00", "2", "", "y", "2", "cancel")]
    [InlineData("4", "Mango", "1.00", "2", "", "y", "2", "2", "cancel")]
    [InlineData("4", "Mango", "1.00", "2", "", "y", "2", "2", "1.50", "n")]
    public async Task ExecuteAsync_AbandonedOrDeclined_AddsNothing(params string[] abandoned)
    {
        // Arrange
        string[] input = [.. abandoned, "3", "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("New fruit cancelled.", io.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("4. Mango", io.Output, StringComparison.Ordinal);
        Assert.Equal(0, io.UnreadLines);
    }
}
