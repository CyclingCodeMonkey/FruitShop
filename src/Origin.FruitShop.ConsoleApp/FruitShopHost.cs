using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Origin.FruitShop.ConsoleApp.Commands;
using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.DependencyInjection;
using Origin.FruitShop.Infrastructure.DependencyInjection;

namespace Origin.FruitShop.ConsoleApp;

/// <summary>The composition root. It lives apart from <c>Program</c> so tests can build exactly what the application runs.</summary>
internal static class FruitShopHost
{
    private const string TimeZoneSetting = "Shop:TimeZoneId";

    public static HostApplicationBuilder CreateBuilder(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        // Informational logs would be interleaved with the prompts.
        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        builder.ConfigureContainer(new DefaultServiceProviderFactory(
            new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }));

        var timeZoneId = builder.Configuration[TimeZoneSetting];

        builder.Services
            .AddFruitShopCore(options => options.TimeZoneId = timeZoneId ?? options.TimeZoneId)
            .AddFruitShopInMemoryPersistence()
            .AddFruitShopConsole();

        return builder;
    }

    public static IServiceCollection AddFruitShopConsole(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IConsoleIo>(_ => new ConsoleIo(Console.In, Console.Out));
        services.TryAddSingleton<IReceiptFormatter, ReceiptFormatter>();
        services.TryAddSingleton<IPriceHistoryFormatter, PriceHistoryFormatter>();

        // Adding a menu option is one new class and one line here.
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMenuCommand, NewOrderCommand>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMenuCommand, ChangePriceCommand>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMenuCommand, ViewPriceHistoryCommand>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMenuCommand, AddFruitCommand>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IMenuCommand, QuitCommand>());

        services.TryAddSingleton<MenuSession>();
        services.TryAddSingleton<MainMenu>();

        return services;
    }
}
