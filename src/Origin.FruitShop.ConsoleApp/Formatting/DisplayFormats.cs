using System.Globalization;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.ConsoleApp.Formatting;

/// <summary>Shared en-AU formatting so dates, quantities and prices look the same everywhere.</summary>
internal static class DisplayFormats
{
    private const string LongDateFormat = "dddd d MMMM yyyy";
    private const string ShortDateFormat = "dd/MM/yyyy";
    private const string QuantityFormat = "0.###";

    private static readonly CultureInfo _culture = CultureInfo.GetCultureInfo("en-AU");

    public static string LongDate(DateOnly date) => date.ToString(LongDateFormat, _culture);

    public static string ShortDate(DateOnly date) => date.ToString(ShortDateFormat, _culture);

    public static string Quantity(decimal quantity) => quantity.ToString(QuantityFormat, _culture);

    public static string UnitPrice(Money price, PricingMethod method) =>
        $"{price} {PricingMethodText.For(method).PriceUnit}";
}
