using Origin.FruitShop.Core.Common;

namespace Origin.FruitShop.Core.Pricing;

/// <summary>Prices by weight. Fractional kilograms are allowed.</summary>
internal sealed class PerKgPricingStrategy : IPricingStrategy
{
    private readonly Money _pricePerKg;

    public PerKgPricingStrategy(Money pricePerKg)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pricePerKg.Amount, 0m);
        _pricePerKg = pricePerKg;
    }

    public PriceResult Calculate(decimal quantity)
    {
        if (quantity <= 0m)
        {
            throw new InvalidQuantityException($"Weight must be greater than zero, but was {quantity} kg.");
        }

        return new PriceResult(_pricePerKg, PricingMethod.PerKg, _pricePerKg * quantity);
    }
}
