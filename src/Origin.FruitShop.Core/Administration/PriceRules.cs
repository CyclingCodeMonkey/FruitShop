using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Administration;

/// <summary>The rules every newly entered price must meet, whether it is a change or a new fruit's first price.</summary>
internal static class PriceRules
{
    public static void ValidateAmount(decimal amount)
    {
        if (amount < 0m)
        {
            throw new InvalidPriceChangeException("The new price cannot be negative.");
        }

        // A fraction of a cent would be stored but displayed rounded, so the shelf price would not match the charge.
        var price = new Money(amount);
        if (price != price.RoundToCents())
        {
            throw new InvalidPriceChangeException("The new price must be in whole cents.");
        }
    }

    public static void ValidateStartDate(DateOnly effectiveFrom, DateOnly today)
    {
        if (effectiveFrom < today)
        {
            throw new InvalidPriceChangeException(
                $"A price cannot start in the past ({effectiveFrom:yyyy-MM-dd}); today is {today:yyyy-MM-dd}.");
        }
    }
}
