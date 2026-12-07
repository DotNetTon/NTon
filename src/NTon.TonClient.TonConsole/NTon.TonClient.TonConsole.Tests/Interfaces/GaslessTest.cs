using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class GaslessTest : BaseTonApiClientTest
{
    protected GaslessApiInterface ApiInterface { get; }
    public GaslessTest() => ApiInterface = Api.Gasless;

    [Fact]
    public async Task Config()
    {
        HttpHandler.SetupResponse("GaslessConfig");
        GaslessConfig config = await ApiInterface.Config(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/gasless/config");
        AssertSchema.GaslessConfig(config);
    }

    [Fact]
    public async Task Estimate()
    {
        HttpHandler.SetupResponse("SignRawParams");
        SignRawParams signRawParams = await ApiInterface.Estimate(new()
        {
            MasterId = AssertSchema.JettonAddress,
            BoCs = [Cell.Empty.ToBoC()],
            WalletAddress = AssertSchema.Address,
            WalletPublicKey = AssertSchema.EventId.Bytes.ToArray()
        }, TestContext.Current.CancellationToken);

        AssertRequest(
            HttpMethod.Post,
            $"/v2/gasless/estimate/{AssertSchema.JettonAddress.ToFriendlyString()}",
            "InternalMessages"
        );
        AssertSchema.SignRawParams(signRawParams);
    }

    [Fact]
    public async Task Send()
    {
        HttpHandler.SetupResponseData(string.Empty);
        await ApiInterface.Send(new()
        {
            BoC = Cell.Empty.ToBoC(),
            WalletPublicKey = AssertSchema.EventId.Bytes.ToArray()
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/gasless/send", "GaslessSend");
    }
}