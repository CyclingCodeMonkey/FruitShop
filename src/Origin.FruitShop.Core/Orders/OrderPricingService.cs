using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Orders;

/// <summary>
/// Orchestrates order pricing. It only coordinates: pricing rules live in strategies and decorators, date rules in
/// <see cref="PriceSchedule"/> and <see cref="IPricingCalendar"/>, and rounding in <see cref="Money"/>.
/// </summary>
internal sealed class OrderPricingService : IOrderPricingService
{
    private readonly IFruitRepository _fruitRepository;
    private readonly IFruitPriceReader _priceReader;
    private readonly IPricingStrategyFactory _strategyFactory;
    private readonly IPricingCalendar _calendar;

    public OrderPricingService(
        IFruitRepository fruitRepository,
        IFruitPriceReader priceReader,
        IPricingStrategyFactory strategyFactory,
        IPricingCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(fruitRepository);
        ArgumentNullException.ThrowIfNull(priceReader);
        ArgumentNullException.ThrowIfNull(strategyFactory);
        ArgumentNullException.ThrowIfNull(calendar);

        _fruitRepository = fruitRepository;
        _priceReader = priceReader;
        _strategyFactory = strategyFactory;
        _calendar = calendar;
    }

    public async Task<OrderPriceResult> PriceAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        // Resolved once so an order placed around midnight cannot mix two days' prices.
        var pricingDate = order.PricingDate ?? _calendar.GetPricingDate();

        if (order.Lines.Count == 0)
        {
            return new OrderPriceResult(pricingDate, []);
        }

        var fruitByName = await _fruitRepository
            .GetByNamesAsync(order.Lines.Select(line => line.FruitName), cancellationToken)
            .ConfigureAwait(false);

        var fruitForLines = order.Lines.Select(line => (Line: line, Fruit: FindFruit(fruitByName, line.FruitName))).ToList();

        var schedules = await _priceReader
            .GetSchedulesAsync(fruitForLines.Select(item => item.Fruit.Id).Distinct(StringComparer.Ordinal), cancellationToken)
            .ConfigureAwait(false);

        var pricedLines = fruitForLines.Select(item => PriceLine(item.Line, item.Fruit, schedules, pricingDate));

        return new OrderPriceResult(pricingDate, pricedLines);
    }

    private static FruitDefinition FindFruit(IReadOnlyDictionary<string, FruitDefinition> fruitByName, string name) =>
        fruitByName.TryGetValue(name, out var fruit)
            ? fruit
            : throw new UnknownFruitException($"'{name}' is not a fruit we sell.");

    private PricedOrderLine PriceLine(
        OrderLine line,
        FruitDefinition fruit,
        IReadOnlyDictionary<string, PriceSchedule> schedules,
        DateOnly pricingDate)
    {
        var price = schedules.TryGetValue(fruit.Id, out var schedule)
            ? schedule.GetEffectivePrice(pricingDate)
            : throw new PriceNotAvailableException($"No price is available for '{fruit.Name}' on {pricingDate:yyyy-MM-dd}.");

        var result = _strategyFactory.Create(fruit, price).Calculate(line.Quantity);

        return new PricedOrderLine(
            fruit.Name,
            line.Quantity,
            price.BasePrice,
            price.PricingMethod,
            price.Reason,
            result.Subtotal.RoundToCents(),
            result.Discounts,
            result.Total.RoundToCents());
    }
}
