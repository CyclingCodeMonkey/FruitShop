namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>Configuration for the shop.</summary>
public sealed class ShopOptions
{
    /// <summary>The default shop time zone, an IANA identifier that is daylight saving aware.</summary>
    public const string DefaultTimeZoneId = "Australia/Sydney";

    /// <summary>Gets or sets the time zone that defines the shop's business day.</summary>
    public string TimeZoneId { get; set; } = DefaultTimeZoneId;
}
