namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when a money calculation exceeds the largest amount that can be represented.</summary>
public sealed class AmountTooLargeException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="AmountTooLargeException"/> class.</summary>
    public AmountTooLargeException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="AmountTooLargeException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public AmountTooLargeException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="AmountTooLargeException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public AmountTooLargeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
