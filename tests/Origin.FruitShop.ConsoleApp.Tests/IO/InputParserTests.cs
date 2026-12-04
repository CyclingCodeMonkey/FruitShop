using Origin.FruitShop.ConsoleApp.IO;

namespace Origin.FruitShop.ConsoleApp.Tests.IO;

public sealed class InputParserTests
{
    public static TheoryData<string, DateOnly> ValidDates => new()
    {
        { "7/12/2026", new DateOnly(2026, 12, 7) },
        { "07/12/2026", new DateOnly(2026, 12, 7) },
        { "2026-12-07", new DateOnly(2026, 12, 7) },
    };

    [Theory]
    [InlineData("1.5", true)]
    [InlineData("3", true)]
    [InlineData("0", false)]
    [InlineData("-2", false)]
    [InlineData("1,5", false)]
    [InlineData("abc", false)]
    [InlineData("", false)]
    public void TryParsePositiveDecimal_Input_ReportsWhetherValid(string input, bool expected)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParsePositiveDecimal(typed, out _);

        // Assert
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData("2", true)]
    [InlineData("1.5", false)]
    public void TryParseQuantity_WholeNumbersOnly_RejectsFractions(string input, bool expected)
    {
        // Arrange
        const bool wholeNumbersOnly = true;

        // Act
        var parsed = InputParser.TryParseQuantity(input, wholeNumbersOnly, out _);

        // Assert
        Assert.Equal(expected, parsed);
    }

    [Fact]
    public void TryParsePrice_LeadingDollarSign_IsAccepted()
    {
        // Arrange
        const string typed = "$3.99";

        // Act
        var parsed = InputParser.TryParsePrice(typed, out var price);

        // Assert
        Assert.True(parsed);
        Assert.Equal(3.99m, price);
    }

    [Fact]
    public void TryParsePrice_FractionOfACent_IsRejected()
    {
        // Arrange
        const string input = "3.999";

        // Act
        var parsed = InputParser.TryParsePrice(input, out _);

        // Assert
        Assert.False(parsed);
    }

    [Theory]
    [MemberData(nameof(ValidDates))]
    public void TryParseDate_AustralianOrIsoDate_Parses(string input, DateOnly expected)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParseDate(typed, out var date);

        // Assert
        Assert.True(parsed);
        Assert.Equal(expected, date);
    }

    [Theory]
    [InlineData("12/31/2026")]
    [InlineData("7/12")]
    [InlineData("tomorrow")]
    public void TryParseDate_AmericanPartialOrWordDate_IsRejected(string input)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParseDate(typed, out _);

        // Assert
        Assert.False(parsed);
    }

    [Theory]
    [InlineData("1", true, 0)]
    [InlineData("3", true, 2)]
    [InlineData("0", false, -1)]
    [InlineData("4", false, -1)]
    [InlineData("-1", false, -1)]
    public void TryParseChoice_OneBasedNumber_ReturnsZeroBasedIndex(string input, bool expected, int expectedIndex)
    {
        // Arrange
        const int optionCount = 3;

        // Act
        var parsed = InputParser.TryParseChoice(input, optionCount, out var index);

        // Assert
        Assert.Equal(expected, parsed);
        Assert.Equal(expectedIndex, index);
    }

    public static TheoryData<string> OversizedOrNonNumericInput => new()
    {
        new string('9', 400),
        "1" + new string('0', 309),
        "1.8E+309",
        "79228162514264337593543950336",
        "Infinity",
        "-Infinity",
        "NaN",
    };

    [Theory]
    [MemberData(nameof(OversizedOrNonNumericInput))]
    public void TryParsePositiveDecimal_LargerThanSupported_IsRejectedWithoutThrowing(string input)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParsePositiveDecimal(typed, out _);

        // Assert
        Assert.False(parsed);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("0.00")]
    [InlineData("$0")]
    [InlineData("-0")]
    public void TryParsePrice_Zero_IsAccepted(string input)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParsePrice(typed, out var price);

        // Assert
        Assert.True(parsed);
        Assert.Equal(0m, price);
    }

    [Theory]
    [InlineData("-0.01")]
    [InlineData("$-1")]
    public void TryParsePrice_Negative_IsRejected(string input)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParsePrice(typed, out _);

        // Assert
        Assert.False(parsed);
    }

    [Theory]
    [InlineData("2", true)]
    [InlineData("0.01", true)]
    [InlineData("0", false)]
    [InlineData("-1", false)]
    [InlineData("1.001", false)]
    [InlineData("two", false)]
    public void TryParseDiscountQuantity_Input_AcceptsPositiveValuesToTwoPlaces(string input, bool expected)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParseDiscountQuantity(typed, out _);

        // Assert
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData("10", true)]
    [InlineData("10%", true)]
    [InlineData("100", true)]
    [InlineData("0.01", true)]
    [InlineData("0", false)]
    [InlineData("100.01", false)]
    [InlineData("10.005", false)]
    [InlineData("-5", false)]
    [InlineData("%", false)]
    public void TryParsePercentage_Input_AcceptsAboveZeroUpToOneHundred(string input, bool expected)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParsePercentage(typed, out _);

        // Assert
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData("2", true)]
    [InlineData("12", true)]
    [InlineData("1", false)]
    [InlineData("0", false)]
    [InlineData("-2", false)]
    [InlineData("2.5", false)]
    [InlineData("99999999999999999999", false)]
    public void TryParseBundleSize_Input_AcceptsWholeNumbersOfTwoOrMore(string input, bool expected)
    {
        // Arrange
        var typed = input;

        // Act
        var parsed = InputParser.TryParseBundleSize(typed, out _);

        // Assert
        Assert.Equal(expected, parsed);
    }

    [Fact]
    public void TryParsePrice_OneCent_IsAccepted()
    {
        // Arrange
        const string typed = "0.01";

        // Act
        var parsed = InputParser.TryParsePrice(typed, out var price);

        // Assert
        Assert.True(parsed);
        Assert.Equal(0.01m, price);
    }

    [Fact]
    public void TryParseChoice_NumberLargerThanAnInteger_IsRejected()
    {
        // Arrange
        const string typed = "99999999999999999999";

        // Act
        var parsed = InputParser.TryParseChoice(typed, 3, out _);

        // Assert
        Assert.False(parsed);
    }

    [Fact]
    public void TryParseDate_YearBeyondCalendarRange_IsRejected()
    {
        // Arrange
        const string typed = "1/1/99999";

        // Act
        var parsed = InputParser.TryParseDate(typed, out _);

        // Assert
        Assert.False(parsed);
    }
}
