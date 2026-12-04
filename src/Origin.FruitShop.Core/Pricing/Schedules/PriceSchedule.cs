using System.Diagnostics.CodeAnalysis;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>
/// The price history of one fruit, and the single home of the price resolution rules, so repositories do not each
/// reimplement them. The schedule is immutable: <see cref="Add"/> returns a new schedule.
/// </summary>
/// <remarks>
/// Resolution rule: among the entries that cover the date, the one with the latest <see cref="FruitPrice.EffectiveFrom"/> wins.
/// A temporary entry (a season launch premium with an end date) therefore sits over an open-ended baseline, and a new
/// open-ended entry supersedes the old one without editing history.
/// </remarks>
public sealed class PriceSchedule
{
    private readonly List<FruitPrice> _entries;

    /// <summary>Initialises a new instance of the <see cref="PriceSchedule"/> class.</summary>
    /// <param name="fruitId">The fruit the schedule belongs to.</param>
    /// <param name="entries">Existing entries, in any order, or null for an empty schedule.</param>
    /// <exception cref="InvalidPriceChangeException">An entry belongs to another fruit or repeats an effective-from date.</exception>
    public PriceSchedule(string fruitId, IEnumerable<FruitPrice>? entries = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fruitId);

        FruitId = fruitId;
        _entries = [];

        foreach (var entry in entries ?? [])
        {
            Validate(entry);
            _entries.Add(entry);
        }

        _entries.Sort((left, right) => left.EffectiveFrom.CompareTo(right.EffectiveFrom));
    }

    /// <summary>Gets the fruit the schedule belongs to.</summary>
    public string FruitId { get; }

    /// <summary>Gets the entries in effective-from order.</summary>
    public IReadOnlyList<FruitPrice> Entries => _entries;

    /// <summary>Returns a new schedule with <paramref name="entry"/> appended. History is never edited.</summary>
    /// <param name="entry">The entry to add.</param>
    /// <exception cref="InvalidPriceChangeException">The entry belongs to another fruit or repeats an effective-from date.</exception>
    public PriceSchedule Add(FruitPrice entry)
    {
        Validate(entry);
        return new PriceSchedule(FruitId, [.. _entries, entry]);
    }

    /// <summary>Gets the entry in effect on <paramref name="pricingDate"/>.</summary>
    /// <param name="pricingDate">The shop date to price.</param>
    /// <exception cref="PriceNotAvailableException">No entry covers the date.</exception>
    public FruitPrice GetEffectivePrice(DateOnly pricingDate) =>
        TryGetEffectivePrice(pricingDate, out var price)
            ? price
            : throw new PriceNotAvailableException($"No price is available for '{FruitId}' on {pricingDate:yyyy-MM-dd}.");

    /// <summary>Tries to get the entry in effect on <paramref name="pricingDate"/>.</summary>
    /// <param name="pricingDate">The shop date to price.</param>
    /// <param name="price">The entry in effect, when one covers the date.</param>
    /// <returns>True when an entry covers the date.</returns>
    public bool TryGetEffectivePrice(DateOnly pricingDate, [NotNullWhen(true)] out FruitPrice? price)
    {
        price = _entries.LastOrDefault(entry => entry.Covers(pricingDate));
        return price is not null;
    }

    private void Validate(FruitPrice entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        if (!string.Equals(entry.FruitId, FruitId, StringComparison.Ordinal))
        {
            throw new InvalidPriceChangeException($"A price for '{entry.FruitId}' cannot be added to the schedule for '{FruitId}'.");
        }

        if (_entries.Exists(existing => existing.EffectiveFrom == entry.EffectiveFrom))
        {
            throw new InvalidPriceChangeException(
                $"'{FruitId}' already has a price starting {entry.EffectiveFrom:yyyy-MM-dd}. Choose a different start date.");
        }
    }
}
