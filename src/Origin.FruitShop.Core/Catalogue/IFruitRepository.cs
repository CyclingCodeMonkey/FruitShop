namespace Origin.FruitShop.Core.Catalogue;

/// <summary>Reads the fruit catalogue.</summary>
public interface IFruitRepository
{
    /// <summary>Gets every fruit in the catalogue.</summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task<IReadOnlyList<FruitDefinition>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Finds a fruit by name, ignoring case.</summary>
    /// <param name="name">The fruit name.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The fruit, or null when the name is unknown.</returns>
    Task<FruitDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds several fruit in one call so callers avoid one query per order line (an N+1 problem against a real database).
    /// </summary>
    /// <param name="names">The fruit names, matched ignoring case.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The fruit found, keyed by name ignoring case. Unknown names are simply absent.</returns>
    Task<IReadOnlyDictionary<string, FruitDefinition>> GetByNamesAsync(
        IEnumerable<string> names,
        CancellationToken cancellationToken = default);
}
