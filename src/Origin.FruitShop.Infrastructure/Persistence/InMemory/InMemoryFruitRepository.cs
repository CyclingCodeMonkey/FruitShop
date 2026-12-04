using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.Infrastructure.Persistence.InMemory;

/// <summary>An in-memory <see cref="IFruitRepository"/>. The catalogue is fixed at construction, so reads need no locking.</summary>
internal sealed class InMemoryFruitRepository : IFruitRepository
{
    private readonly IReadOnlyList<FruitDefinition> _all;
    private readonly Dictionary<string, FruitDefinition> _byName;

    public InMemoryFruitRepository(IEnumerable<FruitDefinition> fruit)
    {
        ArgumentNullException.ThrowIfNull(fruit);

        _all = [.. fruit];
        _byName = _all.ToDictionary(item => item.Name, StringComparer.OrdinalIgnoreCase);
    }

    public Task<IReadOnlyList<FruitDefinition>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_all);

    public Task<FruitDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        _byName.TryGetValue(name.Trim(), out var fruit);
        return Task.FromResult(fruit);
    }

    public Task<IReadOnlyDictionary<string, FruitDefinition>> GetByNamesAsync(
        IEnumerable<string> names,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(names);

        var found = new Dictionary<string, FruitDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            if (_byName.TryGetValue(name.Trim(), out var fruit))
            {
                found[fruit.Name] = fruit;
            }
        }

        return Task.FromResult<IReadOnlyDictionary<string, FruitDefinition>>(found);
    }
}
