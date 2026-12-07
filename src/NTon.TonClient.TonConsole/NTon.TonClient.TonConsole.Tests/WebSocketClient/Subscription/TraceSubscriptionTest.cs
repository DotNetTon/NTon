using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public class TraceSubscriptionTest : SubscriptionBaseTest<IEnumerable<IAddress>, TraceSubscription.Trace>
{
    public override StreamingSubscription<IEnumerable<IAddress>, TraceSubscription.Trace> Subscription
        => Client.TraceSubscription;
    public override IEnumerable<IAddress> GetSubscribeParams() => [
        AssertSchema.Address,
        AssertSchema.JettonAddress
    ];
    public override IEnumerable<object>? GetSubscribeRequestParams()
    {
        return [
            AssertSchema.Address.ToFriendlyString(),
            AssertSchema.JettonAddress.ToFriendlyString()
        ];
    }
    public override async Task ProcessPartialUnsubscribe(bool handleSubscribe)
    {
        Task unsubscribeTask = Subscription.Unsubscribe([
            AssertSchema.JettonAddress
        ]);

        if (handleSubscribe)
        {
            await HandleSubscribe([
                AssertSchema.Address.ToFriendlyString()
            ], 2);
        }

        await unsubscribeTask;

        IAddress[] newParams = [AssertSchema.Address];

        Assert.True(Subscription.Subscribed);
        Assert.NotNull(Subscription.Params);
        Assert.True(newParams.SequenceEqual(Subscription.Params));
    }

    [Fact]
    public async Task ModifySubscription()
    {
        await Subscribe();

        Address newAddress = Address.CreateRandom();
        IEnumerable<object>? @params = [
            AssertSchema.Address.ToFriendlyString(),
            AssertSchema.JettonAddress.ToFriendlyString(),
            newAddress.ToFriendlyString()
        ];
        Task subscribeTask = Subscription.Subscribe([
            newAddress,
            AssertSchema.Address
        ], TestContext.Current.CancellationToken);

        await HandleSubscribe(@params, 2);
        await subscribeTask;

        Assert.True(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        AssertSubscriptionParams([
            AssertSchema.Address,
            AssertSchema.JettonAddress,
            newAddress
        ]);
        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
    }

    [Fact]
    public async Task Notification()
    {
        await Connect(true);

        Task notificationTask = Client.ResponseAwaiter;

        await WriteResponse(
            "{\"jsonrpc\":\"2.0\",\"method\":\"trace\",\"params\":{\"accounts\":[\"0:DA6B1B6663A0E4D18CC8574CCD9DB5296E367DD9324706F3BBD9EB1CD2CAF0BF\"],\"hash\":\"E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E\"}}"
        );
        await notificationTask;

        Assert.NotEqual(default, ReceivedData);
        Assert.True(ReceivedData.Accounts.SequenceEqual([AssertSchema.Address]));
        Assert.Equal(AssertSchema.EventId, ReceivedData.Hash);
        Assert.Null(Exception);
    }
}