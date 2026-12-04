using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Formatting;

/// <summary>Formats a fruit's price history.</summary>
public interface IPriceHistoryFormatter
{
    /// <summary>Formats the entries in effective-from order, marking the one in effect today.</summary>
    /// <param name="fruitName">The fruit's display name.</param>
    /// <param name="schedule">The fruit's price schedule.</param>
    /// <param name="today">Today's shop date.</param>
    string Format(string fruitName, PriceSchedule schedule, DateOnly today);
}
