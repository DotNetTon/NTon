using System.Net;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests;

public class AdnlClientTest
{
    private static readonly PubED25519 _publicKey = new() { Key = Hash.CreateRandom() };
    private static readonly IPEndPoint _remoteEndPoint = new(IPAddress.Any, 0);
    private readonly Mock<AdnlClient> _client = new(AdnlClientType.Outgoing, _publicKey, _remoteEndPoint, null!)
    {
        CallBase = true
    };
    public AdnlClientTest()
    {
        _client
            .Setup(x => x.SendMessage(It.IsAny<ITLSchema>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task Execute()
    {
        TcpPing requestData = new();
        TcpPong answerData = new();
        AdnlQuery adnlQueryCompare = new()
        {
            QueryId = Hash.CreateRandom(),
            Data = new(requestData)
        };
        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(
            requestData,
            adnlQueryCompare.QueryId,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(1, _client.Object.QueryManager.Count);
        Assert.False(queryTask.IsCompleted);
        _client.Verify(x => x.SendMessage(adnlQueryCompare, It.IsAny<CancellationToken>()));

        // test complete another query
        _client.Object.QueryManager.OnAnswerReceived(new AdnlAnswer
        {
            QueryId = Hash.CreateRandom(),
            Data = new(new TcpPong())
        });

        Assert.False(queryTask.IsCompleted);
        Assert.Equal(1, _client.Object.QueryManager.Count);

        // test complete our query
        _client.Object.QueryManager.OnAnswerReceived(new AdnlAnswer
        {
            QueryId = adnlQueryCompare.QueryId,
            Data = new(answerData)
        });

        Assert.Equal(answerData, await queryTask);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }

    [Fact]
    public async Task ExecuteTyped()
    {
        Hash queryId = Hash.CreateRandom();
        TcpPing requestData = new();
        TcpPong answerData = new();
        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(
            requestData,
            queryId,
            TestContext.Current.CancellationToken
        );

        _client.Object.QueryManager.OnAnswerReceived(new AdnlAnswer
        {
            QueryId = queryId,
            Data = new(answerData)
        });

        Assert.Equal(answerData, await queryTask);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }

    [Fact]
    public async Task InvalidCastException()
    {
        Hash queryId = Hash.CreateRandom();
        TcpPing requestData = new();
        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(
            requestData,
            queryId,
            TestContext.Current.CancellationToken
        );

        _client.Object.QueryManager.OnAnswerReceived(new AdnlAnswer
        {
            QueryId = queryId,
            Data = new(requestData)
        });

        await Assert.ThrowsAsync<InvalidCastException>(() => queryTask);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }

    [Fact]
    public async Task CancelOnSendMessageError()
    {
        Exception exception = new("Send message error");
        _client
            .Setup(x => x.SendMessage(It.IsAny<ITLSchema>(), It.IsAny<CancellationToken>()))
            .Throws(exception);

        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(
            new TcpPing(),
            Hash.CreateRandom(),
            TestContext.Current.CancellationToken
        );

        Exception ex = await Assert.ThrowsAsync<Exception>(() => queryTask);
        Assert.Equal(exception.Message, ex.Message);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }

    [Fact]
    public async Task CancelOnDisconnect()
    {
        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(
            new TcpPing(),
            Hash.CreateRandom(),
            TestContext.Current.CancellationToken
        );
        Assert.Equal(1, _client.Object.QueryManager.Count);

        _client.Object.Dispose();

        AdnlException ex = await Assert.ThrowsAsync<AdnlException>(() => queryTask);
        Assert.Equal("The connection was closed.", ex.Message);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }

    [Fact]
    public async Task CancelByToken()
    {
        using CancellationTokenSource cts = new();
        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(new TcpPing(), Hash.CreateRandom(), cts.Token);
        Assert.Equal(1, _client.Object.QueryManager.Count);

        await cts.CancelAsync();

        TaskCanceledException ex = await Assert.ThrowsAsync<TaskCanceledException>(() => queryTask);
        Assert.Equal("A task was canceled.", ex.Message);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }

    [Fact]
    public async Task CancelBeforeRequest()
    {
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        TaskCanceledException ex = await Assert.ThrowsAsync<TaskCanceledException>(
            () => _client.Object.ExecuteQuery<TcpPong>(new TcpPing(), Hash.CreateRandom(), cts.Token)
        );
        Assert.Equal("A task was canceled.", ex.Message);
        Assert.Equal(0, _client.Object.QueryManager.Count);
    }
}