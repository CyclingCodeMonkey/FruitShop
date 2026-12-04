using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;

namespace Origin.FruitShop.ConsoleApp.Formatting;

/// <summary>The console's wording for each pricing method. A new method needs one entry here.</summary>
internal sealed record PricingMethodText(string PriceUnit, string QuantityUnit, string QuantityPrompt, bool WholeNumbersOnly)
{
    public static PricingMethodText For(PricingMethod method) => method switch
    {
        PricingMethod.PerKg => new("per kg", "kg", "Weight in kg", false),
        PricingMethod.PerItem => new("per item", "item(s)", "Number of items", true),
        _ => throw new UnsupportedPricingMethodException($"Pricing method {method} has no console wording."),
    };
}
