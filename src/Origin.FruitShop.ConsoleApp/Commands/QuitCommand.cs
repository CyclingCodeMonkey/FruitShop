using Origin.FruitShop.ConsoleApp.IO;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Leaves the application.</summary>
internal sealed class QuitCommand(IConsoleIo io, MenuSession session) : IMenuCommand
{
    public string Key => "5";

    public string Description => "Quit";

    public Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        session.RequestExit();
        return io.WriteLineAsync("Goodbye.", cancellationToken);
    }
}
