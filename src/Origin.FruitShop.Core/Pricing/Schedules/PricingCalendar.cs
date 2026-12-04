using Microsoft.Extensions.Options;

namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>
/// Maps instants to the shop date. The clock comes from <see cref="TimeProvider"/> so tests are deterministic,
/// and the time zone is resolved once because looking it up is comparatively expensive.
/// </summary>
internal sealed class PricingCalendar : IPricingCalendar
{
    private readonly TimeProvider _timeProvider;
    private readonly TimeZoneInfo _shopTimeZone;

    public PricingCalendar(TimeProvider timeProvider, IOptions<ShopOptions> options)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(options);

        _timeProvider = timeProvider;
        _shopTimeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);
    }

    public DateOnly GetPricingDate() => ToPricingDate(_timeProvider.GetUtcNow());

    public DateOnly ToPricingDate(DateTimeOffset instant) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, _shopTimeZone).DateTime);
}
