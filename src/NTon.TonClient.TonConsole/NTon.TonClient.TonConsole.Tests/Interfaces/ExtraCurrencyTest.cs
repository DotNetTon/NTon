using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class ExtraCurrencyTest : BaseTonApiClientTest
{
    protected ExtraCurrencyApiInterface ApiInterface { get; }
    public ExtraCurrencyTest() => ApiInterface = Api.ExtraCurrency;

    [Fact]
    public async Task Info()
    {
        HttpHandler.SetupResponse("EcPreview");
        EcPreview ecPreview = await ApiInterface.Info(239, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/extra-currency/239");
        AssertSchema.EcPreview(ecPreview);
    }
}