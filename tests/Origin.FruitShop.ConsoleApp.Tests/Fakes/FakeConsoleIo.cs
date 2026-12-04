using System.Text;
using Origin.FruitShop.ConsoleApp.IO;

namespace Origin.FruitShop.ConsoleApp.Tests.Fakes;

/// <summary>Replays scripted input and captures everything written.</summary>
internal sealed class FakeConsoleIo : IConsoleIo
{
    private readonly Queue<string> _input;
    private readonly StringBuilder _output = new();

    public FakeConsoleIo(params string[] input) => _input = new Queue<string>(input);

    public string Output => _output.ToString();

    public int UnreadLines => _input.Count;

    public Task<string?> ReadLineAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(_input.TryDequeue(out var line) ? line : null);

    public Task WriteAsync(string text, CancellationToken cancellationToken = default)
    {
        _output.Append(text);
        return Task.CompletedTask;
    }

    public Task WriteLineAsync(string text = "", CancellationToken cancellationToken = default)
    {
        _output.AppendLine(text);
        return Task.CompletedTask;
    }
}
