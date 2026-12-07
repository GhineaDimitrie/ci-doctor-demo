namespace Invoicing.Tests;

public class GatewayTests
{
    [Fact]
    public void PaymentGateway_KeyIsConfigured()
    {
        var key = Environment.GetEnvironmentVariable("PAYMENT_API_KEY");
        Assert.False(string.IsNullOrEmpty(key), "PAYMENT_API_KEY secret is not configured for this environment.");
    }
}
