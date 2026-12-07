namespace Invoicing;

/// <summary>Rezultatul calculului unei facturi. Toate sumele sunt rotunjite la 2 zecimale.</summary>
public sealed record Invoice(decimal Subtotal, decimal Discount, decimal Net, decimal Vat, decimal Total);

/// <summary>Calculează o factură: subtotal → reducere → net → TVA → total.</summary>
public sealed class InvoiceCalculator
{
    private readonly DiscountPolicy _discountPolicy;
    private readonly decimal _vatRate;

    public InvoiceCalculator(DiscountPolicy discountPolicy, decimal vatRate)
    {
        ArgumentNullException.ThrowIfNull(discountPolicy);
        if (vatRate is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(vatRate), "VAT rate must be between 0 and 1.");

        _discountPolicy = discountPolicy;
        _vatRate = vatRate;
    }

    public Invoice Calculate(IEnumerable<LineItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var lines = items.ToList();
        var count = 0;
        if (lines.Count == 0)
            throw new ArgumentException("An invoice needs at least one line item.", nameof(items));

        var subtotal = Round(lines.Sum(l => l.Total));
        var discount = Round(_discountPolicy.DiscountFor(subtotal));
        var net = subtotal - discount;
        var vat = Round(net * _vatRate);

        return new Invoice(subtotal, discount, net, vat, net + vat);
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
