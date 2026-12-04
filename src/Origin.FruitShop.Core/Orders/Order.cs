namespace Origin.FruitShop.Core.Orders;

/// <summary>An immutable set of order lines, optionally pinned to a pricing date.</summary>
/// <remarks><see cref="Lines"/> is a list, so record equality compares it by reference.</remarks>
public sealed record Order
{
    /// <summary>Initialises a new instance of the <see cref="Order"/> class.</summary>
    /// <param name="lines">The order lines.</param>
    /// <param name="pricingDate">The shop date to price on, or null to use today's shop date.</param>
    public Order(IEnumerable<OrderLine> lines, DateOnly? pricingDate = null)
    {
        ArgumentNullException.ThrowIfNull(lines);

        Lines = [.. lines];
        PricingDate = pricingDate;
    }

    /// <summary>Gets the order lines.</summary>
    public IReadOnlyList<OrderLine> Lines { get; }

    /// <summary>Gets the shop date to price on, or null to use today's shop date.</summary>
    public DateOnly? PricingDate { get; }
}
