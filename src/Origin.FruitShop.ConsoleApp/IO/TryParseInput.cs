namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>Attempts to turn a line of input into a value.</summary>
internal delegate bool TryParseInput<T>(string input, out T value);
