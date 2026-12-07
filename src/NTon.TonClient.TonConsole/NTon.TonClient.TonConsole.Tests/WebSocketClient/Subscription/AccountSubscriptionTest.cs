using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public class AccountSubscriptionTest
    : SubscriptionBaseTest<IEnumerable<SubscribeAccountParam>, AccountSubscription.Transaction>
{
    public override StreamingSubscription<IEnumerable<SubscribeAccountParam>, AccountSubscription.Transaction> Subscription
        => Client.AccountSubscription;
    public override IEnumerable<SubscribeAccountParam> GetSubscribeParams()
    {
        return [
            new SubscribeAccountParam
            {
                Address = AssertSchema.Address,
                UIntOpCodes = [0x87654321, 0x12345678]
            },
            new SubscribeAccountParam
            {
                Address = AssertSchema.JettonAddress
            }
        ];
    }
    public override IEnumerable<object> GetSubscribeRequestParams()
    {
        return [
            AssertSchema.Address.ToFriendlyString() + ";operations=0x87654321,0x12345678",
            AssertSchema.JettonAddress.ToFriendlyString()
        ];
    }
    public override async Task ProcessPartialUnsubscribe(bool handleSubscribe)
    {
        Task unsubscribeTask = Subscription.Unsubscribe([new SubscribeAccountParam
        {
            Address = AssertSchema.JettonAddress
        }]);

        if (handleSubscribe)
        {
            await HandleSubscribe([
                AssertSchema.Address.ToFriendlyString() + ";operations=0x87654321,0x12345678"
            ], 2);
        }

        await unsubscribeTask;

        SubscribeAccountParam[] newParams = [
            new()
            {
                Address = AssertSchema.Address,
                UIntOpCodes = [0x87654321, 0x12345678]
            }
        ];

        Assert.True(Subscription.Subscribed);
        Assert.NotNull(Subscription.Params);
        Assert.True(newParams.SequenceEqual(Subscription.Params));
    }

    [Fact]
    public async Task ModifySubscription()
    {
        await Subscribe();

        Address newAddress = Address.CreateRandom();
        IEnumerable<object> @params = [
            AssertSchema.Address.ToFriendlyString(),
            AssertSchema.JettonAddress.ToFriendlyString(),
            newAddress.ToFriendlyString()
        ];
        Task subscribeTask = Subscription.Subscribe([
            new SubscribeAccountParam { Address = newAddress },
            new SubscribeAccountParam { Address = AssertSchema.Address }
        ], TestContext.Current.CancellationToken);

        await HandleSubscribe(@params, 2);
        await subscribeTask;

        Assert.True(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        AssertSubscriptionParams([
            new SubscribeAccountParam { Address = AssertSchema.Address },
            new SubscribeAccountParam { Address = AssertSchema.JettonAddress },
            new SubscribeAccountParam { Address = newAddress }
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
            "{\"jsonrpc\":\"2.0\",\"method\":\"account_transaction\",\"params\":{\"account_id\":\"0:DA6B1B6663A0E4D18CC8574CCD9DB5296E367DD9324706F3BBD9EB1CD2CAF0BF\",\"lt\":25713146000001,\"tx_hash\":\"E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E\"}}"
        );
        await notificationTask;

        Assert.NotEqual(default, ReceivedData);
        Assert.Equal(new AccountSubscription.Transaction
        {
            Account = AssertSchema.Address,
            Lt = 25713146000001U,
            TxHash = AssertSchema.EventId
        }, ReceivedData);
        Assert.Null(Exception);
    }

    [Fact]
    public async Task SubscribeEmptyParams()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Subscription.Subscribe([], TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UnsubscribeEmptyParams()
    {
        await Subscribe();
        await Assert.ThrowsAsync<ArgumentException>(() => Subscription.Unsubscribe([], TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task NothingToUnsubscribe()
    {
        await Subscribe();

        IEnumerable<SubscribeAccountParam>? @params = Subscription.Params;

        await Subscription.Unsubscribe([new SubscribeAccountParam
        {
            Address = Address.CreateRandom()
        }], TestContext.Current.CancellationToken);

        Assert.True(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        Assert.Equal(@params, Subscription.Params);
        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
    }
}