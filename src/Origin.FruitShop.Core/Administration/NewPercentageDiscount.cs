namespace Origin.FruitShop.Core.Administration;

/// <summary>A percentage off from a quantity upwards. The threshold is always inclusive.</summary>
/// <param name="Threshold">The quantity (kg or items) at which the discount starts to apply.</param>
/// <param name="PercentageOff">The percentage discount, where 10 means 10% off.</param>
public sealed record NewPercentageDiscount(decimal Threshold, decimal PercentageOff) : NewFruitDiscount;
