using System.Globalization;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>Parses what the user types, using the en-AU culture. Every method reports failure rather than throwing.</summary>
internal static class InputParser
{
    // Thousands separators are deliberately not allowed: "1,5" must be rejected rather than read as 15.
    private const NumberStyles DecimalStyle =
        NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

    // Full dates only, so parsing never has to borrow a missing year from the system clock.
    private static readonly string[] _dateFormats = ["d/M/yyyy", "yyyy-MM-dd"];

    private static readonly CultureInfo _culture = CultureInfo.GetCultureInfo("en-AU");

    public static bool TryParsePositiveDecimal(string input, out decimal value) =>
        decimal.TryParse(input, DecimalStyle, _culture, out value) && value > 0m;

    public static bool TryParsePrice(string input, out decimal value) =>
        decimal.TryParse(input.TrimStart('$'), DecimalStyle, _culture, out value)
            && value >= 0m
            && new Money(value) == new Money(value).RoundToCents();

    public static bool TryParseQuantity(string input, bool wholeNumbersOnly, out decimal value) =>
        TryParsePositiveDecimal(input, out value) && (!wholeNumbersOnly || value == decimal.Truncate(value));

    public static bool TryParseDiscountQuantity(string input, out decimal value) =>
        TryParsePositiveDecimal(input, out value) && HasDiscountPrecision(value);

    public static bool TryParsePercentage(string input, out decimal value) =>
        TryParsePositiveDecimal(input.TrimEnd('%'), out value)
            && value <= DiscountRuleDefinition.MaximumPercentageOff
            && HasDiscountPrecision(value);

    public static bool TryParseBundleSize(string input, out int value) =>
        int.TryParse(input, NumberStyles.None, _culture, out value) && value >= DiscountRuleDefinition.MinimumBundleSize;

    private static bool HasDiscountPrecision(decimal value) =>
        decimal.Round(value, DiscountRuleDefinition.MaximumDecimalPlaces) == value;

    public static bool TryParseDate(string input, out DateOnly value) =>
        DateOnly.TryParseExact(input, _dateFormats, _culture, DateTimeStyles.None, out value);

    /// <summary>Parses a one-based menu number and returns the zero-based index.</summary>
    public static bool TryParseChoice(string input, int optionCount, out int index)
    {
        var parsed = int.TryParse(input, NumberStyles.None, _culture, out var number)
            && number >= 1
            && number <= optionCount;

        index = parsed ? number - 1 : -1;
        return parsed;
    }
}
