using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;

namespace Origin.FruitShop.Core.Tests.Pricing.Discounts;

public sealed class MultiBuyDiscountDecoratorTests
{
    private static readonly DiscountRuleDefinition _twoForSeven = DiscountRuleDefinition.MultiBuy(2, 7.00m);

    private static MultiBuyDiscountDecorator Punnets(decimal unitPrice = 4.00m) =>
        new(new PerItemPricingStrategy(new Money(unitPrice)), _twoForSeven);

    public static TheoryData<decimal, decimal> PunnetTotals => new()
    {
        { 1m, 4.00m },
        { 2m, 7.00m },
        { 3m, 11.00m },
        { 4m, 14.00m },
        { 5m, 18.00m },
        { 100m, 350.00m },
    };

    [Theory]
    [MemberData(nameof(PunnetTotals))]
    public void Calculate_Punnets_ChargesBundlePriceForEachPairAndUnitPriceForTheRest(decimal punnets, decimal expected)
    {
        // Arrange
        var strategy = Punnets();

        // Act
        var result = strategy.Calculate(punnets);

        // Assert
        Assert.Equal(new Money(expected), result.Total);
    }

    [Fact]
    public void Calculate_OnePunnet_ListsNoDiscount()
    {
        // Arrange
        var strategy = Punnets();

        // Act
        var result = strategy.Calculate(1m);

        // Assert
        Assert.Empty(result.Discounts);
    }

    [Fact]
    public void Calculate_FourPunnets_ShowsOneDiscountDescribingTheOffer()
    {
        // Arrange
        var strategy = Punnets();

        // Act
        var result = strategy.Calculate(4m);

        // Assert
        var discount = Assert.Single(result.Discounts);
        Assert.Equal("Multi-buy: 2 for $7.00", discount.Description);
        Assert.Equal(new Money(2.00m), discount.Amount);
    }

    public static TheoryData<decimal> UnitPricesNotDearerThanTheBundle => new() { 3.50m, 3.00m, 0m };

    [Theory]
    [MemberData(nameof(UnitPricesNotDearerThanTheBundle))]
    public void Calculate_UnitPriceAlreadyAsCheapAsTheBundle_NeverRaisesThePrice(decimal unitPrice)
    {
        // Arrange
        var strategy = Punnets(unitPrice);

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Empty(result.Discounts);
        Assert.Equal(new Money(unitPrice * 2), result.Total);
    }

    [Fact]
    public void Calculate_PricedByWeight_AppliesNoDiscount()
    {
        // Arrange
        var strategy = new MultiBuyDiscountDecorator(new PerKgPricingStrategy(new Money(4.00m)), _twoForSeven);

        // Act
        var result = strategy.Calculate(2m);

        // Assert
        Assert.Empty(result.Discounts);
    }

    [Fact]
    public void Calculate_FractionalPunnet_ThrowsInvalidQuantity()
    {
        // Arrange
        var strategy = Punnets();

        // Act
        var act = () => strategy.Calculate(2.5m);

        // Assert
        Assert.Throws<InvalidQuantityException>(act);
    }

    [Fact]
    public void Calculate_CountTooLargeToPrice_ThrowsAmountTooLarge()
    {
        // Arrange
        var strategy = Punnets();

        // Act
        var act = () => strategy.Calculate(decimal.MaxValue);

        // Assert
        Assert.Throws<AmountTooLargeException>(act);
    }

    public static TheoryData<decimal, decimal> InvalidRuleValues => new()
    {
        { 1m, 7m },
        { 0m, 7m },
        { 2.5m, 7m },
        { 2m, -0.01m },
    };

    [Theory]
    [MemberData(nameof(InvalidRuleValues))]
    public void Constructor_InvalidRuleValues_Throws(decimal bundleSize, decimal bundlePrice)
    {
        // Arrange
        var rule = new DiscountRuleDefinition(DiscountType.MultiBuy, bundleSize, 0m, true) { BundlePrice = bundlePrice };

        // Act
        var act = () => new MultiBuyDiscountDecorator(new PerItemPricingStrategy(new Money(4m)), rule);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void Constructor_WrongRuleType_Throws()
    {
        // Arrange
        var rule = new DiscountRuleDefinition(DiscountType.QuantityThreshold, 2m, 10m, true);

        // Act
        var act = () => new MultiBuyDiscountDecorator(new PerItemPricingStrategy(new Money(4m)), rule);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Decorate_Provider_ReturnsMultiBuyDecorator()
    {
        // Arrange
        var provider = new MultiBuyDiscountDecoratorProvider();

        // Act
        var strategy = provider.Decorate(new PerItemPricingStrategy(new Money(4m)), _twoForSeven);

        // Assert
        Assert.IsType<MultiBuyDiscountDecorator>(strategy);
        Assert.Equal(DiscountType.MultiBuy, provider.DiscountType);
    }
}
