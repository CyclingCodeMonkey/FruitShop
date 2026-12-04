using System.Diagnostics;
using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Administration;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Adds a new fruit with its first price and, optionally, one discount.</summary>
internal sealed class AddFruitCommand(
    IConsoleIo io,
    IFruitRepository fruitRepository,
    IPricingCalendar calendar,
    IFruitAdministrationService administration) : IMenuCommand
{
    private const int DiscountTypeCount = 2;
    private const int MultiBuyIndex = 1;

    public string Key => "4";

    public string Description => "Add a new fruit";

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var request = await PromptForRequestAsync(cancellationToken);

        if (request is null || !await ConfirmAsync(request, cancellationToken))
        {
            await io.WriteLineAsync("New fruit cancelled.", cancellationToken);
            return;
        }

        var fruit = await administration.AddFruitAsync(request, cancellationToken);
        await io.WriteLineAsync($"{fruit.Name} added.", cancellationToken);
    }

    // Returns null when the user abandons any prompt.
    private async Task<NewFruitRequest?> PromptForRequestAsync(CancellationToken cancellationToken)
    {
        var name = await PromptForNameAsync(cancellationToken);
        if (name.IsCancelled)
        {
            return null;
        }

        var price = await PricePrompts.PromptForPriceAsync(io, "Price in AUD", cancellationToken);
        if (price.IsCancelled)
        {
            return null;
        }

        var method = await PricePrompts.PromptForPricingMethodAsync(io, cancellationToken);
        if (method.IsCancelled)
        {
            return null;
        }

        var from = await PricePrompts.PromptForStartDateAsync(io, calendar.GetPricingDate(), cancellationToken);
        if (from.IsCancelled)
        {
            return null;
        }

        var discount = await PromptForDiscountAsync(new Money(price.Value), method.Value, cancellationToken);

        return discount.IsCancelled
            ? null
            : new NewFruitRequest(name.Value, price.Value, method.Value, from.Value, discount.Value);
    }

    // The duplicate check happens here too, so the user finds out before answering the remaining questions.
    private async Task<PromptResult<string>> PromptForNameAsync(CancellationToken cancellationToken)
    {
        var existing = await fruitRepository.GetAllAsync(cancellationToken);

        while (true)
        {
            var name = await io.PromptAsync(
                "Name of the new fruit (or 'cancel')",
                (string input, out string value) =>
                {
                    value = FruitName.Normalise(input);
                    return FruitName.HasEnoughLetters(value);
                },
                $"Please enter a name containing at least {FruitName.MinimumLetters} letters.",
                cancellationToken);

            if (name.IsCancelled)
            {
                return name;
            }

            var match = existing.FirstOrDefault(fruit => FruitName.IsSameFruit(fruit.Name, name.Value));
            if (match is null)
            {
                return name;
            }

            await io.WriteLineAsync(
                $"'{name.Value}' is already sold as '{match.Name}'. Please enter a different name.",
                cancellationToken);
        }
    }

    // A null value means the fruit has no discount.
    private async Task<PromptResult<NewFruitDiscount?>> PromptForDiscountAsync(
        Money unitPrice,
        PricingMethod method,
        CancellationToken cancellationToken)
    {
        var wanted = await io.PromptYesNoAsync("Add a discount?", cancellationToken);
        if (wanted.IsCancelled)
        {
            return CancelledDiscount();
        }

        if (!wanted.Value)
        {
            return new PromptResult<NewFruitDiscount?>(false, null);
        }

        // A bundle is a number of items and must be a saving, so a fruit sold by weight, or free, cannot have one.
        if (method != PricingMethod.PerItem || unitPrice == Money.Zero)
        {
            return await PromptForPercentageDiscountAsync(cancellationToken);
        }

        await io.WriteLineAsync("1. Percentage off", cancellationToken);
        await io.WriteLineAsync("2. Multi-buy", cancellationToken);

        var type = await io.PromptAsync<int>(
            "Discount type number",
            (string input, out int index) => InputParser.TryParseChoice(input, DiscountTypeCount, out index),
            "Please enter one of the numbers listed.",
            cancellationToken);
        if (type.IsCancelled)
        {
            return CancelledDiscount();
        }

        return type.Value == MultiBuyIndex
            ? await PromptForMultiBuyDiscountAsync(unitPrice, cancellationToken)
            : await PromptForPercentageDiscountAsync(cancellationToken);
    }

    private async Task<PromptResult<NewFruitDiscount?>> PromptForPercentageDiscountAsync(CancellationToken cancellationToken)
    {
        var threshold = await io.PromptAsync<decimal>(
            "Discount applies from this quantity (kg or items, inclusive)",
            InputParser.TryParseDiscountQuantity,
            "Please enter a number above zero with no more than two decimal places.",
            cancellationToken);
        if (threshold.IsCancelled)
        {
            return CancelledDiscount();
        }

        var percentage = await io.PromptAsync<decimal>(
            "Percentage off",
            InputParser.TryParsePercentage,
            "Please enter a percentage above 0 and up to 100, with no more than two decimal places.",
            cancellationToken);

        return percentage.IsCancelled
            ? CancelledDiscount()
            : new PromptResult<NewFruitDiscount?>(false, new NewPercentageDiscount(threshold.Value, percentage.Value));
    }

    private async Task<PromptResult<NewFruitDiscount?>> PromptForMultiBuyDiscountAsync(
        Money unitPrice,
        CancellationToken cancellationToken)
    {
        var size = await io.PromptAsync<int>(
            "Number of items in a bundle",
            InputParser.TryParseBundleSize,
            $"Please enter a whole number of {DiscountRuleDefinition.MinimumBundleSize} or more.",
            cancellationToken);
        if (size.IsCancelled)
        {
            return CancelledDiscount();
        }

        var boughtSingly = unitPrice * size.Value;
        var bundlePrice = await io.PromptAsync(
            "Price for the bundle in AUD",
            (string input, out decimal value) => InputParser.TryParsePrice(input, out value) && new Money(value) < boughtSingly,
            $"Please enter a price in whole cents that is less than {boughtSingly}, the cost of buying {size.Value} singly.",
            cancellationToken);

        return bundlePrice.IsCancelled
            ? CancelledDiscount()
            : new PromptResult<NewFruitDiscount?>(false, new NewMultiBuyDiscount(size.Value, bundlePrice.Value));
    }

    private static PromptResult<NewFruitDiscount?> CancelledDiscount() => new(true, null);

    private static string Describe(NewFruitDiscount? discount) =>
        discount switch
        {
            null => "no discount",
            NewPercentageDiscount offer =>
                $"{DisplayFormats.Quantity(offer.PercentageOff)}% off for quantities of {DisplayFormats.Quantity(offer.Threshold)} or more",
            NewMultiBuyDiscount offer => $"{offer.BundleSize} for {new Money(offer.BundlePrice)}",
            _ => throw new UnreachableException(),
        };

    private async Task<bool> ConfirmAsync(NewFruitRequest request, CancellationToken cancellationToken)
    {
        var price = DisplayFormats.UnitPrice(new Money(request.Price), request.PricingMethod);
        var from = request.EffectiveFrom is { } start ? DisplayFormats.ShortDate(start) : "today";

        await io.WriteLineAsync($"{request.Name}: {price} from {from}, {Describe(request.Discount)}", cancellationToken);

        var answer = await io.PromptYesNoAsync("Save this fruit?", cancellationToken);

        return !answer.IsCancelled && answer.Value;
    }
}
