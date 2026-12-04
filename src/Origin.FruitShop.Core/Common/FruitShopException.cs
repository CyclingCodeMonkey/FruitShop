namespace Origin.FruitShop.Core.Common;

/// <summary>
/// Base class for every domain exception. The console catches this type at the command boundary and shows a friendly message.
/// </summary>
/// <remarks>Exceptions signal broken invariants or unexpected states, not normal control flow.</remarks>
public class FruitShopException : Exception
{
    /// <summary>Initialises a new instance of the <see cref="FruitShopException"/> class.</summary>
    public FruitShopException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="FruitShopException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public FruitShopException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="FruitShopException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public FruitShopException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
