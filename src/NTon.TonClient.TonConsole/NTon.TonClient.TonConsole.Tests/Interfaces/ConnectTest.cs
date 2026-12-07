using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class ConnectTest : BaseTonApiClientTest
{
    protected ConnectApiInterface ApiInterface { get; }
    public ConnectTest() => ApiInterface = Api.Connect;

    [Fact]
    public async Task Payload()
    {
        HttpHandler.SetupResponse("TonConnectPayload");
        ReadOnlyMemory<byte> payload = await ApiInterface.Payload(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/tonconnect/payload");
        Assert.True(AssertSchema.EventId.AsSpan().SequenceEqual(payload.Span));
    }

    [Fact]
    public async Task AccountInfoByStateInit()
    {
        HttpHandler.SetupResponse("AccountInfoByStateInit");
        AccountInfoByStateInit accountInfo = await ApiInterface.AccountInfoByStateInit(
            new Base.TLB.Messages.StateInit(),
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Post, $"/v2/tonconnect/stateinit", "TonConnectStateInit");
        Assert.Equal(AssertSchema.Address, accountInfo.Address);
        Assert.True(AssertSchema.EventId.AsSpan().SequenceEqual(accountInfo.PublicKey.Span));
    }
}