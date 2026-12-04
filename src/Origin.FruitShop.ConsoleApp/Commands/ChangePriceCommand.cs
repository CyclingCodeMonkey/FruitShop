using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Administration;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Records a new price for a fruit, effective today or from a future date.</summary>
internal sealed class ChangePriceCommand(
    IConsoleIo io,
    IFruitRepository fruitRepository,
    IPricingCalendar calendar,
    IPriceAdministrationService administration) : IMenuCommand
{
    public string Key => "2";

    public string Description => "Change a fruit price";

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var request = await PromptForRequestAsync(cancellationToken);

        if (request is null || !await ConfirmAsync(request, cancellationToken))
        {
            await io.WriteLineAsync("Price change cancelled.", cancellationToken);
            return;
        }

        await administration.SchedulePriceChangeAsync(request, cancellationToken);
        await io.WriteLineAsync("Price change saved.", cancellationToken);
    }

    // Returns null when the user abandons any prompt.
    private async Task<PriceChangeRequest?> PromptForRequestAsync(CancellationToken cancellationToken)
    {
        var fruit = await FruitSelection.PromptAsync(io, fruitRepository, cancellationToken);
        if (fruit.IsCancelled)
        {
            return null;
        }

        var price = await io.PromptAsync<decimal>(
            "New price in AUD",
            InputParser.TryParsePrice,
            "Please enter a price of zero or more in whole cents, for example 3.99.",
            cancellationToken);
        if (price.IsCancelled)
        {
            return null;
        }

        var method = await PromptForPricingMethodAsync(cancellationToken);
        if (method.IsCancelled)
        {
            return null;
        }

        var from = await PromptForStartDateAsync(cancellationToken);
        if (from.IsCancelled)
        {
            return null;
        }

        var until = await PromptForEndDateAsync(from.Value, cancellationToken);
        if (until.IsCancelled)
        {
            return null;
        }

        var reason = await io.PromptAsync(
            "Reason for the change",
            (string input, out string value) =>
            {
                value = input;
                return input.Length > 0;
            },
            "A reason is required.",
            cancellationToken);

        return reason.IsCancelled
            ? null
            : new PriceChangeRequest(fruit.Value.Name, price.Value, method.Value, from.Value, until.Value, reason.Value);
    }

    private async Task<PromptResult<PricingMethod>> PromptForPricingMethodAsync(CancellationToken cancellationToken)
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

    private Task<PromptResult<DateOnly>> PromptForStartDateAsync(CancellationToken cancellationToken)
    {
        var today = calendar.GetPricingDate();

        return io.PromptAsync(
            $"Effective from (d/m/yyyy, Enter for today {DisplayFormats.ShortDate(today)})",
            (string input, out DateOnly value) =>
            {
                value = today;
                return input.Length == 0 || (InputParser.TryParseDate(input, out value) && value >= today);
            },
            "Please enter a date of today or later as d/m/yyyy.",
            cancellationToken);
    }

    private Task<PromptResult<DateOnly?>> PromptForEndDateAsync(DateOnly from, CancellationToken cancellationToken) =>
        io.PromptAsync(
            "Ends on, exclusive (d/m/yyyy, Enter for no end date)",
            (string input, out DateOnly? value) =>
            {
                value = InputParser.TryParseDate(input, out var date) && date > from ? date : null;
                return input.Length == 0 || value is not null;
            },
            "Please enter a date after the start date as d/m/yyyy, or just press Enter.",
            cancellationToken);

    private async Task<bool> ConfirmAsync(PriceChangeRequest request, CancellationToken cancellationToken)
    {
        var from = request.EffectiveFrom is { } start ? DisplayFormats.ShortDate(start) : "today";
        var until = request.EffectiveTo is { } end ? $" until {DisplayFormats.ShortDate(end)}" : string.Empty;
        var price = DisplayFormats.UnitPrice(new Money(request.NewPrice), request.PricingMethod);

        await io.WriteLineAsync($"{request.FruitName}: {price} from {from}{until} ({request.Reason})", cancellationToken);

        var answer = await io.PromptAsync(
            "Save this change? (y/n)",
            (string input, out bool confirmed) =>
            {
                confirmed = ConsoleKeywords.Matches(input, ConsoleKeywords.Yes);
                return confirmed || ConsoleKeywords.Matches(input, ConsoleKeywords.No);
            },
            "Please answer y or n.",
            cancellationToken);

        return !answer.IsCancelled && answer.Value;
    }
}
