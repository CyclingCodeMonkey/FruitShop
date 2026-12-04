using System.Text;
using Origin.FruitShop.Core.Orders;

namespace Origin.FruitShop.ConsoleApp.Formatting;

internal sealed class ReceiptFormatter : IReceiptFormatter
{
    private const int LabelWidth = 48;
    private const int AmountWidth = 10;

    public string Format(OrderPriceResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        var receipt = new StringBuilder()
            .AppendLine("--- Receipt ---")
            .Append("Pricing date: ").AppendLine(DisplayFormats.LongDate(result.PricingDate))
            .AppendLine();

        foreach (var line in result.Lines)
        {
            var quantityUnit = PricingMethodText.For(line.PricingMethod).QuantityUnit;
            var unitPrice = DisplayFormats.UnitPrice(line.UnitPrice, line.PricingMethod);

            receipt.AppendLine(line.FruitName);
            AppendRow(receipt, $"  {DisplayFormats.Quantity(line.Quantity)} {quantityUnit} @ {unitPrice}", line.Subtotal.ToString());

            foreach (var discount in line.Discounts)
            {
                AppendRow(receipt, $"  {discount.Description}", $"-{discount.Amount}");
            }

            AppendRow(receipt, "  Line total", line.LineTotal.ToString());
        }

        if (result.Lines.Count == 0)
        {
            receipt.AppendLine("No items.");
        }

        receipt.AppendLine();
        AppendRow(receipt, "TOTAL", result.Total.ToString());

        return receipt.ToString();
    }

    private static void AppendRow(StringBuilder receipt, string label, string amount) =>
        receipt.Append(label.PadRight(LabelWidth)).Append(' ').AppendLine(amount.PadLeft(AmountWidth));
}
