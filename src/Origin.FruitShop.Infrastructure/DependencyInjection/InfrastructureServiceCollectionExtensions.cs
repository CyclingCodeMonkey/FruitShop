using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Pricing.Schedules;
using Origin.FruitShop.Infrastructure.Persistence.InMemory;

namespace Origin.FruitShop.Infrastructure.DependencyInjection;

/// <summary>Registers the infrastructure services.</summary>
public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Registers the in-memory catalogue and price history, seeded from <see cref="SeedData"/>.
    /// The stores are singletons because they hold the data for the life of the process; each single store
    /// instance is exposed as both the reader and the writer.
    /// </summary>
    /// <param name="services">The service collection.</param>
    public static IServiceCollection AddFruitShopInMemoryPersistence(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton(_ => new InMemoryFruitRepository(SeedData.Fruit));
        services.TryAddSingleton<IFruitRepository>(provider => provider.GetRequiredService<InMemoryFruitRepository>());
        services.TryAddSingleton<IFruitWriter>(provider => provider.GetRequiredService<InMemoryFruitRepository>());
        services.TryAddSingleton(_ => new InMemoryFruitPriceStore(SeedData.Prices));
        services.TryAddSingleton<IFruitPriceReader>(provider => provider.GetRequiredService<InMemoryFruitPriceStore>());
        services.TryAddSingleton<IFruitPriceWriter>(provider => provider.GetRequiredService<InMemoryFruitPriceStore>());

        return services;
    }
}
