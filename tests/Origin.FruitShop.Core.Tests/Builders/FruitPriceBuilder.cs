using Origin.FruitShop.Core.Common;
using Origin.FruitShop.Core.Pricing;
using Origin.FruitShop.Core.Pricing.Schedules;

namespace Origin.FruitShop.Core.Tests.Builders;

/// <summary>Builds <see cref="FruitPrice"/> instances with sensible defaults so tests only state what matters.</summary>
internal sealed class FruitPriceBuilder
{
    private string _fruitId = "cherry";
    private DateOnly _effectiveFrom = new(2026, 1, 1);
    private DateOnly? _effectiveTo;
    private Money _basePrice = new(5.00m);
    private PricingMethod _pricingMethod = PricingMethod.PerKg;
    private string _reason = "Test price";

    public FruitPriceBuilder ForFruit(string fruitId)
    {
        _fruitId = fruitId;
        return this;
    }

    public FruitPriceBuilder From(int year, int month, int day)
    {
        _effectiveFrom = new DateOnly(year, month, day);
        return this;
    }

    public FruitPriceBuilder Until(int year, int month, int day)
    {
        _effectiveTo = new DateOnly(year, month, day);
        return this;
    }

    public FruitPriceBuilder OpenEnded()
    {
        _effectiveTo = null;
        return this;
    }

    public FruitPriceBuilder Priced(decimal amount)
    {
        _basePrice = new Money(amount);
        return this;
    }

    public FruitPriceBuilder PerKg()
    {
        _pricingMethod = PricingMethod.PerKg;
        return this;
    }

    public FruitPriceBuilder PerItem()
    {
        _pricingMethod = PricingMethod.PerItem;
        return this;
    }

    public FruitPriceBuilder WithReason(string reason)
    {
        _reason = reason;
        return this;
    }

    public FruitPrice Build() =>
        new(_fruitId, _effectiveFrom, _effectiveTo, _basePrice, _pricingMethod, _reason);
}
