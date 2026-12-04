namespace Origin.FruitShop.Core.Administration;

/// <summary>An optional quantity discount for a new fruit. The threshold is always inclusive.</summary>
/// <param name="Threshold">The quantity (kg or items) at which the discount starts to apply.</param>
/// <param name="PercentageOff">The percentage discount, where 10 means 10% off.</param>
public sealed record NewFruitDiscount(decimal Threshold, decimal PercentageOff);
