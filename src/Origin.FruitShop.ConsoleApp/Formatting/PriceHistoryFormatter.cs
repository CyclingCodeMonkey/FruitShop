using System.Text;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Formatting;

internal sealed class PriceHistoryFormatter : IPriceHistoryFormatter
{
    private const int DateWidth = 12;
    private const int PriceWidth = 18;
    private const string CurrentMarker = "* ";
    private const string OtherMarker = "  ";
    private const string OpenEnded = "open";

    public string Format(string fruitName, PriceSchedule schedule, DateOnly today)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fruitName);
        ArgumentNullException.ThrowIfNull(schedule);

        var history = new StringBuilder().Append("Price history for ").AppendLine(fruitName);

        if (schedule.Entries.Count == 0)
        {
            return history.AppendLine("No prices recorded.").ToString();
        }

        AppendRow(history, OtherMarker, "From", "Until", "Price", "Reason");
        schedule.TryGetEffectivePrice(today, out var current);

        foreach (var entry in schedule.Entries)
        {
            AppendRow(
                history,
                ReferenceEquals(entry, current) ? CurrentMarker : OtherMarker,
                DisplayFormats.ShortDate(entry.EffectiveFrom),
                entry.EffectiveTo is { } until ? DisplayFormats.ShortDate(until) : OpenEnded,
                DisplayFormats.UnitPrice(entry.BasePrice, entry.PricingMethod),
                entry.Reason);
        }

        return history
            .Append("* in effect today (").Append(DisplayFormats.ShortDate(today)).AppendLine("). 'Until' dates are exclusive.")
            .ToString();
    }

    private static void AppendRow(StringBuilder history, string marker, string from, string until, string price, string reason) =>
        history.Append(marker)
            .Append(from.PadRight(DateWidth))
            .Append(until.PadRight(DateWidth))
            .Append(price.PadRight(PriceWidth))
            .AppendLine(reason);
}
