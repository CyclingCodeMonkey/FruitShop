using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing.Schedules;
using Origin.FruitShop.Core.Tests.Builders;

namespace Origin.FruitShop.Core.Tests.Pricing.Schedules;

public sealed class PriceScheduleTests
{
    private static FruitPriceBuilder Baseline() => new FruitPriceBuilder().From(2026, 1, 1).Priced(5.00m).WithReason("Baseline");

    private static FruitPriceBuilder SeasonLaunch() =>
        new FruitPriceBuilder().From(2026, 12, 1).Until(2026, 12, 11).Priced(9.00m).WithReason("Season launch");

    [Fact]
    public void GetEffectivePrice_OnlyOpenEndedBaseline_ReturnsBaselineForAnyLaterDate()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build()]);

        // Act
        var price = schedule.GetEffectivePrice(new DateOnly(2030, 6, 15));

        // Assert
        Assert.Equal(new Money(5.00m), price.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_TemporaryEntryOverBaseline_ReturnsTemporaryPriceInsideRange()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build(), SeasonLaunch().Build()]);

        // Act
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 12, 5));

        // Assert
        Assert.Equal(new Money(9.00m), price.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_TemporaryEntryLastDay_StillReturnsTemporaryPrice()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build(), SeasonLaunch().Build()]);

        // Act
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 12, 10));

        // Assert
        Assert.Equal(new Money(9.00m), price.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_OnExclusiveEffectiveTo_FallsBackToBaseline()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build(), SeasonLaunch().Build()]);

        // Act
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 12, 11));

        // Assert
        Assert.Equal(new Money(5.00m), price.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_DayBeforeTemporaryEntry_ReturnsBaseline()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build(), SeasonLaunch().Build()]);

        // Act
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 11, 30));

        // Assert
        Assert.Equal(new Money(5.00m), price.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_SupersedingOpenEndedEntry_ReplacesOlderEntryFromItsStartDate()
    {
        // Arrange
        var superseding = Baseline().From(2026, 7, 1).Priced(6.00m).WithReason("Cost increase").Build();
        var schedule = new PriceSchedule("cherry", [Baseline().Build(), superseding]);

        // Act
        var before = schedule.GetEffectivePrice(new DateOnly(2026, 6, 30));
        var onStart = schedule.GetEffectivePrice(new DateOnly(2026, 7, 1));

        // Assert
        Assert.Equal(new Money(5.00m), before.BasePrice);
        Assert.Equal(new Money(6.00m), onStart.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_EntriesSuppliedOutOfOrder_StillResolvesLatestStart()
    {
        // Arrange
        var later = Baseline().From(2026, 7, 1).Priced(6.00m).Build();
        var schedule = new PriceSchedule("cherry", [later, Baseline().Build()]);

        // Act
        var price = schedule.GetEffectivePrice(new DateOnly(2026, 8, 1));

        // Assert
        Assert.Equal(new Money(6.00m), price.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_DateBeforeFirstEntry_ThrowsPriceNotAvailable()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build()]);

        // Act
        var act = () => schedule.GetEffectivePrice(new DateOnly(2025, 12, 31));

        // Assert
        Assert.Throws<PriceNotAvailableException>(act);
    }

    [Fact]
    public void TryGetEffectivePrice_DateBeforeFirstEntry_ReturnsFalse()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build()]);

        // Act
        var found = schedule.TryGetEffectivePrice(new DateOnly(2025, 12, 31), out var price);

        // Assert
        Assert.False(found);
        Assert.Null(price);
    }

    [Fact]
    public void TryGetEffectivePrice_DateCovered_ReturnsTrueWithEntry()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build()]);

        // Act
        var found = schedule.TryGetEffectivePrice(new DateOnly(2026, 1, 1), out var price);

        // Assert
        Assert.True(found);
        Assert.Equal(new Money(5.00m), price?.BasePrice);
    }

    [Fact]
    public void GetEffectivePrice_EmptySchedule_ThrowsPriceNotAvailable()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry");

        // Act
        var act = () => schedule.GetEffectivePrice(new DateOnly(2026, 1, 1));

        // Assert
        Assert.Throws<PriceNotAvailableException>(act);
    }

    [Fact]
    public void Add_NewEntry_ReturnsNewScheduleAndLeavesOriginalUnchanged()
    {
        // Arrange
        var original = new PriceSchedule("cherry", [Baseline().Build()]);

        // Act
        var updated = original.Add(SeasonLaunch().Build());

        // Assert
        Assert.Single(original.Entries);
        Assert.Equal(2, updated.Entries.Count);
    }

    [Fact]
    public void Add_DuplicateEffectiveFrom_Throws()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry", [Baseline().Build()]);
        var duplicate = Baseline().Priced(7.00m).Build();

        // Act
        var act = () => schedule.Add(duplicate);

        // Assert
        Assert.Throws<InvalidPriceChangeException>(act);
    }

    [Fact]
    public void Add_EntryForDifferentFruit_Throws()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry");
        var apple = new FruitPriceBuilder().ForFruit("apple").Build();

        // Act
        var act = () => schedule.Add(apple);

        // Assert
        Assert.Throws<InvalidPriceChangeException>(act);
    }

    [Fact]
    public void Add_NullEntry_Throws()
    {
        // Arrange
        var schedule = new PriceSchedule("cherry");

        // Act
        var act = () => schedule.Add(null!);

        // Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Constructor_DuplicateEffectiveFromInEntries_Throws()
    {
        // Arrange
        var entries = new[] { Baseline().Build(), Baseline().Priced(7.00m).Build() };

        // Act
        var act = () => new PriceSchedule("cherry", entries);

        // Assert
        Assert.Throws<InvalidPriceChangeException>(act);
    }

    [Fact]
    public void Entries_SuppliedOutOfOrder_AreReturnedInEffectiveFromOrder()
    {
        // Arrange
        var later = Baseline().From(2026, 7, 1).Build();
        var schedule = new PriceSchedule("cherry", [later, Baseline().Build()]);

        // Act
        var dates = schedule.Entries.Select(entry => entry.EffectiveFrom).ToList();

        // Assert
        Assert.Equal([new DateOnly(2026, 1, 1), new DateOnly(2026, 7, 1)], dates);
    }
}
