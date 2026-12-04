using Origin.FruitShop.ConsoleApp.Tests.Fakes;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

/// <summary>The strawberry offer from the seed data, ordered through the running console.</summary>
public sealed class StrawberryOrderTests
{
    [Theory]
    [InlineData("1", "$4.00")]
    [InlineData("2", "$7.00")]
    [InlineData("4", "$14.00")]
    public async Task ExecuteAsync_PunnetsOrdered_ReceiptShowsOfferTotal(string punnets, string expectedTotal)
    {
        // Arrange
        string[] input = ["1", "5", punnets, "done", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        var totalLine = Assert.Single(io.Output.Split(Environment.NewLine), line => line.StartsWith("TOTAL", StringComparison.Ordinal));
        Assert.EndsWith(" " + expectedTotal, totalLine, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteAsync_PunnetsAddedOneAtATime_CombineIntoTheOffer()
    {
        // Arrange
        string[] input = ["1", "5", "1", "5", "1", "done", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Multi-buy: 2 for $7.00", io.Output, StringComparison.Ordinal);
        Assert.Contains("-$1.00", io.Output, StringComparison.Ordinal);
    }
}
