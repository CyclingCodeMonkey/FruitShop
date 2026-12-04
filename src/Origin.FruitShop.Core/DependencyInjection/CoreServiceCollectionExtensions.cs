using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Origin.FruitShop.Core.Administration;
using Origin.FruitShop.Core.Orders;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Discounts;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.DependencyInjection;

/// <summary>Registers the core domain and application services.</summary>
public static class CoreServiceCollectionExtensions
{
    /// <summary>
    /// Registers pricing, ordering and administration services. Every service here is stateless, so they are all singletons.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional shop settings, such as the time zone.</param>
    public static IServiceCollection AddFruitShopCore(this IServiceCollection services, Action<ShopOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        // TryAdd so a test or host can register its own clock first and have it win.
        services.TryAddSingleton(TimeProvider.System);

        var options = services.AddOptions<ShopOptions>();
        if (configure is not null)
        {
            options.Configure(configure);
        }

        options.ValidateOnStart();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<ShopOptions>, ShopOptionsValidator>());

        services.TryAddSingleton<IPricingCalendar, PricingCalendar>();

        // Providers are the extension points: add one more line here and the factory picks it up unchanged.
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IBasePricingStrategyProvider, PerKgPricingStrategyProvider>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IBasePricingStrategyProvider, PerItemPricingStrategyProvider>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IDiscountDecoratorProvider, QuantityThresholdDiscountDecoratorProvider>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IDiscountDecoratorProvider, MultiBuyDiscountDecoratorProvider>());

        services.TryAddSingleton<IPricingStrategyFactory, PricingStrategyFactory>();
        services.TryAddSingleton<IOrderPricingService, OrderPricingService>();
        services.TryAddSingleton<IPriceAdministrationService, PriceAdministrationService>();
        services.TryAddSingleton<IFruitAdministrationService, FruitAdministrationService>();

        return services;
    }
}
