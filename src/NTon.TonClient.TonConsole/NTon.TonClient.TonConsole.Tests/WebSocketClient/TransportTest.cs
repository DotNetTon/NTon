using System.Net.WebSockets;
using NTon.TonClient.JsonRpc;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.WebSocketClient;

public class TransportTest : WebSocketBaseTest
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task Connecting(bool hasApiKey) => Connect(hasApiKey);

    [Fact]
    public async Task Disconnecting()
    {
        await Connect(true);

        Task subscribeTask = Client.MempoolSubscription.Subscribe(TestContext.Current.CancellationToken);
        await CloseRemoteConnection();

        WebSocketException ex1 = await Assert.ThrowsAsync<WebSocketException>(() => subscribeTask);
        Assert.Equal("The connection was disconnected.", ex1.Message);

        Assert.False(Client.IsConnected);
        Assert.NotNull(Exception);

        InvalidOperationException ex2 = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Client.MempoolSubscription.Subscribe(TestContext.Current.CancellationToken)
        );
        Assert.Equal("The websocket is not connected.", ex2.Message);
    }

    [Fact]
    public async Task Disposing()
    {
        await Connect(true);

        Task subscribeTask = Client.MempoolSubscription.Subscribe(TestContext.Current.CancellationToken);
        Client.Dispose();

        WebSocketException ex = await Assert.ThrowsAsync<WebSocketException>(() => subscribeTask);
        Assert.Equal("The connection was disconnected.", ex.Message);
    }

    [Fact]
    public async Task DisposingAsync()
    {
        await Connect(true);

        Task subscribeTask = Client.MempoolSubscription.Subscribe(TestContext.Current.CancellationToken);

        await ReadRequest();
        Assert.False(subscribeTask.IsCompleted);

        ValueTask disposeTask = Client.DisposeAsync();

        await ReadRequest();
        await CloseRemoteConnection();
        await disposeTask;

        WebSocketException ex = await Assert.ThrowsAsync<WebSocketException>(() => subscribeTask);
        Assert.Equal("The connection was disconnected.", ex.Message);
    }

    [Fact]
    public async Task Reconnecting()
    {
        bool hasApiKey = true;
        Client.ReconnectTimeout = TimeSpan.Zero;

        Assert.True(Client.CanReconnect);

        await Connect(hasApiKey);

        for (int i = 0; i < 3; i++)
        {
            Task reconnectTask = Client.ConnectAwaiter;

            await CloseRemoteConnection();
            await AcceptConnection(hasApiKey);
            await reconnectTask;

            Assert.True(Client.IsConnected);
        }

        Assert.NotNull(Exception);
    }

    [Fact]
    public async Task RpcIdSequence()
    {
        await Connect(true);

        for (int i = 1; i <= 3; i++)
        {
            Task requestTask = Client.PublicExecuteRequest(
                string.Empty,
                cancellationToken: TestContext.Current.CancellationToken
            );

            JsonRpcMessage request = await ReadRequest();
            Assert.Equal(i, request.Id.NumberValue);

            await WriteResponse(new JsonRpcMessage
            {
                JsonRpc = JsonRpcMessage.Version,
                Id = i,
                Result = "success!"
            });
            await requestTask;
        }
    }

    [Fact]
    public async Task SplittedResponse()
    {
        await Connect(true);

        MempoolSubscription.RawMessage? message = null;
        Client.MempoolSubscription.OnDataReceived += x => message = x;

        int length = 50;
        string json = "{\"jsonrpc\":\"2.0\",\"method\":\"mempool_message\",\"params\":{\"boc\":\"te6ccgEBAQEAJQAARYgBtNY2zMdByaMZkK6ZmztqUtxs+7Jkjg3nd7PWOaWV4X4E\"}}";
        Task notificationTask = Client.ResponseAwaiter;

        await WriteResponse(json[..length], false);
        await WriteResponse(json[length..], true);
        await notificationTask;

        Assert.NotNull(message);
        Assert.Null(Exception);
    }
}