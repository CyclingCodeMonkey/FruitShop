namespace Origin.FruitShop.Core.Catalogue;

/// <summary>
/// A fruit in the catalogue. Price and pricing method are intentionally absent because they change over time
/// and live in effective-dated price entries instead.
/// </summary>
/// <remarks>
/// <see cref="DiscountRules"/> is a list, so record equality compares the list by reference, not by contents.
/// Compare fruit by <see cref="Id"/>.
/// </remarks>
public sealed record FruitDefinition
{
    /// <summary>Initialises a new instance of the <see cref="FruitDefinition"/> class.</summary>
    /// <param name="id">A stable identifier that price entries refer to.</param>
    /// <param name="name">The display name, matched case-insensitively by the repository.</param>
    /// <param name="discountRules">The discount rules that apply, or null for none.</param>
    public FruitDefinition(string id, string name, IReadOnlyList<DiscountRuleDefinition>? discountRules = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = id;
        Name = name;
        DiscountRules = discountRules ?? [];
    }

    /// <summary>Gets the stable identifier.</summary>
    public string Id { get; }

    /// <summary>Gets the display name.</summary>
    public string Name { get; }

    /// <summary>Gets the discount rules, applied in order by wrapping the base strategy.</summary>
    public IReadOnlyList<DiscountRuleDefinition> DiscountRules { get; }
}
