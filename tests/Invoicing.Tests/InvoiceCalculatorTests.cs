using Invoicing;

namespace Invoicing.Tests;

public class InvoiceCalculatorTests
{
    private static InvoiceCalculator CreateCalculator() =>
        new(new DiscountPolicy(threshold: 1000m, rate: 0.10m), vatRate: 0.19m);

    [Fact]
    public void Calculate_BelowThreshold_NoDiscount()
    {
        var invoice = CreateCalculator().Calculate([new LineItem("Mouse", 2, 50m)]);

        Assert.Equal(100m, invoice.Subtotal);
        Assert.Equal(0m, invoice.Discount);
        Assert.Equal(19m, invoice.Vat);
        Assert.Equal(119m, invoice.Total);
    }

    [Fact]
    public void Calculate_ExactlyAtThreshold_AppliesDiscount()
    {
        var invoice = CreateCalculator().Calculate([new LineItem("Laptop", 1, 1000m)]);

        Assert.Equal(100m, invoice.Discount);
        Assert.Equal(900m, invoice.Net);
        Assert.Equal(1071m, invoice.Total);
    }

    [Fact]
    public void Calculate_AboveThreshold_AppliesDiscount()
    {
        var invoice = CreateCalculator().Calculate(
        [
            new LineItem("Monitor", 2, 600m),
            new LineItem("Cable", 4, 25m),
        ]);

        Assert.Equal(1300m, invoice.Subtotal);
        Assert.Equal(130m, invoice.Discount);
        Assert.Equal(1170m, invoice.Net);
        Assert.Equal(222.30m, invoice.Vat);
        Assert.Equal(1392.30m, invoice.Total);
    }

    [Fact]
    public void Calculate_RoundsVatToTwoDecimals_AwayFromZero()
    {
        // 0.25 * 0.19 = 0.0475 → 0.05
        var invoice = CreateCalculator().Calculate([new LineItem("Sticker", 1, 0.25m)]);

        Assert.Equal(0.05m, invoice.Vat);
        Assert.Equal(0.30m, invoice.Total);
    }

    [Fact]
    public void Calculate_EmptyInvoice_Throws()
    {
        Assert.Throws<ArgumentException>(() => CreateCalculator().Calculate([]));
    }

    [Fact]
    public void Constructor_InvalidVatRate_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new InvoiceCalculator(new DiscountPolicy(), 1.5m));
    }
}
