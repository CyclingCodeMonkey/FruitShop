using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Infrastructure.Persistence.InMemory;

/// <summary>
/// An in-memory catalogue that implements both <see cref="IFruitRepository"/> and <see cref="IFruitWriter"/>.
/// The duplicate check and the addition happen together inside one lock, and reads hand out copies.
/// </summary>
internal sealed class InMemoryFruitRepository : IFruitRepository, IFruitWriter
{
    private readonly Lock _gate = new();
    private readonly List<FruitDefinition> _all = [];
    private readonly Dictionary<string, FruitDefinition> _byName = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryFruitRepository(IEnumerable<FruitDefinition> fruit)
    {
        ArgumentNullException.ThrowIfNull(fruit);

        foreach (var item in fruit)
        {
            Append(item);
        }
    }

    public Task<IReadOnlyList<FruitDefinition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<FruitDefinition>>([.. _all]);
        }
    }

    public Task<FruitDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        lock (_gate)
        {
            _byName.TryGetValue(name.Trim(), out var fruit);
            return Task.FromResult(fruit);
        }
    }

    public Task<IReadOnlyDictionary<string, FruitDefinition>> GetByNamesAsync(
        IEnumerable<string> names,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(names);

        var found = new Dictionary<string, FruitDefinition>(StringComparer.OrdinalIgnoreCase);
        lock (_gate)
        {
            foreach (var name in names)
            {
                if (_byName.TryGetValue(name.Trim(), out var fruit))
                {
                    found[fruit.Name] = fruit;
                }
            }
        }

        return Task.FromResult<IReadOnlyDictionary<string, FruitDefinition>>(found);
    }

    public Task AddAsync(FruitDefinition fruit, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fruit);
        cancellationToken.ThrowIfCancellationRequested();

        Append(fruit);
        return Task.CompletedTask;
    }

    private void Append(FruitDefinition fruit)
    {
        lock (_gate)
        {
            var existing = _all.Find(item => item.Id == fruit.Id || FruitName.IsSameFruit(item.Name, fruit.Name));
            if (existing is not null)
            {
                throw new DuplicateFruitException($"'{fruit.Name}' is already sold as '{existing.Name}'.");
            }

            _all.Add(fruit);
            _byName.Add(fruit.Name, fruit);
        }
    }
}
