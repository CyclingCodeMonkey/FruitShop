namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>Prompting behaviour shared by the menu commands.</summary>
internal static class ConsoleIoExtensions
{
    /// <summary>Asks a yes or no question until it is answered, or the user types cancel or input ends.</summary>
    public static Task<PromptResult<bool>> PromptYesNoAsync(
        this IConsoleIo io,
        string question,
        CancellationToken cancellationToken) =>
        io.PromptAsync(
            $"{question} (y/n)",
            (string input, out bool yes) =>
            {
                yes = ConsoleKeywords.Matches(input, ConsoleKeywords.Yes);
                return yes || ConsoleKeywords.Matches(input, ConsoleKeywords.No);
            },
            "Please answer y or n.",
            cancellationToken);

    /// <summary>Prompts until the input parses, or the user types cancel or input ends.</summary>
    public static async Task<PromptResult<T>> PromptAsync<T>(
        this IConsoleIo io,
        string prompt,
        TryParseInput<T> tryParse,
        string errorMessage,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            await io.WriteAsync($"{prompt}: ", cancellationToken);
            var line = (await io.ReadLineAsync(cancellationToken))?.Trim();

            if (line is null || ConsoleKeywords.Matches(line, ConsoleKeywords.Cancel))
            {
                return new PromptResult<T>(true, default!);
            }

            if (tryParse(line, out var value))
            {
                return new PromptResult<T>(false, value);
            }

            await io.WriteLineAsync(errorMessage, cancellationToken);
        }
    }
}
