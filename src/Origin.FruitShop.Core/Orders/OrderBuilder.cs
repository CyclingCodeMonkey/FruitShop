using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Orders;

/// <summary>
/// Builds an order line by line, merging repeat fruit into one line (case-insensitive). The merge rule lives in the
/// domain rather than the console so every front end gets the same behaviour.
/// </summary>
public sealed class OrderBuilder
{
    // Insertion-ordered so the receipt lists fruit in the order the customer asked for them.
    private readonly List<OrderLine> _lines = [];

    /// <summary>Gets the lines added so far.</summary>
    public IReadOnlyList<OrderLine> Lines => _lines;

    /// <summary>Adds a fruit and quantity, merging with an existing line for the same fruit.</summary>
    /// <param name="fruitName">The fruit name.</param>
    /// <param name="quantity">Kilograms or items.</param>
    /// <returns>This builder, for chaining.</returns>
    /// <exception cref="InvalidQuantityException">The quantity is zero or negative.</exception>
    public OrderBuilder Add(string fruitName, decimal quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fruitName);

        if (quantity <= 0m)
        {
            throw new InvalidQuantityException($"Quantity must be greater than zero, but was {quantity}.");
        }

        var name = fruitName.Trim();
        var index = _lines.FindIndex(line => string.Equals(line.FruitName, name, StringComparison.OrdinalIgnoreCase));

        if (index < 0)
        {
            _lines.Add(new OrderLine(name, quantity));
        }
        else
        {
            _lines[index] = _lines[index] with { Quantity = Combine(_lines[index].Quantity, quantity) };
        }

        return this;
    }

    private static decimal Combine(decimal existing, decimal added)
    {
        try
        {
            return existing + added;
        }
        catch (OverflowException exception)
        {
            throw new InvalidQuantityException("The combined quantity is too large.", exception);
        }
    }

    /// <summary>Creates the immutable order.</summary>
    /// <param name="pricingDate">The shop date to price on, or null to use today's shop date.</param>
    public Order Build(DateOnly? pricingDate = null) => new(_lines, pricingDate);
}
