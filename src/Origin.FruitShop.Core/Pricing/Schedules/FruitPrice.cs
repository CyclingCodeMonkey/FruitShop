using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>
/// One effective-dated price entry for a fruit (the Effectivity / Temporal Property pattern).
/// Each entry carries its own pricing method, so a fruit can change unit over time, for example per item to per kg.
/// </summary>
public sealed record FruitPrice
{
    /// <summary>Initialises a new instance of the <see cref="FruitPrice"/> class.</summary>
    /// <param name="fruitId">The fruit this price belongs to.</param>
    /// <param name="effectiveFrom">The first shop date the price applies (inclusive).</param>
    /// <param name="effectiveTo">The shop date the price stops applying (exclusive), or null when open ended.</param>
    /// <param name="basePrice">The price per kg or per item, before discounts.</param>
    /// <param name="pricingMethod">The unit the price is quoted in.</param>
    /// <param name="reason">Why the price was set, kept for audit (for example "Cherry season launch").</param>
    /// <exception cref="InvalidPriceChangeException">The price is negative or the date range is empty.</exception>
    public FruitPrice(
        string fruitId,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        Money basePrice,
        PricingMethod pricingMethod,
        string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fruitId);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        if (basePrice.Amount < 0m)
        {
            throw new InvalidPriceChangeException("The price cannot be negative.");
        }

        if (effectiveTo is { } to && to <= effectiveFrom)
        {
            throw new InvalidPriceChangeException(
                $"The end date ({to:yyyy-MM-dd}) must be after the start date ({effectiveFrom:yyyy-MM-dd}).");
        }

        FruitId = fruitId;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        BasePrice = basePrice;
        PricingMethod = pricingMethod;
        Reason = reason;
    }

    /// <summary>Gets the fruit this price belongs to.</summary>
    public string FruitId { get; }

    /// <summary>Gets the first shop date the price applies (inclusive).</summary>
    public DateOnly EffectiveFrom { get; }

    /// <summary>Gets the shop date the price stops applying (exclusive), or null when open ended.</summary>
    public DateOnly? EffectiveTo { get; }

    /// <summary>Gets the price per kg or per item, before discounts.</summary>
    public Money BasePrice { get; }

    /// <summary>Gets the unit the price is quoted in.</summary>
    public PricingMethod PricingMethod { get; }

    /// <summary>Gets why the price was set.</summary>
    public string Reason { get; }

    /// <summary>Returns true when this entry covers <paramref name="pricingDate"/>.</summary>
    /// <param name="pricingDate">The shop date to test.</param>
    public bool Covers(DateOnly pricingDate) =>
        pricingDate >= EffectiveFrom && (EffectiveTo is null || pricingDate < EffectiveTo);
}
