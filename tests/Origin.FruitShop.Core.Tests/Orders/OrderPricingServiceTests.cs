using NSubstitute;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Orders;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Tests.Builders;

namespace Origin.FruitShop.Core.Tests.Orders;

public sealed class OrderPricingServiceTests
{
    private static Order BaselineBasket() =>
        new OrderBuilder().Add("Apple", 1.5m).Add("Banana", 6m).Add("Cherry", 2.5m).Build();

    [Fact]
    public async Task PriceAsync_BaselineBasket_TotalsSixteenDollarsFiveCents()
    {
        // Arrange
        var fixture = new OrderPricingFixture();

        // Act
        var result = await fixture.Service.PriceAsync(BaselineBasket());

        // Assert
        Assert.Equal([new Money(3.00m), new Money(1.80m), new Money(11.25m)], result.Lines.Select(line => line.LineTotal));
        Assert.Equal(new Money(16.05m), result.Total);
    }

    [Fact]
    public async Task PriceAsync_CherryAtTwoAndAHalfKilograms_ReportsDiscountAndPriceReason()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("Cherry", 2.5m).Build();

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        var line = Assert.Single(result.Lines);
        Assert.Equal(new Money(5.00m), line.UnitPrice);
        Assert.Equal(PricingMethod.PerKg, line.PricingMethod);
        Assert.Equal("Baseline price", line.PriceReason);
        Assert.Equal(new Money(12.50m), line.Subtotal);
        Assert.Equal(new Money(1.25m), Assert.Single(line.Discounts).Amount);
    }

    [Fact]
    public async Task PriceAsync_NoPricingDateOnOrder_UsesCalendarDate()
    {
        // Arrange
        var fixture = new OrderPricingFixture();

        // Act
        var result = await fixture.Service.PriceAsync(BaselineBasket());

        // Assert
        Assert.Equal(OrderPricingFixture.BaselineDate, result.PricingDate);
    }

    [Fact]
    public async Task PriceAsync_ExplicitPricingDate_UsesPricesFromThatDateAndSkipsCalendar()
    {
        // Arrange
        var launch = new FruitPriceBuilder().From(2026, 12, 1).Until(2026, 12, 11).Priced(9.00m).WithReason("Season launch").Build();
        var fixture = new OrderPricingFixture(launch);
        var order = new OrderBuilder().Add("Cherry", 1m).Build(new DateOnly(2026, 12, 1));

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        var line = Assert.Single(result.Lines);
        Assert.Equal(new Money(9.00m), line.LineTotal);
        Assert.Equal("Season launch", line.PriceReason);
        Assert.Equal(new DateOnly(2026, 12, 1), result.PricingDate);
        fixture.Calendar.DidNotReceive().GetPricingDate();
    }

    [Fact]
    public async Task PriceAsync_ManyLines_ResolvesPricingDateOnlyOnce()
    {
        // Arrange
        var fixture = new OrderPricingFixture();

        // Act
        await fixture.Service.PriceAsync(BaselineBasket());

        // Assert
        fixture.Calendar.Received(1).GetPricingDate();
    }

    [Fact]
    public async Task PriceAsync_ManyLines_LoadsFruitAndSchedulesInOneBatchEach()
    {
        // Arrange
        var fixture = new OrderPricingFixture();

        // Act
        await fixture.Service.PriceAsync(BaselineBasket());

        // Assert
        await fixture.FruitRepository.Received(1).GetByNamesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>());
        await fixture.PriceReader.Received(1).GetSchedulesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>());
        await fixture.PriceReader.DidNotReceive().GetScheduleAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PriceAsync_LowerCaseFruitName_ResolvesToCatalogueName()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("cherry", 1m).Build();

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        Assert.Equal("Cherry", Assert.Single(result.Lines).FruitName);
    }

    [Fact]
    public async Task PriceAsync_UnknownFruit_ThrowsUnknownFruit()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("Apple", 1m).Add("Durian", 1m).Build();

        // Act
        var act = () => fixture.Service.PriceAsync(order);

        // Assert
        var exception = await Assert.ThrowsAsync<UnknownFruitException>(act);
        Assert.Contains("Durian", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PriceAsync_DateBeforeFirstPrice_ThrowsPriceNotAvailable()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("Apple", 1m).Build(new DateOnly(2000, 1, 1));

        // Act
        var act = () => fixture.Service.PriceAsync(order);

        // Assert
        await Assert.ThrowsAsync<PriceNotAvailableException>(act);
    }

    [Fact]
    public async Task PriceAsync_FractionalItemQuantity_ThrowsInvalidQuantity()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("Banana", 1.5m).Build();

        // Act
        var act = () => fixture.Service.PriceAsync(order);

        // Assert
        await Assert.ThrowsAsync<InvalidQuantityException>(act);
    }

    [Fact]
    public async Task PriceAsync_EmptyOrder_ReturnsZeroTotalWithoutLoadingData()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Build();

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        Assert.Empty(result.Lines);
        Assert.Equal(Money.Zero, result.Total);
        Assert.Equal(OrderPricingFixture.BaselineDate, result.PricingDate);
        await fixture.FruitRepository.DidNotReceive().GetByNamesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PriceAsync_HalfCentLineTotal_RoundsAwayFromZero()
    {
        // Arrange
        var stormPrice = new FruitPriceBuilder().ForFruit("apple").From(2026, 6, 2).PerKg().Priced(3.99m).Build();
        var fixture = new OrderPricingFixture(stormPrice);
        var order = new OrderBuilder().Add("Apple", 1.5m).Build(new DateOnly(2026, 6, 2));

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        Assert.Equal(new Money(5.99m), Assert.Single(result.Lines).LineTotal);
    }

    [Fact]
    public async Task PriceAsync_TwoHalfCentLines_GrandTotalIsSumOfRoundedLines()
    {
        // Arrange
        var applePrice = new FruitPriceBuilder().ForFruit("apple").From(2026, 6, 2).PerKg().Priced(3.99m).Build();
        var cherryPrice = new FruitPriceBuilder().ForFruit("cherry").From(2026, 6, 2).PerKg().Priced(3.99m).Build();
        var fixture = new OrderPricingFixture(applePrice, cherryPrice);
        var order = new OrderBuilder().Add("Apple", 1.5m).Add("Cherry", 1.5m).Build(new DateOnly(2026, 6, 2));

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        Assert.Equal(new Money(11.98m), result.Total);
    }

    [Fact]
    public async Task PriceAsync_NullOrder_Throws()
    {
        // Arrange
        var fixture = new OrderPricingFixture();

        // Act
        var act = () => fixture.Service.PriceAsync(null!);

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(act);
    }

    [Fact]
    public async Task PriceAsync_LineTooLargeToPrice_ThrowsAmountTooLarge()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("Apple", decimal.MaxValue).Build();

        // Act
        var act = () => fixture.Service.PriceAsync(order);

        // Assert
        await Assert.ThrowsAsync<AmountTooLargeException>(act);
    }

    [Fact]
    public async Task PriceAsync_GrandTotalTooLarge_ThrowsAmountTooLarge()
    {
        // Arrange: each line fits on its own, but their sum does not.
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder()
            .Add("Apple", 30_000_000_000_000_000_000_000_000_000m)
            .Add("Banana", 70_000_000_000_000_000_000_000_000_000m)
            .Build();

        // Act
        var act = () => fixture.Service.PriceAsync(order);

        // Assert
        await Assert.ThrowsAsync<AmountTooLargeException>(act);
    }

    [Fact]
    public async Task PriceAsync_TinyWeight_TotalIsZeroOrMore()
    {
        // Arrange
        var fixture = new OrderPricingFixture();
        var order = new OrderBuilder().Add("Apple", 0.0001m).Build();

        // Act
        var result = await fixture.Service.PriceAsync(order);

        // Assert
        Assert.True(result.Total >= Money.Zero);
    }
}
