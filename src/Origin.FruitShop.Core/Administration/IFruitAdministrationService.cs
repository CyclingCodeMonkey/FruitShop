using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Administration;

/// <summary>Adds fruit to the catalogue.</summary>
public interface IFruitAdministrationService
{
    /// <summary>Validates and adds a new fruit with its first, open-ended price.</summary>
    /// <param name="request">The fruit to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The fruit added.</returns>
    /// <exception cref="InvalidFruitException">The name or discount is not acceptable.</exception>
    /// <exception cref="DuplicateFruitException">The fruit is already in the catalogue.</exception>
    /// <exception cref="InvalidPriceChangeException">The price or start date is not acceptable.</exception>
    Task<FruitDefinition> AddFruitAsync(NewFruitRequest request, CancellationToken cancellationToken = default);
}
