using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Infrastructure.Persistence.InMemory;

/// <summary>
/// An in-memory, append-only price history that implements both the reader and the writer.
/// <see cref="PriceSchedule"/> is immutable, so reads hand out snapshots, and the schedule validation and append
/// happen together inside one lock so concurrent writers cannot both pass the duplicate check.
/// </summary>
internal sealed class InMemoryFruitPriceStore : IFruitPriceReader, IFruitPriceWriter
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, PriceSchedule> _schedules = new(StringComparer.Ordinal);

    public InMemoryFruitPriceStore(IEnumerable<FruitPrice> seed)
    {
        ArgumentNullException.ThrowIfNull(seed);

        foreach (var price in seed)
        {
            Append(price);
        }
    }

    public Task<PriceSchedule> GetScheduleAsync(string fruitId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fruitId);

        lock (_gate)
        {
            return Task.FromResult(Snapshot(fruitId));
        }
    }

    public Task<IReadOnlyDictionary<string, PriceSchedule>> GetSchedulesAsync(
        IEnumerable<string> fruitIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fruitIds);

        var result = new Dictionary<string, PriceSchedule>(StringComparer.Ordinal);
        lock (_gate)
        {
            foreach (var fruitId in fruitIds)
            {
                result[fruitId] = Snapshot(fruitId);
            }
        }

        return Task.FromResult<IReadOnlyDictionary<string, PriceSchedule>>(result);
    }

    public Task AddAsync(FruitPrice price, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(price);

        Append(price);
        return Task.CompletedTask;
    }

    private void Append(FruitPrice price)
    {
        lock (_gate)
        {
            _schedules[price.FruitId] = Snapshot(price.FruitId).Add(price);
        }
    }

    // Callers hold the lock.
    private PriceSchedule Snapshot(string fruitId) =>
        _schedules.TryGetValue(fruitId, out var schedule) ? schedule : new PriceSchedule(fruitId);
}
