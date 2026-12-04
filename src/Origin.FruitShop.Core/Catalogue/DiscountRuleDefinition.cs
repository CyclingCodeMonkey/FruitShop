namespace Origin.FruitShop.Core.Catalogue;

/// <summary>Describes one discount rule attached to a fruit. The values are data so they can change without a deployment.</summary>
/// <param name="Type">The kind of rule.</param>
/// <param name="Threshold">The quantity (kg or items) at which the rule starts to apply.</param>
/// <param name="PercentageOff">The percentage discount, where 10 means 10% off.</param>
/// <param name="Inclusive">When true the rule applies at exactly the threshold; when false only above it.</param>
public sealed record DiscountRuleDefinition(DiscountType Type, decimal Threshold, decimal PercentageOff, bool Inclusive);
