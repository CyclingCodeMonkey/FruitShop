using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Catalogue;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Asks the user to pick a fruit from a numbered list.</summary>
internal static class FruitSelection
{
    public static async Task<PromptResult<FruitDefinition>> PromptAsync(
        IConsoleIo io,
        IFruitRepository repository,
        CancellationToken cancellationToken)
    {
        var fruit = await repository.GetAllForDisplayAsync(cancellationToken);

        for (var index = 0; index < fruit.Count; index++)
        {
            await io.WriteLineAsync($"{index + 1}. {fruit[index].Name}", cancellationToken);
        }

        return await io.PromptAsync(
            "Fruit number (or 'cancel')",
            (string input, out FruitDefinition selected) =>
            {
                var found = InputParser.TryParseChoice(input, fruit.Count, out var choice);
                selected = found ? fruit[choice] : null!;
                return found;
            },
            "Please enter one of the numbers listed.",
            cancellationToken);
    }
}
