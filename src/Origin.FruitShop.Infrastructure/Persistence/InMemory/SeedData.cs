using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Infrastructure.Persistence.InMemory;

/// <summary>
/// The shop's starting catalogue and prices. Everything the business might change, including the cherry discount
/// threshold and whether it is inclusive, is data here rather than code in the pricing classes.
/// </summary>
public static class SeedData
{
    /// <summary>Identifier of the apple.</summary>
    public const string AppleId = "apple";

    /// <summary>Identifier of the banana.</summary>
    public const string BananaId = "banana";

    /// <summary>Identifier of the cherry.</summary>
    public const string CherryId = "cherry";

    /// <summary>Identifier of the orange.</summary>
    public const string OrangeId = "orange";

    /// <summary>Identifier of the punnet of strawberries.</summary>
    public const string StrawberryId = "strawberry-punnet";

    private const int StrawberryBundleSize = 2;
    private const decimal StrawberryBundlePrice = 7.00m;

    private const string BaselineReason = "Baseline price";
    private const decimal CherryDiscountThresholdKg = 2m;
    private const decimal CherryDiscountPercentage = 10m;

    private const decimal OrangeDiscountThresholdKg = 3m;
    private const decimal OrangeDiscountPercentage = 9m;

    // The brief says "more than 2kg", which is read here as "2kg or more" (inclusive); see the README.
    private const bool CherryDiscountInclusive = true;
    private const bool OrangeDiscountInclusive = false;

    private static readonly DateOnly _baselineStart = new(2026, 1, 1);

    /// <summary>Gets the seed fruit catalogue.</summary>
    public static IReadOnlyList<FruitDefinition> Fruit { get; } =
    [
        new FruitDefinition(AppleId, "Apple"),
        new FruitDefinition(BananaId, "Banana"),
        new  FruitDefinition(OrangeId, "Orange",
        [new DiscountRuleDefinition( DiscountType.QuantityThreshold,
                OrangeDiscountThresholdKg,
                OrangeDiscountPercentage, OrangeDiscountInclusive)]),
        new  FruitDefinition(CherryId,
            "Cherry",
            [new DiscountRuleDefinition(
                DiscountType.QuantityThreshold,
                CherryDiscountThresholdKg,
                CherryDiscountPercentage,
                CherryDiscountInclusive)]),
        new FruitDefinition(
            StrawberryId,
            "Strawberry (punnet)",
            [DiscountRuleDefinition.MultiBuy(StrawberryBundleSize, StrawberryBundlePrice)]),
    ];

    /// <summary>Gets the seed price entries, all open ended from 1 January 2026 and in AUD.</summary>
    public static IReadOnlyList<FruitPrice> Prices { get; } =
    [
        new FruitPrice(AppleId, _baselineStart, null, new Money(2.00m), PricingMethod.PerKg, BaselineReason),
        new FruitPrice(BananaId, _baselineStart, null, new Money(0.30m), PricingMethod.PerItem, BaselineReason),
        new FruitPrice(CherryId, _baselineStart, null, new Money(5.00m), PricingMethod.PerKg, BaselineReason),
        new FruitPrice(OrangeId, _baselineStart, null, new Money(4.99m), PricingMethod.PerKg, BaselineReason),
        new FruitPrice(StrawberryId, _baselineStart, null, new Money(4.00m), PricingMethod.PerItem, BaselineReason),
    ];
}
