namespace Origin.FruitShop.Core.Catalogue;

/// <summary>Describes one discount rule attached to a fruit. The values are data so they can change without a deployment.</summary>
/// <param name="Type">The kind of rule.</param>
/// <param name="Threshold">The quantity (kg or items) at which the rule starts to apply; for a multi-buy, the bundle size.</param>
/// <param name="PercentageOff">The percentage discount, where 10 means 10% off.</param>
/// <param name="Inclusive">When true the rule applies at exactly the threshold; when false only above it.</param>
public sealed record DiscountRuleDefinition(DiscountType Type, decimal Threshold, decimal PercentageOff, bool Inclusive)
{
    /// <summary>The largest percentage that can be taken off.</summary>
    public const decimal MaximumPercentageOff = 100m;

    /// <summary>The decimal places allowed in a newly entered threshold or percentage, matching what a receipt shows.</summary>
    public const int MaximumDecimalPlaces = 2;

    /// <summary>The fewest items that make a bundle.</summary>
    public const int MinimumBundleSize = 2;

    /// <summary>Gets the price of one complete bundle. Used only by <see cref="DiscountType.MultiBuy"/> rules.</summary>
    public decimal BundlePrice { get; init; }

    /// <summary>Creates a rule that sells every complete bundle of items for a fixed price.</summary>
    /// <param name="bundleSize">The number of items in a bundle.</param>
    /// <param name="bundlePrice">The price of one bundle in AUD.</param>
    public static DiscountRuleDefinition MultiBuy(int bundleSize, decimal bundlePrice) =>
        new(DiscountType.MultiBuy, bundleSize, PercentageOff: 0m, Inclusive: true) { BundlePrice = bundlePrice };
}
