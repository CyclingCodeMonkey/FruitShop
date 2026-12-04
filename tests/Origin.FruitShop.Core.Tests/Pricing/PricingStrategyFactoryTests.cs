using NSubstitute;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;
using Origin.FruitShop.Core.Tests.Builders;

namespace Origin.FruitShop.Core.Tests.Pricing;

public sealed class PricingStrategyFactoryTests
{
    private static readonly DiscountRuleDefinition _cherryRule = new(DiscountType.QuantityThreshold, 2m, 10m, true);

    private static PricingStrategyFactory CreateRealFactory() => new(
        [new PerKgPricingStrategyProvider(), new PerItemPricingStrategyProvider()],
        [new QuantityThresholdDiscountDecoratorProvider()]);

    private static IBasePricingStrategyProvider FakeBaseProvider(PricingMethod method, IPricingStrategy produces)
    {
        var provider = Substitute.For<IBasePricingStrategyProvider>();
        provider.PricingMethod.Returns(method);
        provider.Create(Arg.Any<Money>()).Returns(produces);
        return provider;
    }

    private static IDiscountDecoratorProvider FakeDiscountProvider(DiscountType type)
    {
        var provider = Substitute.For<IDiscountDecoratorProvider>();
        provider.DiscountType.Returns(type);
        return provider;
    }

    [Fact]
    public void Create_FruitWithOneDiscount_WrapsBaseStrategyInDecorator()
    {
        // Arrange
        var baseStrategy = Substitute.For<IPricingStrategy>();
        var decorated = Substitute.For<IPricingStrategy>();
        var discountProvider = FakeDiscountProvider(DiscountType.QuantityThreshold);
        discountProvider.Decorate(baseStrategy, _cherryRule).Returns(decorated);
        var factory = new PricingStrategyFactory([FakeBaseProvider(PricingMethod.PerKg, baseStrategy)], [discountProvider]);
        var fruit = new FruitDefinition("cherry", "Cherry", [_cherryRule]);
        var price = new FruitPriceBuilder().PerKg().Build();

        // Act
        var strategy = factory.Create(fruit, price);

        // Assert
        Assert.Same(decorated, strategy);
    }

    [Fact]
    public void Create_FruitWithTwoDiscounts_StacksDecoratorsInRuleOrder()
    {
        // Arrange
        var baseStrategy = Substitute.For<IPricingStrategy>();
        var firstWrap = Substitute.For<IPricingStrategy>();
        var secondWrap = Substitute.For<IPricingStrategy>();
        var secondRule = _cherryRule with { Threshold = 5m };
        var discountProvider = FakeDiscountProvider(DiscountType.QuantityThreshold);
        discountProvider.Decorate(baseStrategy, _cherryRule).Returns(firstWrap);
        discountProvider.Decorate(firstWrap, secondRule).Returns(secondWrap);
        var factory = new PricingStrategyFactory([FakeBaseProvider(PricingMethod.PerKg, baseStrategy)], [discountProvider]);
        var fruit = new FruitDefinition("cherry", "Cherry", [_cherryRule, secondRule]);

        // Act
        var strategy = factory.Create(fruit, new FruitPriceBuilder().PerKg().Build());

        // Assert
        Assert.Same(secondWrap, strategy);
    }

    [Fact]
    public void Create_FruitWithoutDiscounts_ReturnsBaseStrategyUnwrapped()
    {
        // Arrange
        var baseStrategy = Substitute.For<IPricingStrategy>();
        var factory = new PricingStrategyFactory([FakeBaseProvider(PricingMethod.PerItem, baseStrategy)], []);
        var fruit = new FruitDefinition("banana", "Banana");
        var price = new FruitPriceBuilder().ForFruit("banana").PerItem().Priced(0.30m).Build();

        // Act
        var strategy = factory.Create(fruit, price);

        // Assert
        Assert.Same(baseStrategy, strategy);
    }

    [Fact]
    public void Create_PriceMethodSelectsProvider_PassesBasePriceToProvider()
    {
        // Arrange
        var baseStrategy = Substitute.For<IPricingStrategy>();
        var perKg = FakeBaseProvider(PricingMethod.PerKg, Substitute.For<IPricingStrategy>());
        var perItem = FakeBaseProvider(PricingMethod.PerItem, baseStrategy);
        var factory = new PricingStrategyFactory([perKg, perItem], []);
        var fruit = new FruitDefinition("banana", "Banana");
        var price = new FruitPriceBuilder().ForFruit("banana").PerItem().Priced(0.30m).Build();

        // Act
        var strategy = factory.Create(fruit, price);

        // Assert
        Assert.Same(baseStrategy, strategy);
        perItem.Received(1).Create(new Money(0.30m));
        perKg.DidNotReceive().Create(Arg.Any<Money>());
    }

    [Fact]
    public void Create_RealProvidersForCherry_AppliesDiscountAtTwoKilograms()
    {
        // Arrange
        var factory = CreateRealFactory();
        var fruit = new FruitDefinition("cherry", "Cherry", [_cherryRule]);
        var price = new FruitPriceBuilder().PerKg().Priced(5.00m).Build();

        // Act
        var result = factory.Create(fruit, price).Calculate(2m);

        // Assert
        Assert.Equal(new Money(9.00m), result.Total);
    }

    [Fact]
    public void Create_RealProvidersForBanana_PricesPerItem()
    {
        // Arrange
        var factory = CreateRealFactory();
        var fruit = new FruitDefinition("banana", "Banana");
        var price = new FruitPriceBuilder().ForFruit("banana").PerItem().Priced(0.30m).Build();

        // Act
        var result = factory.Create(fruit, price).Calculate(6m);

        // Assert
        Assert.Equal(new Money(1.80m), result.Total);
    }

    [Fact]
    public void Create_UnsupportedPricingMethod_Throws()
    {
        // Arrange
        var factory = new PricingStrategyFactory([new PerKgPricingStrategyProvider()], []);
        var fruit = new FruitDefinition("banana", "Banana");
        var price = new FruitPriceBuilder().ForFruit("banana").PerItem().Build();

        // Act
        var act = () => factory.Create(fruit, price);

        // Assert
        Assert.Throws<UnsupportedPricingMethodException>(act);
    }

    [Fact]
    public void Create_UnsupportedDiscountType_Throws()
    {
        // Arrange
        var factory = new PricingStrategyFactory([new PerKgPricingStrategyProvider()], []);
        var fruit = new FruitDefinition("cherry", "Cherry", [_cherryRule]);
        var price = new FruitPriceBuilder().PerKg().Build();

        // Act
        var act = () => factory.Create(fruit, price);

        // Assert
        Assert.Throws<UnsupportedDiscountTypeException>(act);
    }

    [Fact]
    public void Create_PriceForDifferentFruit_Throws()
    {
        // Arrange
        var factory = CreateRealFactory();
        var fruit = new FruitDefinition("apple", "Apple");
        var price = new FruitPriceBuilder().ForFruit("cherry").Build();

        // Act
        var act = () => factory.Create(fruit, price);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_DuplicateBaseProviders_Throws()
    {
        // Arrange
        var providers = new IBasePricingStrategyProvider[] { new PerKgPricingStrategyProvider(), new PerKgPricingStrategyProvider() };

        // Act
        var act = () => new PricingStrategyFactory(providers, []);

        // Assert
        Assert.Throws<DuplicateProviderException>(act);
    }

    [Fact]
    public void Constructor_DuplicateDiscountProviders_Throws()
    {
        // Arrange
        var providers = new IDiscountDecoratorProvider[]
        {
            new QuantityThresholdDiscountDecoratorProvider(),
            new QuantityThresholdDiscountDecoratorProvider(),
        };

        // Act
        var act = () => new PricingStrategyFactory([], providers);

        // Assert
        Assert.Throws<DuplicateProviderException>(act);
    }
}
