namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when no registered provider can build a decorator for a discount type.</summary>
public sealed class UnsupportedDiscountTypeException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="UnsupportedDiscountTypeException"/> class.</summary>
    public UnsupportedDiscountTypeException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="UnsupportedDiscountTypeException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public UnsupportedDiscountTypeException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="UnsupportedDiscountTypeException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public UnsupportedDiscountTypeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
