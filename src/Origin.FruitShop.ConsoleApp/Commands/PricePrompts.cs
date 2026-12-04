using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>The price questions shared by changing a price and adding a fruit.</summary>
internal static class PricePrompts
{
    public static Task<PromptResult<decimal>> PromptForPriceAsync(
        IConsoleIo io,
        string prompt,
        CancellationToken cancellationToken) =>
        io.PromptAsync<decimal>(
            prompt,
            InputParser.TryParsePrice,
            "Please enter a price of zero or more in whole cents, for example 3.99.",
            cancellationToken);

    public static async Task<PromptResult<PricingMethod>> PromptForPricingMethodAsync(
        IConsoleIo io,
        CancellationToken cancellationToken)
    {
        var methods = Enum.GetValues<PricingMethod>();

        for (var index = 0; index < methods.Length; index++)
        {
            await io.WriteLineAsync($"{index + 1}. {PricingMethodText.For(methods[index]).PriceUnit}", cancellationToken);
        }

        return await io.PromptAsync(
            "Pricing method number",
            (string input, out PricingMethod method) =>
            {
                var found = InputParser.TryParseChoice(input, methods.Length, out var index);
                method = found ? methods[index] : default;
                return found;
            },
            "Please enter one of the numbers listed.",
            cancellationToken);
    }

    public static Task<PromptResult<DateOnly>> PromptForStartDateAsync(
        IConsoleIo io,
        DateOnly today,
        CancellationToken cancellationToken) =>
        io.PromptAsync(
            $"Effective from (d/m/yyyy, Enter for today {DisplayFormats.ShortDate(today)})",
            (string input, out DateOnly value) =>
            {
                value = today;
                return input.Length == 0 || (InputParser.TryParseDate(input, out value) && value >= today);
            },
            "Please enter a date of today or later as d/m/yyyy.",
            cancellationToken);
}
