namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>An <see cref="IConsoleIo"/> over a <see cref="TextReader"/> and <see cref="TextWriter"/>.</summary>
internal sealed class ConsoleIo : IConsoleIo
{
    private readonly TextReader _reader;
    private readonly TextWriter _writer;

    public ConsoleIo(TextReader reader, TextWriter writer)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(writer);

        _reader = reader;
        _writer = writer;
    }

    // The standard input reader blocks even through its async methods, so the read runs on the thread pool
    // to let Ctrl+C cancel the wait.
    public Task<string?> ReadLineAsync(CancellationToken cancellationToken = default) =>
        Task.Run(_reader.ReadLine, cancellationToken).WaitAsync(cancellationToken);

    public Task WriteAsync(string text, CancellationToken cancellationToken = default) =>
        _writer.WriteAsync(text.AsMemory(), cancellationToken);

    public Task WriteLineAsync(string text = "", CancellationToken cancellationToken = default) =>
        _writer.WriteLineAsync(text.AsMemory(), cancellationToken);
}
