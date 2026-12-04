namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when a quantity is not valid for the fruit's pricing method (zero, negative or fractional items).</summary>
public sealed class InvalidQuantityException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="InvalidQuantityException"/> class.</summary>
    public InvalidQuantityException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="InvalidQuantityException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public InvalidQuantityException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="InvalidQuantityException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public InvalidQuantityException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
