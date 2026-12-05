using Invoicing;

namespace Invoicing.Tests;

public class LineItemTests
{
    [Fact]
    public void Total_IsQuantityTimesUnitPrice()
    {
        Assert.Equal(37.50m, new LineItem("Pen", 3, 12.50m).Total);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveQuantity_Throws(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new LineItem("Pen", quantity, 1m));
    }

    [Fact]
    public void Constructor_EmptyProduct_Throws()
    {
        Assert.Throws<ArgumentException>(() => new LineItem(" ", 1, 1m));
    }

    [Fact]
    public void Total_RandomQuantity_IsQuantityTimesUnitPrice()
    {
        // Cantitate aleatoare, ca testul să acopere mai multe cazuri.
        var quantity = Random.Shared.Next(0, 3);
        var item = new LineItem("Pen", quantity, 2m);

        Assert.Equal(quantity * 2m, item.Total);
    }
}
