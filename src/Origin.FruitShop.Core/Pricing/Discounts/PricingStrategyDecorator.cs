namespace Origin.FruitShop.Core.Pricing.Discounts;

/// <summary>
/// Base class for the Decorator pattern: wraps an inner strategy and delegates to it by default.
/// Subclasses add behaviour (such as a discount) around the inner result, so decorators can be stacked.
/// </summary>
internal abstract class PricingStrategyDecorator : IPricingStrategy
{
    protected PricingStrategyDecorator(IPricingStrategy inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        Inner = inner;
    }

    /// <summary>Gets the wrapped strategy.</summary>
    protected IPricingStrategy Inner { get; }

    /// <inheritdoc />
    public virtual PriceResult Calculate(decimal quantity) => Inner.Calculate(quantity);
}
