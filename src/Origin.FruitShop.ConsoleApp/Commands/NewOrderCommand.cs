using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Orders;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Takes an order line by line and prints the receipt.</summary>
internal sealed class NewOrderCommand(
    IConsoleIo io,
    IFruitRepository fruitRepository,
    IFruitPriceReader priceReader,
    IPricingCalendar calendar,
    IOrderPricingService pricingService,
    IReceiptFormatter formatter) : IMenuCommand
{
    public string Key => "1";

    public string Description => "New order";

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        // The date is fixed when the order starts, so the receipt matches the prices the customer was shown.
        var pricingDate = calendar.GetPricingDate();
        var onSale = await LoadFruitOnSaleAsync(pricingDate, cancellationToken);
        var builder = new OrderBuilder();

        if (!await TakeLinesAsync(onSale, builder, cancellationToken))
        {
            await io.WriteLineAsync("Order cancelled.", cancellationToken);
            return;
        }

        var result = await pricingService.PriceAsync(builder.Build(pricingDate), cancellationToken);
        await io.WriteLineAsync(cancellationToken: cancellationToken);
        await io.WriteAsync(formatter.Format(result), cancellationToken);
    }

    private async Task<IReadOnlyList<FruitOnSale>> LoadFruitOnSaleAsync(DateOnly pricingDate, CancellationToken cancellationToken)
    {
        var fruit = await fruitRepository.GetAllForDisplayAsync(cancellationToken);
        var schedules = await priceReader.GetSchedulesAsync(fruit.Select(item => item.Id), cancellationToken);
        var onSale = new List<FruitOnSale>();

        foreach (var item in fruit)
        {
            // A fruit with no price today is simply not offered.
            if (schedules[item.Id].TryGetEffectivePrice(pricingDate, out var price))
            {
                onSale.Add(new FruitOnSale(item, price));
            }
        }

        return onSale;
    }

    // Returns true when the user finishes with 'done', false when they abandon the order.
    private async Task<bool> TakeLinesAsync(
        IReadOnlyList<FruitOnSale> onSale,
        OrderBuilder builder,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            await ShowPriceListAsync(onSale, cancellationToken);

            var choice = await PromptForFruitAsync(onSale, cancellationToken);
            if (choice.IsCancelled)
            {
                return false;
            }

            if (choice.Value is not { } selected)
            {
                return true;
            }

            var wording = PricingMethodText.For(selected.Price.PricingMethod);
            var quantity = await io.PromptAsync(
                wording.QuantityPrompt,
                (string input, out decimal value) => InputParser.TryParseQuantity(input, wording.WholeNumbersOnly, out value),
                wording.WholeNumbersOnly
                    ? "Please enter a whole number greater than zero."
                    : "Please enter a number greater than zero.",
                cancellationToken);

            if (quantity.IsCancelled)
            {
                return false;
            }

            builder.Add(selected.Fruit.Name, quantity.Value);
            await io.WriteLineAsync(
                $"Added {DisplayFormats.Quantity(quantity.Value)} {wording.QuantityUnit} of {selected.Fruit.Name}.",
                cancellationToken);
        }
    }

    private async Task ShowPriceListAsync(IReadOnlyList<FruitOnSale> onSale, CancellationToken cancellationToken)
    {
        await io.WriteLineAsync(cancellationToken: cancellationToken);

        for (var index = 0; index < onSale.Count; index++)
        {
            var (fruit, price) = onSale[index];
            await io.WriteLineAsync(
                $"{index + 1}. {fruit.Name}, {DisplayFormats.UnitPrice(price.BasePrice, price.PricingMethod)}",
                cancellationToken);
        }
    }

    // A null value means the user typed 'done'.
    private Task<PromptResult<FruitOnSale?>> PromptForFruitAsync(
        IReadOnlyList<FruitOnSale> onSale,
        CancellationToken cancellationToken) =>
        io.PromptAsync(
            "Fruit number, 'done' to finish or 'cancel'",
            (string input, out FruitOnSale? selected) =>
            {
                selected = InputParser.TryParseChoice(input, onSale.Count, out var index) ? onSale[index] : null;
                return selected is not null || ConsoleKeywords.Matches(input, ConsoleKeywords.Done);
            },
            "Please enter one of the numbers listed, 'done' or 'cancel'.",
            cancellationToken);
}
