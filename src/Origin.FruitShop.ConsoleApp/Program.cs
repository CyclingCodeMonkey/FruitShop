using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Origin.FruitShop.ConsoleApp;
using Origin.FruitShop.ConsoleApp.Commands;

using var host = FruitShopHost.CreateBuilder(args).Build();
await host.StartAsync();

var stopping = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;

try
{
    await host.Services.GetRequiredService<MainMenu>().RunAsync(stopping);
}
catch (OperationCanceledException) when (stopping.IsCancellationRequested)
{
    // Ctrl+C is a normal way to leave.
}

await host.StopAsync();
