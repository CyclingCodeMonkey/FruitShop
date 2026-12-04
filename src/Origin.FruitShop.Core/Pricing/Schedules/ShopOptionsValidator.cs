using Microsoft.Extensions.Options;

namespace Origin.FruitShop.Core.Pricing.Schedules;

/// <summary>Fails start-up when the configured time zone does not exist, rather than on the first order.</summary>
internal sealed class ShopOptionsValidator : IValidateOptions<ShopOptions>
{
    public ValidateOptionsResult Validate(string? name, ShopOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.TimeZoneId))
        {
            return ValidateOptionsResult.Fail($"{nameof(ShopOptions.TimeZoneId)} is required.");
        }

        return TimeZoneInfo.TryFindSystemTimeZoneById(options.TimeZoneId, out _)
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail($"Time zone '{options.TimeZoneId}' was not found on this machine.");
    }
}
