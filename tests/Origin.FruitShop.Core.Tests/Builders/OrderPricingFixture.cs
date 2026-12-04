using NSubstitute;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Orders;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Tests.Builders;

/// <summary>
/// Wires an <see cref="OrderPricingService"/> to NSubstitute fakes holding the baseline catalogue
/// (Apple $2.00/kg, Banana $0.30/item, Cherry $5.00/kg with 10% off from 2kg) plus any extra price entries a test adds.
/// </summary>
internal sealed class OrderPricingFixture
{
    private static readonly DateOnly _baselineDate = new(2026, 6, 1);

    public OrderPricingFixture(params FruitPrice[] extraPrices)
    {
        var fruit = new[]
        {
            new FruitDefinition("apple", "Apple"),
            new FruitDefinition("banana", "Banana"),
            new FruitDefinition(
                "cherry",
                "Cherry",
                [new DiscountRuleDefinition(DiscountType.QuantityThreshold, 2m, 10m, true)]),
        };

        var baseline = new[]
        {
            new FruitPriceBuilder().ForFruit("apple").PerKg().Priced(2.00m).WithReason("Baseline price").Build(),
            new FruitPriceBuilder().ForFruit("banana").PerItem().Priced(0.30m).WithReason("Baseline price").Build(),
            new FruitPriceBuilder().ForFruit("cherry").PerKg().Priced(5.00m).WithReason("Baseline price").Build(),
        };

        var schedules = baseline.Concat(extraPrices)
            .GroupBy(price => price.FruitId)
            .ToDictionary(group => group.Key, group => new PriceSchedule(group.Key, group));

        FruitRepository = Substitute.For<IFruitRepository>();
        FruitRepository
            .GetByNamesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var requested = call.Arg<IEnumerable<string>>().ToHashSet(StringComparer.OrdinalIgnoreCase);
                var found = fruit
                    .Where(item => requested.Contains(item.Name))
                    .ToDictionary(item => item.Name, StringComparer.OrdinalIgnoreCase);
                return Task.FromResult<IReadOnlyDictionary<string, FruitDefinition>>(found);
            });

        PriceReader = Substitute.For<IFruitPriceReader>();
        PriceReader
            .GetSchedulesAsync(Arg.Any<IEnumerable<string>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var found = call.Arg<IEnumerable<string>>()
                    .ToDictionary(id => id, id => schedules.GetValueOrDefault(id) ?? new PriceSchedule(id));
                return Task.FromResult<IReadOnlyDictionary<string, PriceSchedule>>(found);
            });

        Calendar = Substitute.For<IPricingCalendar>();
        Calendar.GetPricingDate().Returns(_baselineDate);

        var factory = new PricingStrategyFactory(
            [new PerKgPricingStrategyProvider(), new PerItemPricingStrategyProvider()],
            [new QuantityThresholdDiscountDecoratorProvider()]);

        Service = new OrderPricingService(FruitRepository, PriceReader, factory, Calendar);
    }

    public IFruitRepository FruitRepository { get; }

    public IFruitPriceReader PriceReader { get; }

    public IPricingCalendar Calendar { get; }

    public OrderPricingService Service { get; }

    public static DateOnly BaselineDate => _baselineDate;
}
