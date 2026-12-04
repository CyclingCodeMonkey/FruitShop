namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>Appends to price history. History is append only so past orders can always be re-priced and audited.</summary>
public interface IFruitPriceWriter
{
    /// <summary>Appends a price entry, enforcing the <see cref="PriceSchedule"/> rules atomically.</summary>
    /// <param name="price">The entry to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="Common.InvalidPriceChangeException">The entry breaks a schedule rule, such as a duplicate start date.</exception>
    Task AddAsync(FruitPrice price, CancellationToken cancellationToken = default);
}
