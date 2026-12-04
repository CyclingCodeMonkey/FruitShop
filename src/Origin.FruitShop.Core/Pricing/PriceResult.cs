using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>The breakdown of pricing one quantity of one fruit.</summary>
/// <remarks>
/// <see cref="Total"/> is derived from the subtotal and discounts so the two can never disagree.
/// <see cref="Discounts"/> is a list, so record equality compares it by reference.
/// </remarks>
public sealed record PriceResult
{
    /// <summary>Initialises a new instance of the <see cref="PriceResult"/> class.</summary>
    /// <param name="unitPrice">The price per kg or per item.</param>
    /// <param name="pricingMethod">The unit the price is quoted in.</param>
    /// <param name="subtotal">The unit price multiplied by the quantity, before discounts.</param>
    /// <param name="discounts">Discounts applied, or null for none.</param>
    public PriceResult(
        Money unitPrice,
        PricingMethod pricingMethod,
        Money subtotal,
        IReadOnlyList<AppliedDiscount>? discounts = null)
    {
        UnitPrice = unitPrice;
        PricingMethod = pricingMethod;
        Subtotal = subtotal;
        Discounts = discounts ?? [];
    }

    /// <summary>Gets the price per kg or per item.</summary>
    public Money UnitPrice { get; }

    /// <summary>Gets the unit the price is quoted in.</summary>
    public PricingMethod PricingMethod { get; }

    /// <summary>Gets the subtotal before discounts.</summary>
    public Money Subtotal { get; }

    /// <summary>Gets the discounts applied, in the order they were applied.</summary>
    public IReadOnlyList<AppliedDiscount> Discounts { get; }

    /// <summary>Gets the subtotal less all discounts (unrounded).</summary>
    public Money Total => Discounts.Aggregate(Subtotal, (running, discount) => running - discount.Amount);

    /// <summary>Returns a copy with one more discount appended.</summary>
    /// <param name="discount">The discount to add.</param>
    public PriceResult WithDiscount(AppliedDiscount discount)
    {
        ArgumentNullException.ThrowIfNull(discount);
        return new PriceResult(UnitPrice, PricingMethod, Subtotal, [.. Discounts, discount]);
    }
}
