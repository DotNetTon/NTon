using System.Collections;
using NTon.TonClient.JsonRpc;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public abstract class SubscriptionBaseTest<TParams, TData> : WebSocketBaseTest
    where TData : notnull
{
    public abstract StreamingSubscription<TParams, TData> Subscription { get; }
    public TData? ReceivedData { get; private set; }
    public SubscriptionBaseTest()
    {
        Subscription.OnDataReceived += x => ReceivedData = x;
    }
    public abstract TParams GetSubscribeParams();
    public abstract IEnumerable<object>? GetSubscribeRequestParams();
    public abstract Task ProcessPartialUnsubscribe(bool handleSubscribe);
    protected virtual async Task HandleSubscribe(IEnumerable<object>? @params, int rpcId = 1)
    {
        JsonRpcMessage request = await ReadRequest();

        AssertJsonRpcRequest(new JsonRpcMessage
        {
            Id = rpcId,
            JsonRpc = "2.0",
            Method = Subscription.SubscribeName,
            Params = @params
        }, request);

        await WriteResponse(new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = rpcId,
            Method = Subscription.SubscribeName,
            Result = "success! 1 new subscriptions created"
        });
    }
    protected virtual async Task HandleUnsubscribe(int rpcId = 1)
    {
        JsonRpcMessage request = await ReadRequest();

        AssertJsonRpcRequest(new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = rpcId,
            Method = Subscription.UnsubscribeName,
            Params = null
        }, request);

        await WriteResponse(new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = rpcId,
            Method = Subscription.UnsubscribeName,
            Result = "success! you have unsubscribed"
        });
    }

    [Fact]
    public virtual async Task Subscribe()
    {
        await Connect(true);

        TParams @params = GetSubscribeParams();
        Task subscribeTask = Subscription.Subscribe(@params, TestContext.Current.CancellationToken);

        Assert.False(Subscription.Subscribed);
        Assert.Equal(default, Subscription.Params);

        await HandleSubscribe(GetSubscribeRequestParams());
        await subscribeTask;

        Assert.True(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        AssertSubscriptionParams(@params);
        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
    }

    [Fact]
    public virtual async Task SubscribeWithSameParams()
    {
        await Subscribe();

        TParams? @params = Subscription.Params;

        Assert.NotNull(@params);

        await Subscription.Subscribe(@params, TestContext.Current.CancellationToken);
        await Subscription.Subscribe(GetSubscribeParams(), TestContext.Current.CancellationToken);

        Assert.True(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        AssertSubscriptionParams(@params);
        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
    }

    [Fact]
    public virtual async Task SubscribeError()
    {
        await Connect(true);

        TParams @params = GetSubscribeParams();
        Task subscribeTask = Subscription.Subscribe(@params, TestContext.Current.CancellationToken);

        await WriteResponse(new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = 1,
            Method = Subscription.SubscribeName,
            Result = "failed to process params"
        });

        await Assert.ThrowsAsync<TonApiException>(() => subscribeTask);

        Assert.False(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        Assert.Null(Subscription.Params);
    }

    [Fact]
    public virtual async Task PartialUnsubscribe()
    {
        await Subscribe();
        await ProcessPartialUnsubscribe(true);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public virtual async Task PartialUnsubscribeOnDisconnect(bool withDisconnectLag)
    {
        await Subscribe();

        Task disconnectTask = Client.DisconnectAwaiter;

        await CloseRemoteConnection();

        Assert.False(Client.IsConnected);

        if (!withDisconnectLag)
        {
            await disconnectTask;
            Assert.True(Subscription.Disconnected);
        }
        else
        {
            Assert.False(Subscription.Disconnected);
        }

        await ProcessPartialUnsubscribe(false);
    }

    [Fact]
    public virtual async Task UnsubscribeAll()
    {
        await Subscribe();

        Task unsubscribeTask = Subscription.UnsubscribeAll(TestContext.Current.CancellationToken);

        await HandleUnsubscribe(2);
        await unsubscribeTask;

        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
        Assert.False(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        Assert.Null(Subscription.Params);
    }

    [Fact]
    public virtual async Task UnsubscribeAllByParams()
    {
        await Subscribe();

        Task unsubscribeTask = Subscription.Unsubscribe(GetSubscribeParams(), TestContext.Current.CancellationToken);

        await HandleUnsubscribe(2);
        await unsubscribeTask;

        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
        Assert.False(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        Assert.Null(Subscription.Params);
    }

    [Fact]
    public virtual async Task UnsubscribeIfNotSubscribed()
    {
        Assert.False(Subscription.Subscribed);
        Assert.Null(Subscription.Params);

        await Subscription.Unsubscribe(Subscription.Params!, TestContext.Current.CancellationToken);
        await Subscription.UnsubscribeAll(TestContext.Current.CancellationToken);

        Assert.Equal(default, ReceivedData);
        Assert.Null(Exception);
        Assert.False(Subscription.Subscribed);
        Assert.False(Subscription.Disconnected);
        Assert.Null(Subscription.Params);
    }

    [Fact]
    public virtual async Task UnsubscribeAllError()
    {
        await Subscribe();

        Task unsubscribeTask = Subscription.UnsubscribeAll(TestContext.Current.CancellationToken);

        await WriteResponse(new JsonRpcMessage
        {
            JsonRpc = JsonRpcMessage.Version,
            Id = 2,
            Method = Subscription.UnsubscribeName,
            Result = "failed to process params"
        });

        await Assert.ThrowsAsync<TonApiException>(() => unsubscribeTask);
    }

    [Fact]
    public virtual async Task ReSubscribe()
    {
        Client.ReconnectTimeout = TimeSpan.Zero;

        await Subscribe();

        TParams? @params = Subscription.Params;
        Task reconnectTask = Client.ConnectAwaiter;
        Task disconnectTask = Client.DisconnectAwaiter;

        await CloseRemoteConnection();
        await disconnectTask;

        Assert.True(Subscription.Disconnected);

        await AcceptConnection(true);
        await HandleSubscribe(GetSubscribeRequestParams());
        await reconnectTask;

        AssertSubscriptionParams(@params);
    }

    [Fact]
    public virtual async Task SkipReSubscribeOnNoSubscribed()
    {
        Client.ReconnectTimeout = TimeSpan.Zero;

        await Connect(true);

        Task reconnectTask = Client.ConnectAwaiter;
        Task disconnectTask = Client.DisconnectAwaiter;

        await CloseRemoteConnection();
        await disconnectTask;

        Assert.False(Subscription.Disconnected);

        await AcceptConnection(true);
        await reconnectTask;

        Assert.Null(Subscription.Params);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public virtual async Task SkipReSubscribeOnUnsubscribe(bool withDisconnectLag)
    {
        Client.ReconnectTimeout = TimeSpan.Zero;

        await Subscribe();

        Task reconnectTask = Client.ConnectAwaiter;
        Task disconnectTask = Client.DisconnectAwaiter;

        await CloseRemoteConnection();

        Assert.False(Client.IsConnected);

        if (!withDisconnectLag)
        {
            await disconnectTask;
            Assert.True(Subscription.Disconnected);
        }
        else
        {
            Assert.False(Subscription.Disconnected);
        }

        await Subscription.UnsubscribeAll(TestContext.Current.CancellationToken);
        await AcceptConnection(true);
        await reconnectTask;

        Assert.Null(Subscription.Params);
        Assert.False(Subscription.Disconnected);
    }
    protected void AssertSubscriptionParams(TParams? excepted)
    {
        if (ReferenceEquals(Subscription, excepted))
            return;

        if (excepted is IEnumerable en1 && Subscription.Params is IEnumerable en2)
        {
            IEnumerator e1 = en1.GetEnumerator();
            IEnumerator e2 = en2.GetEnumerator();

            while (e1.MoveNext())
            {
                Assert.True(e2.MoveNext());
                Assert.Equal(e1.Current, e2.Current);
            }

            Assert.False(e2.MoveNext());
        }
        else
        {
            Assert.Equal(excepted, Subscription.Params);
        }
    }
}