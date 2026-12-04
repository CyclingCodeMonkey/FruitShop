using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.Core.Pricing.Discounts;

/// <summary>
/// Knows how to wrap a strategy for one <see cref="Catalogue.DiscountType"/>. The factory discovers providers through
/// dependency injection, so a new discount needs a new provider and registration but no change to the factory.
/// </summary>
public interface IDiscountDecoratorProvider
{
    /// <summary>Gets the discount type this provider handles. Each type may have only one provider.</summary>
    DiscountType DiscountType { get; }

    /// <summary>Wraps <paramref name="inner"/> with this provider's discount.</summary>
    /// <param name="inner">The strategy to decorate.</param>
    /// <param name="rule">The catalogue rule that supplies the discount's parameters.</param>
    IPricingStrategy Decorate(IPricingStrategy inner, DiscountRuleDefinition rule);
}
