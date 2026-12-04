using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Administration;

/// <summary>A request to add a fruit to the catalogue together with its first price.</summary>
/// <param name="Name">The name of the new fruit.</param>
/// <param name="Price">The price in AUD per kg or per item.</param>
/// <param name="PricingMethod">The unit the price is quoted in.</param>
/// <param name="EffectiveFrom">The first shop date the price applies, or null for today.</param>
/// <param name="Discount">A quantity discount, or null for none.</param>
public sealed record NewFruitRequest(
    string Name,
    decimal Price,
    PricingMethod PricingMethod,
    DateOnly? EffectiveFrom,
    NewFruitDiscount? Discount = null);
