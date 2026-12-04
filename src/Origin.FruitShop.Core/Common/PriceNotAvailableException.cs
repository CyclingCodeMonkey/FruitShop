namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when no price entry covers the requested pricing date.</summary>
public sealed class PriceNotAvailableException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="PriceNotAvailableException"/> class.</summary>
    public PriceNotAvailableException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="PriceNotAvailableException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public PriceNotAvailableException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="PriceNotAvailableException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public PriceNotAvailableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
