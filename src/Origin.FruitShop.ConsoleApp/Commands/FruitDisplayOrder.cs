using System.Globalization;
using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>The one order fruit are listed in on screen: ascending by name, ignoring case, however they were added.</summary>
internal static class FruitDisplayOrder
{
    private static readonly StringComparer _byName =
        StringComparer.Create(CultureInfo.GetCultureInfo("en-AU"), ignoreCase: true);

    public static async Task<IReadOnlyList<FruitDefinition>> GetAllForDisplayAsync(
        this IFruitRepository repository,
        CancellationToken cancellationToken)
    {
        var fruit = await repository.GetAllAsync(cancellationToken);

        return [.. fruit.OrderBy(item => item.Name, _byName)];
    }
}
