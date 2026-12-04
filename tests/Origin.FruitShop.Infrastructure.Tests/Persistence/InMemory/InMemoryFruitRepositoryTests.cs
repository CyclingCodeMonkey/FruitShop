using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Infrastructure.Persistence.InMemory;

namespace Origin.FruitShop.Infrastructure.Tests.Persistence.InMemory;

public sealed class InMemoryFruitRepositoryTests
{
    private static InMemoryFruitRepository CreateSeeded() => new(SeedData.Fruit);

    [Fact]
    public async Task GetAllAsync_SeededRepository_ReturnsSeedFruitInOrder()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var all = await repository.GetAllAsync();

        // Assert
        Assert.Equal(["Apple", "Banana", "Orange", "Cherry", "Strawberry (punnet)"], all.Select(fruit => fruit.Name));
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

    [Fact]
    public async Task GetByNameAsync_StrawberryPunnet_CarriesTwoForSevenDollarsFromSeedData()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var strawberry = await repository.GetByNameAsync("Strawberry (punnet)");

        // Assert
        var rule = Assert.Single(Assert.IsType<FruitDefinition>(strawberry).DiscountRules);
        Assert.Equal(DiscountRuleDefinition.MultiBuy(2, 7.00m), rule);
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
    public async Task AddAsync_NewFruit_CanBeFoundAndIsListedLast()
    {
        // Arrange
        var repository = CreateSeeded();
        var mango = new FruitDefinition("mango", "Mango");

        // Act
        await repository.AddAsync(mango);

        // Assert
        Assert.Same(mango, await repository.GetByNameAsync("mango"));
        Assert.Same(mango, (await repository.GetAllAsync())[^1]);
    }

    [Theory]
    [InlineData("Apple")]
    [InlineData(" APPLE ")]
    [InlineData("Apples")]
    [InlineData("Cherries")]
    public async Task AddAsync_DuplicateName_ThrowsAndLeavesCatalogueUnchanged(string name)
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var act = () => repository.AddAsync(new FruitDefinition("new-id", name));

        // Assert
        await Assert.ThrowsAsync<DuplicateFruitException>(act);
        Assert.Equal(SeedData.Fruit.Count, (await repository.GetAllAsync()).Count);
    }

    [Fact]
    public async Task AddAsync_DuplicateIdentifier_Throws()
    {
        // Arrange
        var repository = CreateSeeded();

        // Act
        var act = () => repository.AddAsync(new FruitDefinition(SeedData.AppleId, "Mango"));

        // Assert
        await Assert.ThrowsAsync<DuplicateFruitException>(act);
    }

    [Fact]
    public async Task AddAsync_ConcurrentSameName_OnlyOneSucceeds()
    {
        // Arrange
        var repository = CreateSeeded();
        var attempts = Enumerable.Range(0, 50)
            .Select(number => new FruitDefinition($"mango-{number}", "Mango"))
            .ToArray();

        // Act
        var tasks = attempts.Select(fruit => Task.Run(() => repository.AddAsync(fruit))).ToArray();
        await Task.WhenAll(tasks).ContinueWith(_ => { }, TaskScheduler.Default);

        // Assert
        _ = Assert.Single(tasks, task => task.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task AddAsync_AlreadyCancelled_AddsNothing()
    {
        // Arrange
        var repository = CreateSeeded();
        var cancelled = new CancellationToken(canceled: true);

        // Act
        var act = () => repository.AddAsync(new FruitDefinition("mango", "Mango"), cancelled);

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(act);
        Assert.Null(await repository.GetByNameAsync("Mango"));
    }

    [Fact]
    public async Task GetAllAsync_FruitAddedAfterwards_EarlierListIsUnchanged()
    {
        // Arrange
        var repository = CreateSeeded();
        var before = await repository.GetAllAsync();

        // Act
        await repository.AddAsync(new FruitDefinition("mango", "Mango"));

        // Assert
        Assert.Equal(SeedData.Fruit.Count, before.Count);
    }

    [Fact]
    public void Constructor_DuplicateSeedNames_Throws()
    {
        // Arrange
        FruitDefinition[] seed = [new("one", "Apple"), new("two", "apple")];

        // Act
        var act = () => new InMemoryFruitRepository(seed);

        // Assert
        Assert.Throws<DuplicateFruitException>(act);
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
