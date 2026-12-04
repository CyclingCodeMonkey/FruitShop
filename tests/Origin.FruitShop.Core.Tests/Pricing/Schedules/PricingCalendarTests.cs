using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Tests.Pricing.Schedules;

public sealed class PricingCalendarTests
{
    private static PricingCalendar CreateCalendar(FakeTimeProvider clock, string? timeZoneId = null) =>
        new(clock, Options.Create(timeZoneId is null ? new ShopOptions() : new ShopOptions { TimeZoneId = timeZoneId }));

    [Fact]
    public void GetPricingDate_UtcLateTuesdayEvening_IsAlreadyWednesdayInSydney()
    {
        // Arrange
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 8, 13, 30, 0, TimeSpan.Zero));
        var calendar = CreateCalendar(clock);

        // Act
        var date = calendar.GetPricingDate();

        // Assert
        Assert.Equal(new DateOnly(2026, 12, 9), date);
    }

    [Fact]
    public void GetPricingDate_UtcJustBeforeSydneyMidnight_IsStillTuesday()
    {
        // Arrange
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 8, 12, 59, 0, TimeSpan.Zero));
        var calendar = CreateCalendar(clock);

        // Act
        var date = calendar.GetPricingDate();

        // Assert
        Assert.Equal(new DateOnly(2026, 12, 8), date);
    }

    [Fact]
    public void GetPricingDate_ClockAdvances_FollowsTheClock()
    {
        // Arrange
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 8, 12, 59, 0, TimeSpan.Zero));
        var calendar = CreateCalendar(clock);

        // Act
        clock.Advance(TimeSpan.FromMinutes(2));
        var date = calendar.GetPricingDate();

        // Assert
        Assert.Equal(new DateOnly(2026, 12, 9), date);
    }

    [Fact]
    public void ToPricingDate_WinterInstant_UsesStandardTimeOffset()
    {
        // Arrange
        var calendar = CreateCalendar(new FakeTimeProvider());
        var instant = new DateTimeOffset(2026, 7, 1, 14, 30, 0, TimeSpan.Zero);

        // Act
        var date = calendar.ToPricingDate(instant);

        // Assert
        Assert.Equal(new DateOnly(2026, 7, 2), date);
    }

    [Fact]
    public void ToPricingDate_InstantWithOtherOffset_ConvertsByInstantNotByLocalClock()
    {
        // Arrange
        var calendar = CreateCalendar(new FakeTimeProvider());
        var instant = new DateTimeOffset(2026, 12, 8, 20, 0, 0, TimeSpan.FromHours(-5));

        // Act
        var date = calendar.ToPricingDate(instant);

        // Assert
        Assert.Equal(new DateOnly(2026, 12, 9), date);
    }

    [Fact]
    public void Constructor_UnknownTimeZone_Throws()
    {
        // Arrange
        var clock = new FakeTimeProvider();

        // Act
        var act = () => CreateCalendar(clock, "Not/AZone");

        // Assert
        Assert.ThrowsAny<TimeZoneNotFoundException>(act);
    }
}
