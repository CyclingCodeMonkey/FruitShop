using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing.Discounts;

/// <summary>
/// Takes a percentage off when the quantity reaches a threshold. It works on whatever price the inner strategy
/// produced, so it applies equally to a baseline price, a seasonal price or a shortage price.
/// </summary>
internal sealed class QuantityThresholdDiscountDecorator : PricingStrategyDecorator
{
    private const decimal MaximumPercentage = 100m;

    private readonly DiscountRuleDefinition _rule;

    public QuantityThresholdDiscountDecorator(IPricingStrategy inner, DiscountRuleDefinition rule)
        : base(inner)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rule.Threshold);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rule.PercentageOff);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rule.PercentageOff, MaximumPercentage);

        if (rule.Type != DiscountType.QuantityThreshold)
        {
            throw new ArgumentException($"Rule type {rule.Type} is not a quantity threshold rule.", nameof(rule));
        }

        _rule = rule;
    }

    public override PriceResult Calculate(decimal quantity)
    {
        // The inner call validates the quantity, so a decorated strategy rejects exactly what an undecorated one does.
        var result = Inner.Calculate(quantity);

        if (!ThresholdReached(quantity))
        {
            return result;
        }

        // Discount the running total and cap it, so stacked decorators can never push the total below zero.
        var discount = result.Total.Percentage(_rule.PercentageOff).RoundToCents();
        var capped = discount > result.Total ? result.Total : discount;

        // A free item has nothing to take off, so the receipt should not show a $0.00 saving.
        if (capped == Money.Zero)
        {
            return result;
        }

        return result.WithDiscount(new AppliedDiscount(Describe(), capped));
    }

    private bool ThresholdReached(decimal quantity) =>
        _rule.Inclusive ? quantity >= _rule.Threshold : quantity > _rule.Threshold;

    private string Describe() => _rule.Inclusive
        ? FormattableString.Invariant($"{_rule.PercentageOff:0.##}% off for quantities of {_rule.Threshold:0.##} or more")
        : FormattableString.Invariant($"{_rule.PercentageOff:0.##}% off for quantities over {_rule.Threshold:0.##}");
}