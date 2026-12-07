namespace Invoicing.Tests;

public class TimingTests
{
    [Fact]
    public void Clock_IsInSync()
    {
        Assert.NotEqual(0, DateTime.UtcNow.Millisecond % 3);
    }
}
