using Origin.FruitShop.ConsoleApp.IO;

namespace Origin.FruitShop.ConsoleApp.Tests.IO;

public sealed class ConsoleIoTests
{
    [Fact]
    public async Task ReadLineAsync_ReaderHasText_ReturnsLine()
    {
        // Arrange
        using var reader = new StringReader("hello");
        await using var writer = new StringWriter();
        var io = new ConsoleIo(reader, writer);

        // Act
        var line = await io.ReadLineAsync();

        // Assert
        Assert.Equal("hello", line);
    }

    [Fact]
    public async Task ReadLineAsync_EndOfInput_ReturnsNull()
    {
        // Arrange
        using var reader = new StringReader(string.Empty);
        await using var writer = new StringWriter();
        var io = new ConsoleIo(reader, writer);

        // Act
        var line = await io.ReadLineAsync();

        // Assert
        Assert.Null(line);
    }

    [Fact]
    public async Task WriteAsyncAndWriteLineAsync_Text_GoesToWriter()
    {
        // Arrange
        using var reader = new StringReader(string.Empty);
        await using var writer = new StringWriter();
        var io = new ConsoleIo(reader, writer);

        // Act
        await io.WriteAsync("a");
        await io.WriteLineAsync("b");

        // Assert
        Assert.Equal("ab" + Environment.NewLine, writer.ToString());
    }

    [Fact]
    public async Task ReadLineAsync_AlreadyCancelled_Throws()
    {
        // Arrange
        using var reader = new StringReader("hello");
        await using var writer = new StringWriter();
        var io = new ConsoleIo(reader, writer);
        var cancelled = new CancellationToken(canceled: true);

        // Act
        var act = () => io.ReadLineAsync(cancelled);

        // Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(act);
    }
}
