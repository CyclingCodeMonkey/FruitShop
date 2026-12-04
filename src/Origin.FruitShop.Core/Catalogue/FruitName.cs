namespace Origin.FruitShop.Core.Catalogue;

/// <summary>The rules for fruit names, shared by every place that has to decide whether two names mean the same fruit.</summary>
public static class FruitName
{
    /// <summary>The fewest letters a new fruit's name may contain.</summary>
    public const int MinimumLetters = 2;

    // English adds "es" rather than "s" after these endings, for example "Mango" and "Peach".
    private static readonly string[] _endingsThatTakeEs = ["o", "s", "x", "z", "ch", "sh"];

    /// <summary>Removes leading and trailing white space and reduces each inner run of white space to one space.</summary>
    /// <param name="name">The name as typed.</param>
    public static string Normalise(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return string.Join(' ', name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// Returns true when a name contains at least <see cref="MinimumLetters"/> letters. Digits, spaces and punctuation
    /// are allowed but do not count.
    /// </summary>
    /// <param name="name">The name to check.</param>
    public static bool HasEnoughLetters(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return name.Count(char.IsLetter) >= MinimumLetters;
    }

    /// <summary>
    /// Returns true when two names refer to the same fruit: equal ignoring case and spacing, or one a regular English
    /// plural of the other ("s", "es" or "ies"). Irregular plurals are not recognised.
    /// </summary>
    /// <param name="first">One name.</param>
    /// <param name="second">The other name.</param>
    public static bool IsSameFruit(string first, string second)
    {
        var left = Normalise(first);
        var right = Normalise(second);

        return AreEqual(left, right) || IsPluralOf(left, right) || IsPluralOf(right, left);
    }

    private static bool IsPluralOf(string plural, string singular) =>
        AreEqual(plural, singular + "s")
        || (_endingsThatTakeEs.Any(ending => singular.EndsWith(ending, StringComparison.OrdinalIgnoreCase))
            && AreEqual(plural, singular + "es"))
        || (singular.EndsWith("y", StringComparison.OrdinalIgnoreCase)
            && AreEqual(plural, singular[..^1] + "ies"));

    private static bool AreEqual(string first, string second) =>
        string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
}
