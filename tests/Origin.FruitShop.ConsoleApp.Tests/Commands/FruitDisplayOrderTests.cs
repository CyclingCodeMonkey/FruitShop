using NSubstitute;
using Origin.FruitShop.ConsoleApp.Commands;
using Origin.FruitShop.ConsoleApp.Tests.Fakes;
using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

public sealed class FruitDisplayOrderTests
{
    private static IFruitRepository RepositoryHolding(params string[] names)
    {
        var repository = Substitute.For<IFruitRepository>();
        repository
            .GetAllAsync(Arg.Any<CancellationToken>())
            .Returns([.. names.Select(name => new FruitDefinition(name, name))]);
        return repository;
    }

    [Fact]
    public async Task GetAllForDisplayAsync_UnorderedMixedCaseNames_ReturnsAscendingIgnoringCase()
    {
        // Arrange
        var repository = RepositoryHolding("mango", "Banana", "apricot", "Cherry", "Apple");

        // Act
        var fruit = await repository.GetAllForDisplayAsync(CancellationToken.None);

        // Assert
        Assert.Equal(["Apple", "apricot", "Banana", "Cherry", "mango"], fruit.Select(item => item.Name));
    }

    [Fact]
    public async Task GetAllForDisplayAsync_EmptyCatalogue_ReturnsEmptyList()
    {
        // Arrange
        var repository = RepositoryHolding();

        // Act
        var fruit = await repository.GetAllForDisplayAsync(CancellationToken.None);

        // Assert
        Assert.Empty(fruit);
    }

    [Fact]
    public async Task NewOrder_SeedFruit_AreListedAlphabetically()
    {
        // Arrange
        string[] input = ["1", "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        AssertInOrder(io.Output, "1. Apple,", "2. Banana,", "3. Cherry,", "4. Orange,", "5. Strawberry (punnet),");
    }

    [Fact]
    public async Task NewOrder_AfterFruitAreAdded_ListsThemInAlphabeticalPosition()
    {
        // Arrange
        string[] input =
        [
            "4", "Mango", "1.00", "1", "", "n", "y",
            "4", "apricot", "1.00", "1", "", "n", "y",
            "1", "cancel",
            "5",
        ];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        AssertInOrder(
            io.Output,
            "1. Apple,", "2. apricot,", "3. Banana,", "4. Cherry,", "5. Mango,", "6. Orange,", "7. Strawberry (punnet),");
    }

    [Theory]
    [InlineData("2")]
    [InlineData("3")]
    public async Task PriceMenus_AfterFruitIsAdded_ListItInAlphabeticalPosition(string menuOption)
    {
        // Arrange
        string[] input = ["4", "Mango", "1.00", "1", "", "n", "y", menuOption, "cancel", "5"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        AssertInOrder(io.Output, "1. Apple", "2. Banana", "3. Cherry", "4. Mango", "5. Orange", "6. Strawberry (punnet)");
    }

    // Looks for the lines as one consecutive block, so neither the order nor the numbering can drift.
    private static void AssertInOrder(string output, params string[] expectedLineStarts)
    {
        var lines = output.Split(Environment.NewLine);
        var start = Array.FindLastIndex(lines, line => line.Contains(expectedLineStarts[0], StringComparison.Ordinal));

        Assert.True(start >= 0, $"'{expectedLineStarts[0]}' was not listed.");
        Assert.All(
            expectedLineStarts.Select((expected, offset) => (expected, line: lines[start + offset])),
            pair => Assert.Contains(pair.expected, pair.line, StringComparison.Ordinal));
    }
}
