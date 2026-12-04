namespace Invoicing;

/// <summary>O linie de factură: produs, cantitate, preț unitar (fără TVA).</summary>
public sealed record LineItem
{
    public string Product { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }

    public LineItem(string product, int quantity, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(product))
            throw new ArgumentException("Product name is required.", nameof(product));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");

        Product = product;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public decimal Total => Quantity * UnitPrice;
}
