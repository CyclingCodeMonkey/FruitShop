using Origin.FruitShop.Core.Catalogue;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.ConsoleApp.Commands;

/// <summary>A fruit together with the price entry in effect on the order's pricing date.</summary>
internal sealed record FruitOnSale(FruitDefinition Fruit, FruitPrice Price);
