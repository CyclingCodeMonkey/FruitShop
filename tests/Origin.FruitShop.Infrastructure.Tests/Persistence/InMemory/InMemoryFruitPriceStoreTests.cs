using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;
using Origin.FruitShop.Infrastructure.Persistence.InMemory;

namespace Origin.FruitShop.Infrastructure.Tests.Persistence.InMemory;

public sealed class InMemoryFruitPriceStoreTests
{
    private const int ConcurrentWriters = 50;

    private static InMemoryFruitPriceStore CreateSeeded() => new(SeedData.Prices);

    private static FruitPrice CherryPrice(DateOnly from, decimal amount = 9.00m) =>
        new(SeedData.CherryId, from, null, new Money(amount), PricingMethod.PerKg, "Test");

    private static async Task<bool> TryAddAsync(InMemoryFruitPriceStore store, FruitPrice price)
    {
        try
        {
            await store.AddAsync(price);
            return true;
        }
        catch (InvalidPriceChangeException)
        {
            return false;
        }
    }

    [Fact]
    public async Task GetScheduleAsync_SeededFruit_ReturnsBaselineFromFirstOfJanuary()
    {
        // Arrange
        var store = CreateSeeded();

        // Act
        var schedule = await store.GetScheduleAsync(SeedData.CherryId);

        // Assert
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 1, 1));
        Assert.Equal(new Money(5.00m), price.BasePrice);
        Assert.Null(price.EffectiveTo);
    }

    [Fact]
    public async Task GetScheduleAsync_SeededBanana_IsPricedPerItem()
    {
        // Arrange
        var store = CreateSeeded();

        // Act
        var schedule = await store.GetScheduleAsync(SeedData.BananaId);

        // Assert
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 6, 1));
        Assert.Equal(PricingMethod.PerItem, price.PricingMethod);
        Assert.Equal(new Money(0.30m), price.BasePrice);
    }

    [Fact]
    public async Task GetScheduleAsync_FruitWithNoEntries_ReturnsEmptySchedule()
    {
        // Arrange
        var store = CreateSeeded();

        // Act
        var schedule = await store.GetScheduleAsync("durian");

        // Assert
        Assert.Empty(schedule.Entries);
    }

    [Fact]
    public async Task GetSchedulesAsync_SeveralFruit_ReturnsOneScheduleForEach()
    {
        // Arrange
        var store = CreateSeeded();

        // Act
        var schedules = await store.GetSchedulesAsync([SeedData.AppleId, SeedData.CherryId, "durian"]);

        // Assert
        Assert.Equal(3, schedules.Count);
        Assert.Single(schedules[SeedData.AppleId].Entries);
        Assert.Empty(schedules["durian"].Entries);
    }

    [Fact]
    public async Task AddAsync_NewEntry_IsVisibleToLaterReads()
    {
        // Arrange
        var store = CreateSeeded();
        var launch = CherryPrice(new DateOnly(2026, 12, 1));

        // Act
        await store.AddAsync(launch);
        var schedule = await store.GetScheduleAsync(SeedData.CherryId);

        // Assert
        Assert.Equal(new Money(9.00m), schedule.GetEffectivePrice(new DateOnly(2026, 12, 1)).BasePrice);
        Assert.Equal(2, schedule.Entries.Count);
    }

    [Fact]
    public async Task AddAsync_EarlierSnapshot_IsNotAffectedByLaterWrites()
    {
        // Arrange
        var store = CreateSeeded();
        var before = await store.GetScheduleAsync(SeedData.CherryId);

        // Act
        await store.AddAsync(CherryPrice(new DateOnly(2026, 12, 1)));

        // Assert
        Assert.Single(before.Entries);
    }

    [Fact]
    public async Task AddAsync_DuplicateEffectiveFrom_Throws()
    {
        // Arrange
        var store = CreateSeeded();
        var duplicate = CherryPrice(new DateOnly(2026, 1, 1));

        // Act
        var act = () => store.AddAsync(duplicate);

        // Assert
        await Assert.ThrowsAsync<InvalidPriceChangeException>(act);
    }

    [Fact]
    public async Task AddAsync_ManyConcurrentWritersWithDistinctDates_KeepsEveryEntry()
    {
        // Arrange
        var store = CreateSeeded();
        var start = new DateOnly(2027, 1, 1);
        var writes = Enumerable.Range(0, ConcurrentWriters)
            .Select(offset => Task.Run(() => store.AddAsync(CherryPrice(start.AddDays(offset)))));

        // Act
        await Task.WhenAll(writes);
        var schedule = await store.GetScheduleAsync(SeedData.CherryId);

        // Assert
        Assert.Equal(ConcurrentWriters + 1, schedule.Entries.Count);
    }

    [Fact]
    public async Task AddAsync_ManyConcurrentWritersWithSameDate_AllowsExactlyOne()
    {
        // Arrange
        var store = CreateSeeded();
        var sameDate = new DateOnly(2027, 1, 1);
        var writes = Enumerable.Range(0, ConcurrentWriters)
            .Select(_ => Task.Run(() => TryAddAsync(store, CherryPrice(sameDate))));

        // Act
        var outcomes = await Task.WhenAll(writes);
        var schedule = await store.GetScheduleAsync(SeedData.CherryId);

        // Assert
        Assert.Equal(1, outcomes.Count(succeeded => succeeded));
        Assert.Equal(2, schedule.Entries.Count);
    }

    [Fact]
    public async Task AddAsync_NullPrice_Throws()
    {
        // Arrange
        var store = CreateSeeded();

        // Act
        var act = () => store.AddAsync(null!);

        // Assert
        await Assert.ThrowsAsync<ArgumentNullException>(act);
    }

    [Fact]
    public void SeedData_EveryPrice_IsAboveZero()
    {
        // Arrange
        var prices = SeedData.Prices;

        // Act
        var lowest = prices.Min(price => price.BasePrice);

        // Assert
        Assert.True(lowest > Money.Zero);
    }
}
