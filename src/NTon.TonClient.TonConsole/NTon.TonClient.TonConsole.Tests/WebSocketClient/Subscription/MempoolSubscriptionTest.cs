using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public class MempoolSubscriptionTest : SubscriptionBaseTest<IEnumerable<IAddress>?, MempoolSubscription.RawMessage>
{
    public override StreamingSubscription<IEnumerable<IAddress>?, MempoolSubscription.RawMessage> Subscription
        => Client.MempoolSubscription;
    public override IEnumerable<IAddress>? GetSubscribeParams() => [
        AssertSchema.Address, AssertSchema.JettonAddress
    ];
    public override IEnumerable<object>? GetSubscribeRequestParams()
        => ["accounts=" + AssertSchema.Address.ToRawString() + "," + AssertSchema.JettonAddress.ToRawString()];
    public override async Task ProcessPartialUnsubscribe(bool handleSubscribe)
    {
        Task unsubscribeTask = Subscription.Unsubscribe([
            AssertSchema.JettonAddress
        ]);

        if (handleSubscribe)
        {
            await HandleSubscribe([
                "accounts=" + AssertSchema.Address.ToRawString()
            ], 2);
        }

        await unsubscribeTask;

        IAddress[] newParams = [AssertSchema.Address];

        Assert.True(Subscription.Subscribed);
        Assert.NotNull(Subscription.Params);
        Assert.True(newParams.SequenceEqual(Subscription.Params));
    }

    [Fact]
    public virtual async Task SubscribeWithEmptyParams()
    {
        await Connect(true);

        Task subscribeTask = Subscription.Subscribe(null, TestContext.Current.CancellationToken);

        Assert.False(Subscription.Subscribed);
        Assert.Null(Subscription.Params);

        await HandleSubscribe(null);
        await subscribeTask;

        Assert.True(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        Assert.Null(Subscription.Params);
        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
    }

    [Fact]
    public async Task Notification()
    {
        await Connect(true);

        Task notificationTask = Client.ResponseAwaiter;

        await WriteResponse(
            "{\"jsonrpc\":\"2.0\",\"method\":\"mempool_message\",\"params\":{\"boc\":\"te6ccgEBAQEAJQAARYgBtNY2zMdByaMZkK6ZmztqUtxs+7Jkjg3nd7PWOaWV4X4E\"}}"
        );
        await notificationTask;

        Assert.NotEqual(default, ReceivedData);
        Assert.Null(Exception);
    }
}