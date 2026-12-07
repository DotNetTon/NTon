using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class TracesTest : BaseTonApiClientTest
{
    protected TracesApiInterface ApiInterface { get; }
    public TracesTest() => ApiInterface = Api.Traces;

    [Fact]
    public async Task Trace()
    {
        HttpHandler.SetupResponse("Trace");
        Trace trace = await ApiInterface.Trace(AssertSchema.EventId, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/traces/{AssertSchema.EventId}");
        AssertSchema.Trace(trace);
    }

    [Fact]
    public async Task EmulateMessageToTrace()
    {
        HttpHandler.SetupResponse("Trace");
        Trace trace = await ApiInterface.EmulateMessageToTrace(new()
        {
            BoC = Cell.Empty.ToBoC()
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/traces/emulate", "BoC");
        AssertSchema.Trace(trace);

        await ApiInterface.EmulateMessageToTrace(new()
        {
            BoC = Cell.Empty.ToBoC(),
            IgnoreSignatureCheck = true
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Post,
            "/v2/traces/emulate?ignore_signature_check=true",
            "BoC"
        );
    }
}