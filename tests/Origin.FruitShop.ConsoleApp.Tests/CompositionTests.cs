using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Origin.FruitShop.ConsoleApp.Commands;
using Origin.FruitShop.ConsoleApp.Formatting;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.Administration;
using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Orders;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Tests;

/// <summary>Builds the real host, with build and scope validation on, to prove the object graph is complete.</summary>
public sealed class CompositionTests
{
    public static TheoryData<Type> MainServices => new()
    {
        typeof(MainMenu),
        typeof(IConsoleIo),
        typeof(IReceiptFormatter),
        typeof(IPriceHistoryFormatter),
        typeof(IOrderPricingService),
        typeof(IPriceAdministrationService),
        typeof(IFruitAdministrationService),
        typeof(IFruitWriter),
        typeof(IPricingStrategyFactory),
        typeof(IPricingCalendar),
        typeof(IFruitRepository),
        typeof(IFruitPriceReader),
        typeof(IFruitPriceWriter),
        typeof(TimeProvider),
    };

    [Theory]
    [MemberData(nameof(MainServices))]
    public void CreateBuilder_MainService_Resolves(Type serviceType)
    {
        // Arrange
        using var host = FruitShopHost.CreateBuilder([]).Build();

        // Act
        var service = host.Services.GetRequiredService(serviceType);

        // Assert
        Assert.NotNull(service);
    }

    [Fact]
    public void CreateBuilder_MenuCommands_ResolveInKeyOrder()
    {
        // Arrange
        using var host = FruitShopHost.CreateBuilder([]).Build();

        // Act
        var commands = host.Services.GetServices<IMenuCommand>();

        // Assert
        Assert.Equal(
            [typeof(NewOrderCommand), typeof(ChangePriceCommand), typeof(ViewPriceHistoryCommand), typeof(AddFruitCommand), typeof(QuitCommand)],
            commands.OrderBy(command => command.Key, StringComparer.Ordinal).Select(command => command.GetType()));
    }

    [Fact]
    public void CreateBuilder_PriceReaderAndWriter_ShareOneStore()
    {
        // Arrange
        using var host = FruitShopHost.CreateBuilder([]).Build();

        // Act
        var reader = host.Services.GetRequiredService<IFruitPriceReader>();
        var writer = host.Services.GetRequiredService<IFruitPriceWriter>();

        // Assert
        Assert.Same(reader, writer);
    }

    [Fact]
    public void CreateBuilder_FruitRepositoryAndWriter_ShareOneStore()
    {
        // Arrange
        using var host = FruitShopHost.CreateBuilder([]).Build();

        // Act
        var repository = host.Services.GetRequiredService<IFruitRepository>();
        var writer = host.Services.GetRequiredService<IFruitWriter>();

        // Assert
        Assert.Same(repository, writer);
    }

    [Fact]
    public async Task StartAsync_UnknownTimeZoneConfigured_FailsAtStartUp()
    {
        // Arrange
        using var host = FruitShopHost.CreateBuilder(["--Shop:TimeZoneId=Not/AZone"]).Build();

        // Act
        var act = () => host.StartAsync();

        // Assert
        await Assert.ThrowsAsync<OptionsValidationException>(act);
    }
}
