namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when no registered provider can build a strategy for a pricing method.</summary>
public sealed class UnsupportedPricingMethodException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="UnsupportedPricingMethodException"/> class.</summary>
    public UnsupportedPricingMethodException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="UnsupportedPricingMethodException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public UnsupportedPricingMethodException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="UnsupportedPricingMethodException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public UnsupportedPricingMethodException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
