using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Tests.Pricing.Schedules;

public sealed class ShopOptionsValidatorTests
{
    [Fact]
    public void Validate_DefaultOptions_Succeeds()
    {
        // Arrange
        var validator = new ShopOptionsValidator();

        // Act
        var result = validator.Validate(null, new ShopOptions());

        // Assert
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_UnknownTimeZone_Fails()
    {
        // Arrange
        var validator = new ShopOptionsValidator();

        // Act
        var result = validator.Validate(null, new ShopOptions { TimeZoneId = "Not/AZone" });

        // Assert
        Assert.True(result.Failed);
    }

    [Fact]
    public void Validate_BlankTimeZone_Fails()
    {
        // Arrange
        var validator = new ShopOptionsValidator();

        // Act
        var result = validator.Validate(null, new ShopOptions { TimeZoneId = " " });

        // Assert
        Assert.True(result.Failed);
    }
}
