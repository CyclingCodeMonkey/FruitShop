using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.Core.Tests.Catalogue;

public sealed class FruitNameTests
{
    [Theory]
    [InlineData("Apple", "Apple")]
    [InlineData("  Apple  ", "Apple")]
    [InlineData("Green    Apple", "Green Apple")]
    [InlineData("\tGreen \t Apple ", "Green Apple")]
    [InlineData("   ", "")]
    public void Normalise_ExtraWhiteSpace_IsTrimmedAndCollapsed(string typed, string expected)
    {
        // Arrange
        var name = typed;

        // Act
        var normalised = FruitName.Normalise(name);

        // Assert
        Assert.Equal(expected, normalised);
    }

    [Theory]
    [InlineData("Apple", "apple")]
    [InlineData("Apple", "  APPLE ")]
    [InlineData("Green Apple", "green    apple")]
    [InlineData("Apple", "Apples")]
    [InlineData("Apples", "Apple")]
    [InlineData("Mango", "Mangoes")]
    [InlineData("Peach", "peaches")]
    [InlineData("Radish", "Radishes")]
    [InlineData("Cherry", "Cherries")]
    [InlineData("CHERRIES", "cherry")]
    [InlineData("Green Apple", "Green Apples")]
    public void IsSameFruit_CaseSpacingOrRegularPlural_ReturnsTrue(string first, string second)
    {
        // Arrange
        var names = (first, second);

        // Act
        var same = FruitName.IsSameFruit(names.first, names.second);

        // Assert
        Assert.True(same);
    }

    [Theory]
    [InlineData("Apple", "Banana")]
    [InlineData("Apple", "Pineapple")]
    [InlineData("Apple", "Green Apple")]
    [InlineData("Greenapple", "Green Apple")]
    [InlineData("Lim", "Limes")]
    [InlineData("Apple", "Appless")]
    public void IsSameFruit_DifferentFruit_ReturnsFalse(string first, string second)
    {
        // Arrange
        var names = (first, second);

        // Act
        var same = FruitName.IsSameFruit(names.first, names.second);

        // Assert
        Assert.False(same);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("A", false)]
    [InlineData("1 2 3", false)]
    [InlineData("A9", false)]
    [InlineData("Ug", true)]
    [InlineData("A B", true)]
    [InlineData("Apple", true)]
    public void HasEnoughLetters_Name_RequiresAtLeastTwoLetters(string name, bool expected)
    {
        // Arrange
        var typed = name;

        // Act
        var enough = FruitName.HasEnoughLetters(typed);

        // Assert
        Assert.Equal(expected, enough);
    }

    [Fact]
    public void HasEnoughLetters_Null_Throws()
    {
        // Arrange
        string? missing = null;

        // Act
        Func<object> act = () => FruitName.HasEnoughLetters(missing!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Normalise_Null_Throws()
    {
        // Arrange
        string? missing = null;

        // Act
        var act = () => FruitName.Normalise(missing!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }
}
