using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing.Discounts;

/// <summary>
/// Sells every complete bundle of items for a fixed price, for example 2 for $7.00. Items left over pay the unit price.
/// It applies only to per item pricing, and never raises the price when the unit price is already cheaper than the bundle.
/// </summary>
internal sealed class MultiBuyDiscountDecorator : PricingStrategyDecorator
{
    private const decimal SmallestBundle = 2m;

    private readonly DiscountRuleDefinition _rule;

    public MultiBuyDiscountDecorator(IPricingStrategy inner, DiscountRuleDefinition rule)
        : base(inner)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentOutOfRangeException.ThrowIfLessThan(rule.Threshold, SmallestBundle);
        ArgumentOutOfRangeException.ThrowIfNotEqual(rule.Threshold, decimal.Truncate(rule.Threshold));
        ArgumentOutOfRangeException.ThrowIfLessThan(rule.BundlePrice, 0m);

        if (rule.Type != DiscountType.MultiBuy)
        {
            throw new ArgumentException($"Rule type {rule.Type} is not a multi-buy rule.", nameof(rule));
        }

        _rule = rule;
    }

    public override PriceResult Calculate(decimal quantity)
    {
        // The inner call validates the quantity, so a decorated strategy rejects exactly what an undecorated one does.
        var result = Inner.Calculate(quantity);

        // A bundle is a number of items, so it means nothing while the fruit is priced by weight.
        if (result.PricingMethod != PricingMethod.PerItem)
        {
            return result;
        }

        var bundles = decimal.Floor(quantity / _rule.Threshold);
        var savingPerBundle = (result.UnitPrice * _rule.Threshold) - new Money(_rule.BundlePrice);

        if (bundles == 0m || savingPerBundle <= Money.Zero)
        {
            return result;
        }

        // Cap at the running total, so stacked decorators can never push the total below zero.
        var discount = (savingPerBundle * bundles).RoundToCents();
        var capped = discount > result.Total ? result.Total : discount;

        return capped == Money.Zero
            ? result
            : result.WithDiscount(new AppliedDiscount(Describe(), capped));
    }

    private string Describe() =>
        FormattableString.Invariant($"Multi-buy: {_rule.Threshold:0} for {new Money(_rule.BundlePrice).ToString()}");
}
