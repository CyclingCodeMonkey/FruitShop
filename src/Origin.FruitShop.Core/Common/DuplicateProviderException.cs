namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown at start-up when two providers claim the same pricing method or discount type.</summary>
public sealed class DuplicateProviderException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="DuplicateProviderException"/> class.</summary>
    public DuplicateProviderException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="DuplicateProviderException"/> class with a message.</summary>
    /// <param name="message">A message describing the conflicting registration.</param>
    public DuplicateProviderException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="DuplicateProviderException"/> class with a message and cause.</summary>
    /// <param name="message">A message describing the conflicting registration.</param>
    /// <param name="innerException">The underlying cause.</param>
    public DuplicateProviderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
