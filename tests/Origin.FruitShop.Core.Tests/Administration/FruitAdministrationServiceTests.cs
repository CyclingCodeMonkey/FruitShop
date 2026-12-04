using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Origin.FruitShop.Core.Administration;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Tests.Administration;

public sealed class FruitAdministrationServiceTests
{
    private static readonly DateOnly _today = new(2026, 12, 3);

    private readonly IFruitRepository _fruitRepository = Substitute.For<IFruitRepository>();
    private readonly IFruitWriter _fruitWriter = Substitute.For<IFruitWriter>();
    private readonly IFruitPriceWriter _priceWriter = Substitute.For<IFruitPriceWriter>();
    private readonly IPricingCalendar _calendar = Substitute.For<IPricingCalendar>();

    public FruitAdministrationServiceTests()
    {
        _calendar.GetPricingDate().Returns(_today);
        _fruitRepository
            .GetAllAsync(Arg.Any<CancellationToken>())
            .Returns([new FruitDefinition("apple", "Apple")]);
    }

    private FruitAdministrationService CreateService(ILogger<FruitAdministrationService>? logger = null) =>
        new(_fruitRepository, _fruitWriter, _priceWriter, _calendar, logger ?? NullLogger<FruitAdministrationService>.Instance);

    private static NewFruitRequest Request(
        string name = "Mango",
        decimal price = 2.50m,
        DateOnly? from = null,
        NewFruitDiscount? discount = null) =>
        new(name, price, PricingMethod.PerItem, from, discount);

    [Fact]
    public async Task AddFruitAsync_ValidRequest_WritesFruitAndReturnsIt()
    {
        // Arrange
        var service = CreateService();

        // Act
        var fruit = await service.AddFruitAsync(Request());

        // Assert
        Assert.Equal("Mango", fruit.Name);
        Assert.Empty(fruit.DiscountRules);
        await _fruitWriter.Received(1).AddAsync(fruit, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_ValidRequest_WritesOpenEndedPriceForTheNewFruit()
    {
        // Arrange
        var service = CreateService();
        FruitPrice? written = null;
        await _priceWriter.AddAsync(Arg.Do<FruitPrice>(price => written = price), Arg.Any<CancellationToken>());

        // Act
        var fruit = await service.AddFruitAsync(Request(from: new DateOnly(2026, 12, 10)));

        // Assert
        Assert.NotNull(written);
        Assert.Equal(fruit.Id, written.FruitId);
        Assert.Equal(new Money(2.50m), written.BasePrice);
        Assert.Equal(PricingMethod.PerItem, written.PricingMethod);
        Assert.Equal(new DateOnly(2026, 12, 10), written.EffectiveFrom);
        Assert.Null(written.EffectiveTo);
    }

    [Fact]
    public async Task AddFruitAsync_NoStartDate_PriceStartsToday()
    {
        // Arrange
        var service = CreateService();

        // Act
        await service.AddFruitAsync(Request());

        // Assert
        await _priceWriter.Received(1).AddAsync(
            Arg.Is<FruitPrice>(price => price.EffectiveFrom == _today),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_TwoFruit_GetDifferentIdentifiers()
    {
        // Arrange
        var service = CreateService();
        var first = await service.AddFruitAsync(Request(name: "Mango"));

        // Act
        var second = await service.AddFruitAsync(Request(name: "Kiwi"));

        // Assert
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task AddFruitAsync_NameWithExtraSpaces_IsStoredTidied()
    {
        // Arrange
        var service = CreateService();

        // Act
        var fruit = await service.AddFruitAsync(Request(name: "  Blood    Orange "));

        // Assert
        Assert.Equal("Blood Orange", fruit.Name);
    }

    [Theory]
    [InlineData("Apple")]
    [InlineData("  aPPle ")]
    [InlineData("Apples")]
    public async Task AddFruitAsync_DuplicateName_ThrowsAndWritesNothing(string name)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(name: name));

        // Assert
        await Assert.ThrowsAsync<DuplicateFruitException>(act);
        await _fruitWriter.DidNotReceive().AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>());
        await _priceWriter.DidNotReceive().AddAsync(Arg.Any<FruitPrice>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_WriterReportsDuplicate_WritesNoPrice()
    {
        // Arrange
        _fruitWriter
            .AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new DuplicateFruitException("Added by someone else."));
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request());

        // Assert
        await Assert.ThrowsAsync<DuplicateFruitException>(act);
        await _priceWriter.DidNotReceive().AddAsync(Arg.Any<FruitPrice>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123")]
    [InlineData("---")]
    [InlineData("A")]
    [InlineData("  a  ")]
    [InlineData("A1")]
    [InlineData("7-b!")]
    public async Task AddFruitAsync_NameWithFewerThanTwoLetters_ThrowsInvalidFruit(string name)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(name: name));

        // Assert
        await Assert.ThrowsAsync<InvalidFruitException>(act);
        await _fruitWriter.DidNotReceive().AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("Ug")]
    [InlineData("A B")]
    [InlineData("a1b")]
    public async Task AddFruitAsync_NameWithTwoLetters_IsAccepted(string name)
    {
        // Arrange
        var service = CreateService();

        // Act
        var fruit = await service.AddFruitAsync(Request(name: name));

        // Assert
        Assert.Equal(name, fruit.Name);
    }

    public static TheoryData<decimal> UnacceptablePrices => new() { -0.01m, 2.999m, decimal.MinValue };

    [Theory]
    [MemberData(nameof(UnacceptablePrices))]
    public async Task AddFruitAsync_UnacceptablePrice_ThrowsAndWritesNothing(decimal price)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(price: price));

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
        await _fruitWriter.DidNotReceive().AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_ZeroPrice_IsAccepted()
    {
        // Arrange
        var service = CreateService();

        // Act
        await service.AddFruitAsync(Request(price: 0m));

        // Assert
        await _priceWriter.Received(1).AddAsync(
            Arg.Is<FruitPrice>(price => price.BasePrice == Money.Zero),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_StartDateBeforeToday_ThrowsAndWritesNothing()
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(from: _today.AddDays(-1)));

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
        await _fruitWriter.DidNotReceive().AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_WithDiscount_AttachesInclusiveThresholdRule()
    {
        // Arrange
        var service = CreateService();

        // Act
        var fruit = await service.AddFruitAsync(Request(discount: new NewPercentageDiscount(3m, 15m)));

        // Assert
        Assert.Equal(
            new DiscountRuleDefinition(DiscountType.QuantityThreshold, 3m, 15m, true),
            Assert.Single(fruit.DiscountRules));
    }

    public static TheoryData<decimal, decimal> AcceptableDiscounts => new()
    {
        { 0.01m, 0.01m },
        { 2.5m, 100m },
    };

    [Theory]
    [MemberData(nameof(AcceptableDiscounts))]
    public async Task AddFruitAsync_DiscountAtLimits_IsAccepted(decimal threshold, decimal percentageOff)
    {
        // Arrange
        var service = CreateService();

        // Act
        var fruit = await service.AddFruitAsync(Request(discount: new NewPercentageDiscount(threshold, percentageOff)));

        // Assert
        Assert.Single(fruit.DiscountRules);
    }

    public static TheoryData<decimal, decimal> UnacceptableDiscounts => new()
    {
        { 0m, 10m },
        { -1m, 10m },
        { 1.001m, 10m },
        { 2m, 0m },
        { 2m, -5m },
        { 2m, 100.01m },
        { 2m, 10.005m },
    };

    [Theory]
    [MemberData(nameof(UnacceptableDiscounts))]
    public async Task AddFruitAsync_UnacceptableDiscount_ThrowsAndWritesNothing(decimal threshold, decimal percentageOff)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(discount: new NewPercentageDiscount(threshold, percentageOff)));

        // Assert
        await Assert.ThrowsAsync<InvalidFruitException>(act);
        await _fruitWriter.DidNotReceive().AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>());
    }

    public static TheoryData<int, decimal> AcceptableMultiBuys => new()
    {
        { 2, 4.99m },
        { 3, 7.00m },
        { 2, 0m },
    };

    [Theory]
    [MemberData(nameof(AcceptableMultiBuys))]
    public async Task AddFruitAsync_MultiBuyThatSaves_AttachesMultiBuyRule(int bundleSize, decimal bundlePrice)
    {
        // Arrange
        var service = CreateService();

        // Act
        var fruit = await service.AddFruitAsync(Request(discount: new NewMultiBuyDiscount(bundleSize, bundlePrice)));

        // Assert
        Assert.Equal(DiscountRuleDefinition.MultiBuy(bundleSize, bundlePrice), Assert.Single(fruit.DiscountRules));
    }

    public static TheoryData<int, decimal> UnacceptableMultiBuys => new()
    {
        { 1, 1.00m },
        { 0, 1.00m },
        { -2, 1.00m },
        { 2, -0.01m },
        { 2, 4.999m },
        { 2, 5.00m },
        { 2, 5.01m },
        { 3, 9.00m },
    };

    [Theory]
    [MemberData(nameof(UnacceptableMultiBuys))]
    public async Task AddFruitAsync_UnacceptableMultiBuy_ThrowsAndWritesNothing(int bundleSize, decimal bundlePrice)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(discount: new NewMultiBuyDiscount(bundleSize, bundlePrice)));

        // Assert
        await Assert.ThrowsAsync<InvalidFruitException>(act);
        await _fruitWriter.DidNotReceive().AddAsync(Arg.Any<FruitDefinition>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AddFruitAsync_MultiBuyOnPerKgFruit_ThrowsInvalidFruit()
    {
        // Arrange
        var service = CreateService();
        var request = new NewFruitRequest("Mango", 2.50m, PricingMethod.PerKg, null, new NewMultiBuyDiscount(2, 4.00m));

        // Act
        var act = () => service.AddFruitAsync(request);

        // Assert
        await Assert.ThrowsAsync<InvalidFruitException>(act);
    }

    [Fact]
    public async Task AddFruitAsync_MultiBuyOnFreeFruit_ThrowsBecauseNothingCanBeSaved()
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(Request(price: 0m, discount: new NewMultiBuyDiscount(2, 0m)));

        // Assert
        await Assert.ThrowsAsync<InvalidFruitException>(act);
    }

    [Fact]
    public async Task AddFruitAsync_MultiBuyOnEnormousPrice_ThrowsAmountTooLarge()
    {
        // Arrange
        var service = CreateService();
        var request = Request(price: 79_228_162_514_264_337_593_543_950_335m, discount: new NewMultiBuyDiscount(2, 1m));

        // Act
        var act = () => service.AddFruitAsync(request);

        // Assert
        await Assert.ThrowsAsync<AmountTooLargeException>(act);
    }

    [Fact]
    public async Task AddFruitAsync_HappyPath_LogsAuditEntry()
    {
        // Arrange
        var logger = Substitute.For<ILogger<FruitAdministrationService>>();
        logger.IsEnabled(Arg.Any<LogLevel>()).Returns(true);
        var service = CreateService(logger);

        // Act
        await service.AddFruitAsync(Request());

        // Assert
        logger.Received(1).Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Any<object>(),
            null,
            Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task AddFruitAsync_NullRequest_Throws()
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.AddFruitAsync(null!);

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(act);
    }
}
