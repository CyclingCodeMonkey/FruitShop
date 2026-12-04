using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Origin.FruitShop.Core.Administration;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Tests.Administration;

public sealed class PriceAdministrationServiceTests
{
    private static readonly DateOnly _today = new(2026, 12, 3);
    private static readonly FruitDefinition _cherry = new("cherry", "Cherry");

    private readonly IFruitRepository _fruitRepository = Substitute.For<IFruitRepository>();
    private readonly IFruitPriceWriter _priceWriter = Substitute.For<IFruitPriceWriter>();
    private readonly IPricingCalendar _calendar = Substitute.For<IPricingCalendar>();

    public PriceAdministrationServiceTests()
    {
        _calendar.GetPricingDate().Returns(_today);
        _fruitRepository.GetByNameAsync("Cherry", Arg.Any<CancellationToken>()).Returns(_cherry);
    }

    private PriceAdministrationService CreateService(ILogger<PriceAdministrationService>? logger = null) =>
        new(_fruitRepository, _priceWriter, _calendar, logger ?? NullLogger<PriceAdministrationService>.Instance);

    private static PriceChangeRequest Request(
        decimal price = 9.00m,
        DateOnly? from = null,
        DateOnly? to = null,
        string reason = "Season launch",
        string fruit = "Cherry") =>
        new(fruit, price, PricingMethod.PerKg, from, to, reason);

    [Fact]
    public async Task SchedulePriceChangeAsync_FutureDatedChange_AppendsEntryToWriter()
    {
        // Arrange
        var service = CreateService();
        var request = Request(from: new DateOnly(2026, 12, 10), to: new DateOnly(2026, 12, 20));

        // Act
        var entry = await service.SchedulePriceChangeAsync(request);

        // Assert
        Assert.Equal("cherry", entry.FruitId);
        Assert.Equal(new Money(9.00m), entry.BasePrice);
        Assert.Equal(PricingMethod.PerKg, entry.PricingMethod);
        Assert.Equal(new DateOnly(2026, 12, 10), entry.EffectiveFrom);
        Assert.Equal(new DateOnly(2026, 12, 20), entry.EffectiveTo);
        Assert.Equal("Season launch", entry.Reason);
        await _priceWriter.Received(1).AddAsync(entry, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_NoEffectiveFrom_StartsToday()
    {
        // Arrange
        var service = CreateService();

        // Act
        var entry = await service.SchedulePriceChangeAsync(Request());

        // Assert
        Assert.Equal(_today, entry.EffectiveFrom);
        Assert.Null(entry.EffectiveTo);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_ReasonWithPadding_StoresTrimmedReason()
    {
        // Arrange
        var service = CreateService();

        // Act
        var entry = await service.SchedulePriceChangeAsync(Request(reason: "  Shortage  "));

        // Assert
        Assert.Equal("Shortage", entry.Reason);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_HappyPath_LogsAuditEntry()
    {
        // Arrange
        var logger = Substitute.For<ILogger<PriceAdministrationService>>();
        logger.IsEnabled(Arg.Any<LogLevel>()).Returns(true);
        var service = CreateService(logger);

        // Act
        await service.SchedulePriceChangeAsync(Request());

        // Assert
        logger.Received(1).Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Any<object>(),
            null,
            Arg.Any<Func<object, Exception?, string>>());
    }

    public static TheoryData<decimal> NegativePrices => new() { -0.01m, -1.50m, decimal.MinValue };

    [Fact]
    public async Task SchedulePriceChangeAsync_ZeroPrice_IsAccepted()
    {
        // Arrange
        var service = CreateService();

        // Act
        var entry = await service.SchedulePriceChangeAsync(Request(price: 0m));

        // Assert
        Assert.Equal(Money.Zero, entry.BasePrice);
    }

    [Theory]
    [MemberData(nameof(NegativePrices))]
    public async Task SchedulePriceChangeAsync_NegativePrice_ThrowsAndWritesNothing(decimal price)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.SchedulePriceChangeAsync(Request(price: price));

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
        await _priceWriter.DidNotReceive().AddAsync(Arg.Any<FruitPrice>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_FractionOfACent_Throws()
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.SchedulePriceChangeAsync(Request(price: 3.999m));

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_EffectiveToBeforeEffectiveFrom_Throws()
    {
        // Arrange
        var service = CreateService();
        var request = Request(from: new DateOnly(2026, 12, 10), to: new DateOnly(2026, 12, 5));

        // Act
        var act = () => service.SchedulePriceChangeAsync(request);

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_EffectiveToEqualToEffectiveFrom_Throws()
    {
        // Arrange
        var service = CreateService();
        var request = Request(from: new DateOnly(2026, 12, 10), to: new DateOnly(2026, 12, 10));

        // Act
        var act = () => service.SchedulePriceChangeAsync(request);

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_StartDateBeforeToday_Throws()
    {
        // Arrange
        var service = CreateService();
        var request = Request(from: _today.AddDays(-1));

        // Act
        var act = () => service.SchedulePriceChangeAsync(request);

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_StartDateIsToday_IsAllowed()
    {
        // Arrange
        var service = CreateService();

        // Act
        var entry = await service.SchedulePriceChangeAsync(Request(from: _today));

        // Assert
        Assert.Equal(_today, entry.EffectiveFrom);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SchedulePriceChangeAsync_MissingReason_Throws(string reason)
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.SchedulePriceChangeAsync(Request(reason: reason));

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_UnknownFruit_ThrowsUnknownFruit()
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.SchedulePriceChangeAsync(Request(fruit: "Durian"));

        // Assert
        await Assert.ThrowsAsync<UnknownFruitException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_WriterRejectsEntry_PropagatesException()
    {
        // Arrange
        _priceWriter
            .AddAsync(Arg.Any<FruitPrice>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException(new InvalidPriceChangeException("Duplicate start date.")));
        var service = CreateService();

        // Act
        var act = () => service.SchedulePriceChangeAsync(Request());

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_NullRequest_Throws()
    {
        // Arrange
        var service = CreateService();

        // Act
        var act = () => service.SchedulePriceChangeAsync(null!);

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(act);
    }

    [Fact]
    public async Task SchedulePriceChangeAsync_OneCent_IsAccepted()
    {
        // Arrange
        var service = CreateService();

        // Act
        var entry = await service.SchedulePriceChangeAsync(Request(price: 0.01m));

        // Assert
        Assert.Equal(new Money(0.01m), entry.BasePrice);
    }
}
