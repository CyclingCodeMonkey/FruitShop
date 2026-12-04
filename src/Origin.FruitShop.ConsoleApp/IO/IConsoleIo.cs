namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>The console, abstracted so that every interaction can be unit tested.</summary>
public interface IConsoleIo
{
    /// <summary>Reads one line of input.</summary>
    /// <param name="cancellationToken">A token to cancel the wait.</param>
    /// <returns>The line, or null when input has ended.</returns>
    Task<string?> ReadLineAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes text without a new line, for prompts.</summary>
    /// <param name="text">The text to write.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task WriteAsync(string text, CancellationToken cancellationToken = default);

    /// <summary>Writes text followed by a new line.</summary>
    /// <param name="text">The text to write.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    Task WriteLineAsync(string text = "", CancellationToken cancellationToken = default);
}
