using NTon.TLB.Cells;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class SendMethodsTest : BaseTonCenterClientV2Test
{
    [Fact]
    public async Task SendBoC()
    {
        HttpHandler.SetupResponse("SendBoCResponse");
        await Api.SendBoC(Cell.Empty.ToBoC(), TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/api/v2/sendBoc", "SendBoCRequest");
    }
}