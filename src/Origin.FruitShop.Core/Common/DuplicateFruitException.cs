namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when a fruit being added is already in the catalogue.</summary>
public sealed class DuplicateFruitException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="DuplicateFruitException"/> class.</summary>
    public DuplicateFruitException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="DuplicateFruitException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public DuplicateFruitException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="DuplicateFruitException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public DuplicateFruitException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
