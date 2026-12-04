namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when an order refers to a fruit that is not in the catalogue.</summary>
public sealed class UnknownFruitException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="UnknownFruitException"/> class.</summary>
    public UnknownFruitException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="UnknownFruitException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public UnknownFruitException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="UnknownFruitException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public UnknownFruitException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
