namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>Converts instants into the shop's business date, which follows the shop time zone rather than UTC.</summary>
public interface IPricingCalendar
{
    /// <summary>Gets today's shop date.</summary>
    DateOnly GetPricingDate();

    /// <summary>Converts an instant to the shop date it falls on.</summary>
    /// <param name="instant">The instant to convert.</param>
    DateOnly ToPricingDate(DateTimeOffset instant);
}
