using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>Prices by item count. Only whole numbers of items are allowed.</summary>
internal sealed class PerItemPricingStrategy : IPricingStrategy
{
    private readonly Money _pricePerItem;

    public PerItemPricingStrategy(Money pricePerItem)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pricePerItem.Amount, 0m);
        _pricePerItem = pricePerItem;
    }

    public PriceResult Calculate(decimal quantity)
    {
        if (quantity <= 0m)
        {
            throw new InvalidQuantityException($"Item count must be greater than zero, but was {quantity}.");
        }

        if (quantity != decimal.Truncate(quantity))
        {
            throw new InvalidQuantityException($"Item count must be a whole number, but was {quantity}.");
        }

        return new PriceResult(_pricePerItem, PricingMethod.PerItem, _pricePerItem * quantity);
    }
}
