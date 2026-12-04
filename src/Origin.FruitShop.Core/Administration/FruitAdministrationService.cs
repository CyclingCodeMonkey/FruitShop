using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Administration;

/// <summary>Validates and records new fruit. Everything is checked before anything is written.</summary>
internal sealed partial class FruitAdministrationService : IFruitAdministrationService
{
    private const string FirstPriceReason = "New fruit added";

    private readonly IFruitRepository _fruitRepository;
    private readonly IFruitWriter _fruitWriter;
    private readonly IFruitPriceWriter _priceWriter;
    private readonly IPricingCalendar _calendar;
    private readonly ILogger<FruitAdministrationService> _logger;

    public FruitAdministrationService(
        IFruitRepository fruitRepository,
        IFruitWriter fruitWriter,
        IFruitPriceWriter priceWriter,
        IPricingCalendar calendar,
        ILogger<FruitAdministrationService> logger)
    {
        ArgumentNullException.ThrowIfNull(fruitRepository);
        ArgumentNullException.ThrowIfNull(fruitWriter);
        ArgumentNullException.ThrowIfNull(priceWriter);
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(logger);

        _fruitRepository = fruitRepository;
        _fruitWriter = fruitWriter;
        _priceWriter = priceWriter;
        _calendar = calendar;
        _logger = logger;
    }

    public async Task<FruitDefinition> AddFruitAsync(NewFruitRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var today = _calendar.GetPricingDate();
        var effectiveFrom = request.EffectiveFrom ?? today;
        var name = ValidateName(request.Name);
        PriceRules.ValidateAmount(request.Price);
        PriceRules.ValidateStartDate(effectiveFrom, today);
        var rules = CreateDiscountRules(request);

        await EnsureNotAlreadySoldAsync(name, cancellationToken).ConfigureAwait(false);

        var fruit = new FruitDefinition(Guid.NewGuid().ToString("N"), name, rules);
        var price = new FruitPrice(fruit.Id, effectiveFrom, null, new Money(request.Price), request.PricingMethod, FirstPriceReason);

        await _fruitWriter.AddAsync(fruit, cancellationToken).ConfigureAwait(false);

        // Once the fruit exists its price must follow, so cancellation can no longer separate the two writes.
        await _priceWriter.AddAsync(price, CancellationToken.None).ConfigureAwait(false);

        LogFruitAdded(fruit.Id, fruit.Name, price.BasePrice.Amount, price.PricingMethod, price.EffectiveFrom, rules.Count);

        return fruit;
    }

    private static string ValidateName(string name)
    {
        var normalised = FruitName.Normalise(name ?? string.Empty);

        return FruitName.HasEnoughLetters(normalised)
            ? normalised
            : throw new InvalidFruitException($"A fruit name must contain at least {FruitName.MinimumLetters} letters.");
    }

    private static IReadOnlyList<DiscountRuleDefinition> CreateDiscountRules(NewFruitRequest request) =>
        request.Discount switch
        {
            null => [],
            NewPercentageDiscount percentage => [CreatePercentageRule(percentage)],
            NewMultiBuyDiscount multiBuy => [CreateMultiBuyRule(multiBuy, request)],
            _ => throw new UnreachableException(),
        };

    private static DiscountRuleDefinition CreatePercentageRule(NewPercentageDiscount discount)
    {
        if (discount.Threshold <= 0m || !HasAllowedDecimalPlaces(discount.Threshold))
        {
            throw new InvalidFruitException("The discount quantity must be above zero, with no more than two decimal places.");
        }

        if (discount.PercentageOff <= 0m
            || discount.PercentageOff > DiscountRuleDefinition.MaximumPercentageOff
            || !HasAllowedDecimalPlaces(discount.PercentageOff))
        {
            throw new InvalidFruitException(
                "The discount percentage must be above zero and no more than 100, with no more than two decimal places.");
        }

        return new DiscountRuleDefinition(DiscountType.QuantityThreshold, discount.Threshold, discount.PercentageOff, Inclusive: true);
    }

    private static DiscountRuleDefinition CreateMultiBuyRule(NewMultiBuyDiscount discount, NewFruitRequest request)
    {
        if (request.PricingMethod != Pricing.PricingMethod.PerItem)
        {
            throw new InvalidFruitException("A multi-buy is only available for fruit priced per item.");
        }

        if (discount.BundleSize < DiscountRuleDefinition.MinimumBundleSize)
        {
            throw new InvalidFruitException($"A bundle must hold at least {DiscountRuleDefinition.MinimumBundleSize} items.");
        }

        if (discount.BundlePrice < 0m || !HasAllowedDecimalPlaces(discount.BundlePrice))
        {
            throw new InvalidFruitException("The bundle price must be zero or more, with no more than two decimal places.");
        }

        var boughtSingly = new Money(request.Price) * discount.BundleSize;
        if (new Money(discount.BundlePrice) >= boughtSingly)
        {
            throw new InvalidFruitException(
                $"The bundle price must be less than {boughtSingly}, the cost of buying {discount.BundleSize} singly.");
        }

        return DiscountRuleDefinition.MultiBuy(discount.BundleSize, discount.BundlePrice);
    }

    private static bool HasAllowedDecimalPlaces(decimal value) =>
        decimal.Round(value, DiscountRuleDefinition.MaximumDecimalPlaces) == value;

    // This check gives an early, clear answer. The writer repeats it atomically to cover concurrent additions.
    private async Task EnsureNotAlreadySoldAsync(string name, CancellationToken cancellationToken)
    {
        var all = await _fruitRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        var existing = all.FirstOrDefault(fruit => FruitName.IsSameFruit(fruit.Name, name));

        if (existing is not null)
        {
            throw new DuplicateFruitException($"'{name}' is already sold as '{existing.Name}'.");
        }
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Fruit added: {FruitId} {Name} at {Price} {PricingMethod} from {EffectiveFrom} with {DiscountCount} discount rule(s)")]
    private partial void LogFruitAdded(
        string fruitId,
        string name,
        decimal price,
        Pricing.PricingMethod pricingMethod,
        DateOnly effectiveFrom,
        int discountCount);
}
