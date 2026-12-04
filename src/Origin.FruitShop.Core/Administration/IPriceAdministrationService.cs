using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Administration;

/// <summary>Records price changes, effective now or from a future date.</summary>
public interface IPriceAdministrationService
{
    /// <summary>Validates a request and appends the new price entry to the fruit's history.</summary>
    /// <param name="request">The change to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The entry that was recorded.</returns>
    /// <exception cref="Common.UnknownFruitException">The fruit is not in the catalogue.</exception>
    /// <exception cref="Common.InvalidPriceChangeException">The request breaks a rule, such as a non-positive price or a past start date.</exception>
    Task<FruitPrice> SchedulePriceChangeAsync(PriceChangeRequest request, CancellationToken cancellationToken = default);
}
