namespace Origin.FruitShop.ConsoleApp.IO;

/// <summary>The outcome of a prompt: either a parsed value, or the user abandoning (typing cancel or ending input).</summary>
internal readonly record struct PromptResult<T>(bool IsCancelled, T Value);
