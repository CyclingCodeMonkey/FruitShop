using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Orders;

/// <summary>The result of pricing an order.</summary>
/// <remarks><see cref="Lines"/> is a list, so record equality compares it by reference.</remarks>
public sealed record OrderPriceResult
{
    /// <summary>Initialises a new instance of the <see cref="OrderPriceResult"/> class.</summary>
    /// <param name="pricingDate">The shop date every line was priced on.</param>
    /// <param name="lines">The priced lines.</param>
    public OrderPriceResult(DateOnly pricingDate, IEnumerable<PricedOrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        PricingDate = pricingDate;
        Lines = [.. lines];

        // Summed here so an order too large to total fails while pricing, not later while printing.
        Total = Lines.Aggregate(Money.Zero, (sum, line) => sum + line.LineTotal);
    }

    /// <summary>Gets the shop date every line was priced on.</summary>
    public DateOnly PricingDate { get; }

    /// <summary>Gets the priced lines.</summary>
    public IReadOnlyList<PricedOrderLine> Lines { get; }

    /// <summary>Gets the grand total, the sum of the already rounded line totals so the receipt always adds up.</summary>
    public Money Total { get; }
}
