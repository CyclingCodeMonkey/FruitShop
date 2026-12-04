using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Infrastructure.Persistence.InMemory;

namespace Origin.FruitShop.Infrastructure.Tests.Persistence.InMemory;

public sealed class InMemoryFruitRepositoryTests
{
    private static InMemoryFruitRepository CreateSeeded() => new(SeedData.Fruit);

    [Fact]
    public async Task GetAllAsync_SeededRepository_ReturnsAppleBananaAndCherry()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var all = await repository.GetAllAsync();

        // Assert
        Assert.Equal(["Apple", "Banana", "Cherry"], all.Select(fruit => fruit.Name));
    }

    [Fact]
    public async Task GetByNameAsync_Cherry_CarriesTheInclusiveTenPercentRuleFromSeedData()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var cherry = await repository.GetByNameAsync("Cherry");

        // Assert
        var rule = Assert.Single(Assert.IsType<FruitDefinition>(cherry).DiscountRules);
        Assert.Equal(DiscountType.QuantityThreshold, rule.Type);
        Assert.Equal(2m, rule.Threshold);
        Assert.Equal(10m, rule.PercentageOff);
        Assert.True(rule.Inclusive);
    }

    [Theory]
    [InlineData("apple")]
    [InlineData("APPLE")]
    [InlineData("  Apple ")]
    public async Task GetByNameAsync_DifferentCasingOrPadding_FindsFruit(string name)
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var fruit = await repository.GetByNameAsync(name);

        // Assert
        Assert.Equal(SeedData.AppleId, fruit?.Id);
    }

    [Fact]
    public async Task GetByNameAsync_UnknownName_ReturnsNull()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var fruit = await repository.GetByNameAsync("Durian");

        // Assert
        Assert.Null(fruit);
    }

    [Fact]
    public async Task GetByNameAsync_BlankName_Throws()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var act = () => repository.GetByNameAsync(" ");

        // Assert
        await Assert.ThrowsAnyAsync<ArgumentException>(act);
    }

    [Fact]
    public async Task GetByNamesAsync_MixedCaseNames_ReturnsAllKeyedCaseInsensitively()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var found = await repository.GetByNamesAsync(["apple", "CHERRY"]);

        // Assert
        Assert.Equal(2, found.Count);
        Assert.Equal(SeedData.AppleId, found["Apple"].Id);
        Assert.Equal(SeedData.CherryId, found["cherry"].Id);
    }

    [Fact]
    public async Task GetByNamesAsync_ContainsUnknownName_OmitsIt()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var found = await repository.GetByNamesAsync(["Apple", "Durian"]);

        // Assert
        Assert.Single(found);
        Assert.False(found.ContainsKey("Durian"));
    }

    [Fact]
    public async Task GetByNamesAsync_RepeatedNames_ReturnsEachFruitOnce()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var found = await repository.GetByNamesAsync(["apple", "Apple"]);

        // Assert
        Assert.Single(found);
    }
}
