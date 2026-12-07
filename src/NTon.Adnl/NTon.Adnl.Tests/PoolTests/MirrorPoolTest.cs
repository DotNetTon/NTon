using System.Net;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.PoolTests;

public class MirrorPoolTest
{
    private static readonly PubED25519 PublicKey = new() { Key = Hash.CreateRandom() };
    private static readonly IPEndPoint RemoteEndPoint = new(IPAddress.Any, 0);
    private readonly MirrorPool<AdnlClient> _pool = new();
    private readonly List<Mock<AdnlClient>> _mocks = new(10);
    public MirrorPoolTest()
    {
        for (int i = 0; i < _mocks.Capacity; i++)
        {
            Mock<AdnlClient> connectionMock = new(AdnlClientType.Outgoing, PublicKey, RemoteEndPoint, null!)
            {
                CallBase = true
            };
            _mocks.Add(connectionMock);

            Assert.True(_pool.AddClient(connectionMock.Object));
            connectionMock.Invocations.Clear();
        }

        Assert.Equal(_mocks.Count, _pool.Clients.Count);
    }

    [Fact]
    public void SendMessage()
    {
        TcpPing tcpPing = new();

        _pool.SendMessage(tcpPing, TestContext.Current.CancellationToken);

        for (int i = 0; i < _pool.Clients.Count; i++)
        {
            Mock<AdnlClient> mock = _mocks[i];
            mock.Verify(x => x.SendMessage(tcpPing, It.IsAny<CancellationToken>()));
            mock.VerifyNoOtherCalls();
        }
    }

    [Fact]
    public async Task QuerySuccessAll()
    {
        for (int i = 0; i < _mocks.Capacity; i++)
        {
            _mocks[i]
                .Setup(x => x.ExecuteQuery<TcpPong>(
                    It.IsAny<TcpPing>(),
                    It.IsAny<Hash>(),
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(new TcpPong(i));
        }

        TcpPing ping = TcpPing.CreateRandom();
        Hash queryId = Hash.CreateRandom();
        await _pool.ExecuteQuery<TcpPong>(ping, queryId, TestContext.Current.CancellationToken);

        for (int i = 0; i < _mocks.Capacity; i++)
            _mocks[i].Verify(x => x.ExecuteQuery<TcpPong>(ping, queryId, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task QuerySuccessOneFast()
    {
        int lastIndex = _mocks.Count - 1;

        for (int i = 0; i < _mocks.Capacity - 1; i++)
        {
            _mocks[i]
                .Setup(x => x.ExecuteQuery<TcpPong>(
                    It.IsAny<TcpPing>(),
                    It.IsAny<Hash>(),
                    It.IsAny<CancellationToken>()
                ))
                .ReturnsAsync(new TcpPong(i), TimeSpan.FromSeconds(5));
        }

        _mocks[lastIndex]
            .Setup(x => x.ExecuteQuery<TcpPong>(
                It.IsAny<TcpPing>(),
                It.IsAny<Hash>(),
                It.IsAny<CancellationToken>()

            ))
            .ReturnsAsync(new TcpPong(lastIndex));

        TcpPing ping = TcpPing.CreateRandom();
        Hash queryId = Hash.CreateRandom();

        using CancellationTokenSource cts = new(TimeSpan.FromSeconds(1));
        cts.Token.Register(() => Assert.Fail("Timeout"));

        TcpPong result = await _pool.ExecuteQuery<TcpPong>(ping, queryId, TestContext.Current.CancellationToken);
        Assert.Equal(lastIndex, result.Id);

        for (int i = 0; i < _mocks.Capacity; i++)
            _mocks[i].Verify(x => x.ExecuteQuery<TcpPong>(ping, queryId, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task QuerySuccessOne()
    {
        int lastIndex = _mocks.Count - 1;

        for (int i = 0; i < _mocks.Capacity - 1; i++)
        {
            _mocks[i]
                .Setup(x => x.ExecuteQuery<TcpPong>(
                    It.IsAny<TcpPing>(),
                    It.IsAny<Hash>(),
                    It.IsAny<CancellationToken>()
                ))
                .ThrowsAsync(new Exception("Exception"));
        }

        _mocks[lastIndex]
            .Setup(x => x.ExecuteQuery<TcpPong>(
                It.IsAny<TcpPing>(),
                It.IsAny<Hash>(),
                It.IsAny<CancellationToken>()

            ))
            .ReturnsAsync(
                new TcpPong(lastIndex),
                TimeSpan.FromMilliseconds(10),
                TimeSpan.FromMilliseconds(100)
            );

        TcpPing ping = TcpPing.CreateRandom();
        Hash queryId = Hash.CreateRandom();

        using CancellationTokenSource cts = new(TimeSpan.FromSeconds(1));
        cts.Token.Register(() => Assert.Fail("Timeout"));

        TcpPong result = await _pool.ExecuteQuery<TcpPong>(ping, queryId, TestContext.Current.CancellationToken);
        Assert.Equal(lastIndex, result.Id);

        for (int i = 0; i < _mocks.Capacity; i++)
            _mocks[i].Verify(x => x.ExecuteQuery<TcpPong>(ping, queryId, It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task QueryErrorAll()
    {
        for (int i = 0; i < _mocks.Capacity; i++)
        {
            _mocks[i]
                .Setup(x => x.ExecuteQuery<TcpPong>(
                    It.IsAny<TcpPing>(),
                    It.IsAny<Hash>(),
                    It.IsAny<CancellationToken>()
                ))
                .ThrowsAsync(new Exception("Exception"));
        }

        TcpPing ping = TcpPing.CreateRandom();
        Hash queryId = Hash.CreateRandom();

        Exception ex = await Assert.ThrowsAsync<Exception>(
            () => _pool.ExecuteQuery<TcpPong>(ping, queryId, TestContext.Current.CancellationToken)
        );
        Assert.Equal("Exception", ex.Message);

        for (int i = 0; i < _mocks.Capacity; i++)
            _mocks[i].Verify(x => x.ExecuteQuery<TcpPong>(ping, queryId, It.IsAny<CancellationToken>()));
    }
}