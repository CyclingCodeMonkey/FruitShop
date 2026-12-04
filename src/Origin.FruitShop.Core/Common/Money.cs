using System.Globalization;

namespace Origin.FruitShop.Core.Common;

/// <summary>
/// An amount of Australian dollars. The shop is AUD only (multi-currency is out of scope), so no currency code is carried.
/// </summary>
/// <remarks>
/// Arithmetic that overflows throws <see cref="AmountTooLargeException"/>. Money is deliberately minimal. It exists so that the rounding policy lives in exactly one place
/// (<see cref="RoundToCents"/>) rather than being repeated wherever an amount is calculated.
/// </remarks>
/// <param name="Amount">The unrounded decimal amount in dollars.</param>
public readonly record struct Money(decimal Amount) : IComparable<Money>
{
    private const int CentDecimalPlaces = 2;
    private const decimal PercentDivisor = 100m;
    private static readonly CultureInfo _formatCulture = CultureInfo.GetCultureInfo("en-AU");

    /// <summary>Gets a zero amount.</summary>
    public static Money Zero => new(0m);

    /// <summary>Adds two amounts.</summary>
    public static Money operator +(Money left, Money right)
    {
        try
        {
            return new Money(left.Amount + right.Amount);
        }
        catch (OverflowException exception)
        {
            throw TooLarge(exception);
        }
    }

    /// <summary>Subtracts <paramref name="right"/> from <paramref name="left"/>.</summary>
    public static Money operator -(Money left, Money right)
    {
        try
        {
            return new Money(left.Amount - right.Amount);
        }
        catch (OverflowException exception)
        {
            throw TooLarge(exception);
        }
    }

    /// <summary>Multiplies an amount (typically a unit price) by a quantity.</summary>
    public static Money operator *(Money money, decimal quantity)
    {
        try
        {
            return new Money(money.Amount * quantity);
        }
        catch (OverflowException exception)
        {
            throw TooLarge(exception);
        }
    }

    /// <summary>Multiplies an amount (typically a unit price) by a quantity.</summary>
    public static Money operator *(decimal quantity, Money money) => money * quantity;

    /// <summary>Returns true when <paramref name="left"/> is less than <paramref name="right"/>.</summary>
    public static bool operator <(Money left, Money right) => left.Amount < right.Amount;

    /// <summary>Returns true when <paramref name="left"/> is greater than <paramref name="right"/>.</summary>
    public static bool operator >(Money left, Money right) => left.Amount > right.Amount;

    /// <summary>Returns true when <paramref name="left"/> is less than or equal to <paramref name="right"/>.</summary>
    public static bool operator <=(Money left, Money right) => left.Amount <= right.Amount;

    /// <summary>Returns true when <paramref name="left"/> is greater than or equal to <paramref name="right"/>.</summary>
    public static bool operator >=(Money left, Money right) => left.Amount >= right.Amount;

    /// <summary>Adds two amounts. Named alternate for the <c>+</c> operator.</summary>
    public static Money Add(Money left, Money right) => left + right;

    /// <summary>Subtracts two amounts. Named alternate for the <c>-</c> operator.</summary>
    public static Money Subtract(Money left, Money right) => left - right;

    /// <summary>Multiplies an amount by a quantity. Named alternate for the <c>*</c> operator.</summary>
    public static Money Multiply(Money money, decimal quantity) => money * quantity;

    /// <summary>Returns the given percentage of this amount, for example 10 for 10%. The result is not rounded.</summary>
    public Money Percentage(decimal percent)
    {
        try
        {
            return new Money(Amount * percent / PercentDivisor);
        }
        catch (OverflowException exception)
        {
            throw TooLarge(exception);
        }
    }

    /// <summary>
    /// Rounds to whole cents, with midpoints rounded away from zero (so 5.985 becomes 5.99).
    /// This is the single place the shop's rounding policy is defined.
    /// </summary>
    public Money RoundToCents() => new(Math.Round(Amount, CentDecimalPlaces, MidpointRounding.AwayFromZero));

    /// <inheritdoc />
    public int CompareTo(Money other) => Amount.CompareTo(other.Amount);

    /// <summary>Formats the amount as AUD currency using the en-AU culture, for example <c>$9.00</c>.</summary>
    public override string ToString() => Amount.ToString("C2", _formatCulture);

    // Translated so the console reports an oversized order as a domain problem rather than an unexpected crash.
    private static AmountTooLargeException TooLarge(OverflowException cause) =>
        new("That amount is too large to calculate. Please use a smaller quantity or price.", cause);
}
