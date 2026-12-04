namespace Origin.FruitShop.Core.Administration;

/// <summary>
/// A fixed price for every complete bundle of items, for example 2 for $7.00. It is allowed only for a fruit priced
/// per item, and the bundle must cost less than buying the items singly.
/// </summary>
/// <param name="BundleSize">The number of items in a bundle.</param>
/// <param name="BundlePrice">The price of one bundle in AUD.</param>
public sealed record NewMultiBuyDiscount(int BundleSize, decimal BundlePrice) : NewFruitDiscount;
