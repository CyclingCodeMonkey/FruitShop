using Microsoft.Extensions.Logging;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Administration;

/// <summary>
/// Validates and records price changes. The date rules themselves (duplicate start dates) live in
/// <see cref="PriceSchedule"/> and are enforced atomically by the writer; this class checks the request and logs the audit trail.
/// </summary>
internal sealed partial class PriceAdministrationService : IPriceAdministrationService
{
    private readonly IFruitRepository _fruitRepository;
    private readonly IFruitPriceWriter _priceWriter;
    private readonly IPricingCalendar _calendar;
    private readonly ILogger<PriceAdministrationService> _logger;

    public PriceAdministrationService(
        IFruitRepository fruitRepository,
        IFruitPriceWriter priceWriter,
        IPricingCalendar calendar,
        ILogger<PriceAdministrationService> logger)
    {
        ArgumentNullException.ThrowIfNull(fruitRepository);
        ArgumentNullException.ThrowIfNull(priceWriter);
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(logger);

        _fruitRepository = fruitRepository;
        _priceWriter = priceWriter;
        _calendar = calendar;
        _logger = logger;
    }

    public async Task<FruitPrice> SchedulePriceChangeAsync(PriceChangeRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var today = _calendar.GetPricingDate();
        var effectiveFrom = request.EffectiveFrom ?? today;

        Validate(request, effectiveFrom, today);

        var fruit = await _fruitRepository.GetByNameAsync(request.FruitName, cancellationToken).ConfigureAwait(false)
            ?? throw new UnknownFruitException($"'{request.FruitName}' is not a fruit we sell.");

        var entry = new FruitPrice(
            fruit.Id,
            effectiveFrom,
            request.EffectiveTo,
            new Money(request.NewPrice),
            request.PricingMethod,
            request.Reason.Trim());

        await _priceWriter.AddAsync(entry, cancellationToken).ConfigureAwait(false);

        LogPriceChange(entry.FruitId, entry.BasePrice.Amount, entry.PricingMethod, entry.EffectiveFrom, entry.EffectiveTo, entry.Reason);

        return entry;
    }

    private static void Validate(PriceChangeRequest request, DateOnly effectiveFrom, DateOnly today)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.FruitName);

        if (request.NewPrice < 0m)
        {
            throw new InvalidPriceChangeException("The new price cannot be negative.");
        }

        // A fraction of a cent would be stored but displayed rounded, so the shelf price would not match the charge.
        var price = new Money(request.NewPrice);
        if (price != price.RoundToCents())
        {
            throw new InvalidPriceChangeException("The new price must be in whole cents.");
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            throw new InvalidPriceChangeException("A reason is required so the change can be audited.");
        }

        if (effectiveFrom < today)
        {
            throw new InvalidPriceChangeException(
                $"A price cannot start in the past ({effectiveFrom:yyyy-MM-dd}); today is {today:yyyy-MM-dd}.");
        }

        if (request.EffectiveTo is { } effectiveTo && effectiveTo <= effectiveFrom)
        {
            throw new InvalidPriceChangeException(
                $"The end date ({effectiveTo:yyyy-MM-dd}) must be after the start date ({effectiveFrom:yyyy-MM-dd}).");
        }
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Price change recorded for {FruitId}: {Price} {PricingMethod} from {EffectiveFrom} to {EffectiveTo}. Reason: {Reason}")]
    private partial void LogPriceChange(
        string fruitId,
        decimal price,
        Pricing.PricingMethod pricingMethod,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo,
        string reason);
}
