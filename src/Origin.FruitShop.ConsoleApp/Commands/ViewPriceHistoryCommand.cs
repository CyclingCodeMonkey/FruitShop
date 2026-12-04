using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>Shows a fruit's price entries.</summary>
internal sealed class ViewPriceHistoryCommand(
    IConsoleIo io,
    IFruitRepository fruitRepository,
    IFruitPriceReader priceReader,
    IPricingCalendar calendar,
    IPriceHistoryFormatter formatter) : IMenuCommand
{
    public string Key => "3";

    public string Description => "View price history";

    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var fruit = await FruitSelection.PromptAsync(io, fruitRepository, cancellationToken);
        if (fruit.IsCancelled)
        {
            return;
        }

        var schedule = await priceReader.GetScheduleAsync(fruit.Value.Id, cancellationToken);

        await io.WriteLineAsync(cancellationToken: cancellationToken);
        await io.WriteAsync(formatter.Format(fruit.Value.Name, schedule, calendar.GetPricingDate()), cancellationToken);
    }
}
