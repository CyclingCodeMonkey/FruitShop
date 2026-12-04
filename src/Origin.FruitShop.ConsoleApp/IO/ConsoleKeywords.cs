namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>Words the user can type at a prompt.</summary>
internal static class ConsoleKeywords
{
    public const string Cancel = "cancel";
    public const string Done = "done";
    public const string Yes = "y";
    public const string No = "n";

    public static bool Matches(string input, string keyword) =>
        string.Equals(input, keyword, StringComparison.OrdinalIgnoreCase);
}
