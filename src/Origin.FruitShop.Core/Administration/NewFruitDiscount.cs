namespace Origin.FruitShop.Core.Administration;

/// <summary>
/// An optional discount for a new fruit. A fruit is added with at most one, either a
/// <see cref="NewPercentageDiscount"/> or a <see cref="NewMultiBuyDiscount"/>.
/// </summary>
public abstract record NewFruitDiscount
{
    // Only the discounts declared in this assembly exist, so the service can handle every one.
    private protected NewFruitDiscount()
    {
    }
}
