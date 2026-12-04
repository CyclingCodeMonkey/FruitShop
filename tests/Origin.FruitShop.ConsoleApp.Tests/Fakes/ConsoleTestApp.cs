using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Origin.FruitShop.ConsoleApp.Commands;
using Origin.FruitShop.ConsoleApp.IO;
using Origin.FruitShop.Core.DependencyInjection;
using Origin.FruitShop.Infrastructure.DependencyInjection;

namespace Origin.FruitShop.ConsoleApp.Tests.Fakes;

/// <summary>The real application services with a scripted console and a fixed clock.</summary>
internal static class ConsoleTestApp
{
    /// <summary>Midday on Thursday 3 December 2026 in Sydney.</summary>
    public static readonly DateTimeOffset Now = new(2026, 12, 3, 1, 0, 0, TimeSpan.Zero);

    public static async Task<FakeConsoleIo> RunAsync(params string[] input) => await RunAtAsync(Now, input);

    public static async Task<FakeConsoleIo> RunAtAsync(DateTimeOffset now, params string[] input)
    {
        var io = new FakeConsoleIo(input);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddFruitShopCore().AddFruitShopInMemoryPersistence().AddFruitShopConsole();
        services.AddSingleton<IConsoleIo>(io);
        services.AddSingleton<TimeProvider>(new FakeTimeProvider(now));

        await using var provider = services.BuildServiceProvider(validateScopes: true);
        await provider.GetRequiredService<MainMenu>().RunAsync();

        return io;
    }
}
