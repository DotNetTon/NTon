using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public class BlockSubscriptionTest : SubscriptionBaseTest<int?, TonApiBlockIdExt>
{
    public override StreamingSubscription<int?, TonApiBlockIdExt> Subscription
        => Client.BlockSubscription;

    public override int? GetSubscribeParams() => -1;
    public override IEnumerable<object>? GetSubscribeRequestParams() => ["workchain=-1"];
    public override Task ProcessPartialUnsubscribe(bool handleSubscribe)
    {
        throw new NotImplementedException();
    }

    [Fact]
    public async Task Notification()
    {
        await Connect(true);

        Task notificationTask = Client.ResponseAwaiter;

        await WriteResponse(
            "{\"jsonrpc\":\"2.0\",\"method\":\"block\",\"params\":{\"workchain\":-1,\"shard\":\"8000000000000000\",\"seqno\":30699640,\"root_hash\":\"E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E\",\"file_hash\":\"E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E\"}}"
        );
        await notificationTask;

        Assert.NotEqual(default, ReceivedData);
        AssertSchema.BlockRaw(ReceivedData);
        Assert.Null(Exception);
    }
}