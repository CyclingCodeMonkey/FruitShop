using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Catalogue;

/// <summary>Adds to the fruit catalogue. Separate from <see cref="IFruitRepository"/> so that readers cannot write.</summary>
public interface IFruitWriter
{
    /// <summary>Adds a fruit. The duplicate check and the addition happen as one atomic step.</summary>
    /// <param name="fruit">The fruit to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <exception cref="DuplicateFruitException">The identifier or the name is already in use.</exception>
    Task AddAsync(FruitDefinition fruit, CancellationToken cancellationToken = default);
}
