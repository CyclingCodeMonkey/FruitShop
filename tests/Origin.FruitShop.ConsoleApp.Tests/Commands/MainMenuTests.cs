using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Origin.FruitShop.ConsoleApp.Commands;
using Origin.FruitShop.ConsoleApp.Tests.Fakes;
using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.ConsoleApp.Tests.Commands;

public sealed class MainMenuTests
{
    private static IMenuCommand Command(string key, string description = "Option")
    {
        var command = Substitute.For<IMenuCommand>();
        command.Key.Returns(key);
        command.Description.Returns(description);
        return command;
    }

    private static MainMenu CreateMenu(FakeConsoleIo io, MenuSession session, params IMenuCommand[] commands) =>
        new(io, commands, session, NullLogger<MainMenu>.Instance);

    [Fact]
    public async Task RunAsync_Quit_StopsWithoutReadingFurtherInput()
    {
        // Arrange
        string[] input = ["5", "1"];

        // Act
        var io = await ConsoleTestApp.RunAsync(input);

        // Assert
        Assert.Contains("Goodbye.", io.Output, StringComparison.Ordinal);
        Assert.Equal(1, io.UnreadLines);
    }

    [Fact]
    public async Task RunAsync_EndOfInput_Returns()
    {
        // Arrange
        var io = new FakeConsoleIo();
        var menu = CreateMenu(io, new MenuSession(), Command("1", "Something"));

        // Act
        await menu.RunAsync();

        // Assert
        Assert.Contains("1. Something", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RunAsync_NewlyRegisteredCommand_IsListedAndDispatched()
    {
        // Arrange
        var extra = Command("9", "Stock take");
        var io = new FakeConsoleIo("9");
        var menu = CreateMenu(io, new MenuSession(), extra);

        // Act
        await menu.RunAsync();

        // Assert
        Assert.Contains("9. Stock take", io.Output, StringComparison.Ordinal);
        await extra.Received(1).ExecuteAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RunAsync_UnknownOption_ShowsMessage()
    {
        // Arrange
        var io = new FakeConsoleIo("x");
        var menu = CreateMenu(io, new MenuSession(), Command("1"));

        // Act
        await menu.RunAsync();

        // Assert
        Assert.Contains("That is not a menu option.", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RunAsync_CommandThrowsDomainException_ShowsFriendlyMessageAndContinues()
    {
        // Arrange
        var failing = Command("1");
        failing.ExecuteAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new UnknownFruitException("'Durian' is not a fruit we sell."));
        var io = new FakeConsoleIo("1", "1");
        var menu = CreateMenu(io, new MenuSession(), failing);

        // Act
        await menu.RunAsync();

        // Assert
        Assert.Contains("Sorry, that could not be done. 'Durian' is not a fruit we sell.", io.Output, StringComparison.Ordinal);
        await failing.Received(2).ExecuteAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RunAsync_CommandThrowsUnexpectedException_DoesNotCrash()
    {
        // Arrange
        var failing = Command("1");
        failing.ExecuteAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("boom"));
        var io = new FakeConsoleIo("1");
        var menu = CreateMenu(io, new MenuSession(), failing);

        // Act
        await menu.RunAsync();

        // Assert
        Assert.Contains("something unexpected went wrong", io.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("boom", io.Output, StringComparison.Ordinal);
    }

    [Fact]
    public void Constructor_DuplicateKeys_Throws()
    {
        // Arrange
        IMenuCommand[] commands = [Command("1"), Command("1")];

        // Act
        var act = () => CreateMenu(new FakeConsoleIo(), new MenuSession(), commands);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
