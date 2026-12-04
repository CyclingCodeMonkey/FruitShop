namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>Reads price history. Order pricing depends only on this interface (Interface Segregation).</summary>
public interface IFruitPriceReader
{
    /// <summary>Gets one fruit's price schedule.</summary>
    /// <param name="fruitId">The fruit identifier.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The schedule, which is empty when the fruit has no entries.</returns>
    Task<PriceSchedule> GetScheduleAsync(string fruitId, CancellationToken cancellationToken = default);

    /// <summary>Gets several fruit's schedules in one call, avoiding one query per order line.</summary>
    /// <param name="fruitIds">The fruit identifiers.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A schedule for every requested identifier, keyed by fruit identifier. A fruit with no entries has an empty schedule.</returns>
    Task<IReadOnlyDictionary<string, PriceSchedule>> GetSchedulesAsync(
        IEnumerable<string> fruitIds,
        CancellationToken cancellationToken = default);
}
