using Microsoft.Extensions.Logging;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>
/// Lists and dispatches the registered commands, so adding a menu option needs no change here.
/// It is also the boundary where errors become friendly messages, so the application never crashes on a bad request.
/// </summary>
internal sealed partial class MainMenu
{
    private readonly IConsoleIo _io;
    private readonly MenuSession _session;
    private readonly ILogger<MainMenu> _logger;
    private readonly IReadOnlyList<IMenuCommand> _commands;

    public MainMenu(IConsoleIo io, IEnumerable<IMenuCommand> commands, MenuSession session, ILogger<MainMenu> logger)
    {
        ArgumentNullException.ThrowIfNull(io);
        ArgumentNullException.ThrowIfNull(commands);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(logger);

        _io = io;
        _session = session;
        _logger = logger;
        _commands = [.. commands.OrderBy(command => command.Key, StringComparer.OrdinalIgnoreCase)];

        var duplicate = _commands
            .GroupBy(command => command.Key, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicate is not null)
        {
            throw new InvalidOperationException($"More than one menu command uses the key '{duplicate.Key}'.");
        }
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        while (!_session.IsExitRequested)
        {
            await ShowOptionsAsync(cancellationToken);
            var choice = (await _io.ReadLineAsync(cancellationToken))?.Trim();

            // End of input (for example a closed pipe) ends the application rather than looping forever.
            if (choice is null)
            {
                return;
            }

            var command = _commands.FirstOrDefault(item => string.Equals(item.Key, choice, StringComparison.OrdinalIgnoreCase));
            if (command is null)
            {
                await _io.WriteLineAsync("That is not a menu option. Please try again.", cancellationToken);
                continue;
            }

            await DispatchAsync(command, cancellationToken);
        }
    }

    private async Task ShowOptionsAsync(CancellationToken cancellationToken)
    {
        await _io.WriteLineAsync(cancellationToken: cancellationToken);
        await _io.WriteLineAsync("=== Fruit Shop ===", cancellationToken);

        foreach (var command in _commands)
        {
            await _io.WriteLineAsync($"{command.Key}. {command.Description}", cancellationToken);
        }

        await _io.WriteAsync("Choose an option: ", cancellationToken);
    }

    private async Task DispatchAsync(IMenuCommand command, CancellationToken cancellationToken)
    {
        try
        {
            await command.ExecuteAsync(cancellationToken);
        }
        catch (FruitShopException exception)
        {
            await _io.WriteLineAsync($"Sorry, that could not be done. {exception.Message}", cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogCommandFailed(exception, command.Description);
            await _io.WriteLineAsync("Sorry, something unexpected went wrong. Please try again.", cancellationToken);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Menu command {Command} failed unexpectedly")]
    private partial void LogCommandFailed(Exception exception, string command);
}
