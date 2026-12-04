namespace Origin.FruitShop.Core.Catalogue;

/// <summary>The kinds of per-fruit discount rule the catalogue can describe.</summary>
/// <remarks>
/// Adding a value here is a small edit, but the behaviour for it is added through a new
/// <c>IDiscountDecoratorProvider</c> without touching the factory.
/// </remarks>
public enum DiscountType
{
    /// <summary>A percentage off when the quantity reaches a threshold.</summary>
    QuantityThreshold,

    /// <summary>A fixed price for every complete bundle of items, for example 2 for $7.00.</summary>
    MultiBuy,
}
