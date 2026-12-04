namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when a price change breaks a rule, such as a non-positive price or an overlapping effective date.</summary>
public sealed class InvalidPriceChangeException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="InvalidPriceChangeException"/> class.</summary>
    public InvalidPriceChangeException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="InvalidPriceChangeException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public InvalidPriceChangeException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="InvalidPriceChangeException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public InvalidPriceChangeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
