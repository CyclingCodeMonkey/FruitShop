namespace Origin.FruitShop.Core.Common;

/// <summary>Thrown when the details of a new fruit break a catalogue rule.</summary>
public sealed class InvalidFruitException : FruitShopException
{
    /// <summary>Initialises a new instance of the <see cref="InvalidFruitException"/> class.</summary>
    public InvalidFruitException()
    {
    }

    /// <summary>Initialises a new instance of the <see cref="InvalidFruitException"/> class with a message.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    public InvalidFruitException(string message)
        : base(message)
    {
    }

    /// <summary>Initialises a new instance of the <see cref="InvalidFruitException"/> class with a message and cause.</summary>
    /// <param name="message">A message suitable for showing to the user.</param>
    /// <param name="innerException">The underlying cause.</param>
    public InvalidFruitException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
