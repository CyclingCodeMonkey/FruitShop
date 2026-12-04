using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.Core.Administration;

/// <summary>A request to record a new price for a fruit.</summary>
/// <param name="FruitName">The fruit name, matched case-insensitively.</param>
/// <param name="NewPrice">The new price in AUD per kg or per item.</param>
/// <param name="PricingMethod">The unit the new price is quoted in. Changing it lets a fruit move between units.</param>
/// <param name="EffectiveFrom">The first shop date the price applies, or null for today.</param>
/// <param name="EffectiveTo">The shop date the price stops applying (exclusive), or null to stay in force until superseded.</param>
/// <param name="Reason">Why the price is changing, recorded for audit.</param>
public sealed record PriceChangeRequest(
    string FruitName,
    decimal NewPrice,
    PricingMethod PricingMethod,
    DateOnly? EffectiveFrom,
    DateOnly? EffectiveTo,
    string Reason);
