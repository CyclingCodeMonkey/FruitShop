using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.Core.Tests.Catalogue;

public sealed class FruitDefinitionTests
{
    [Fact]
    public void Constructor_NoDiscountRules_DefaultsToEmptyList()
    {
        // Arrange
        const string name = "Apple";

        // Act
        var fruit = new FruitDefinition("apple", name);

        // Assert
        Assert.Empty(fruit.DiscountRules);
    }

    [Fact]
    public void Constructor_WithDiscountRule_ExposesRule()
    {
        // Arrange
        var rule = new DiscountRuleDefinition(DiscountType.QuantityThreshold, 2m, 10m, true);

        // Act
        var fruit = new FruitDefinition("cherry", "Cherry", [rule]);

        // Assert
        Assert.Same(rule, Assert.Single(fruit.DiscountRules));
    }

    [Theory]
    [InlineData("", "Apple")]
    [InlineData("  ", "Apple")]
    [InlineData("apple", "")]
    [InlineData("apple", " ")]
    public void Constructor_BlankIdOrName_Throws(string id, string name)
    {
        // Arrange
        var noDiscounts = Array.Empty<DiscountRuleDefinition>();

        // Act
        var act = () => new FruitDefinition(id, name, noDiscounts);

        // Assert
        Assert.ThrowsAny<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_NullName_Throws()
    {
        // Arrange
        const string id = "apple";

        // Act
        var act = () => new FruitDefinition(id, null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
