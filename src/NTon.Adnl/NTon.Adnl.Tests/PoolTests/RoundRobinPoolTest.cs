using System.Net;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.PoolTests;

public class RoundRobinPoolTest
{
    private static readonly PubED25519 _publicKey = new() { Key = Hash.CreateRandom() };
    private static readonly IPEndPoint _remoteEndPoint = new(IPAddress.Any, 0);
    private readonly RoundRobinPool<AdnlClient> _pool = new();
    private readonly List<Mock<AdnlClient>> _mocks = new(10);
    public RoundRobinPoolTest()
    {
        for (int i = 0; i < _mocks.Capacity; i++)
        {
            Mock<AdnlClient> connectionMock = new(AdnlClientType.Outgoing, _publicKey, _remoteEndPoint, null!)
            {
                CallBase = true
            };
            _mocks.Add(connectionMock);

            Assert.True(_pool.AddClient(connectionMock.Object));
            connectionMock.Invocations.Clear();
        }

        Assert.Equal(_mocks.Count, _pool.Clients.Count);
        Assert.Equal(0, _pool.NextClientIndex);
    }

    [Fact]
    public void AddExists()
    {
        Assert.False(_pool.AddClient(_mocks[0].Object));
        Assert.Equal(0, _pool.NextClientIndex);
    }

    [Fact]
    public void Remove()
    {
        Assert.True(_pool.RemoveClient(_mocks[0].Object));
        Assert.False(_pool.RemoveClient(_mocks[0].Object));
        Assert.Equal(_mocks.Count - 1, _pool.Clients.Count);
        Assert.Equal(0, _pool.NextClientIndex);
    }

    [Fact]
    public void RoundIndex()
    {
        for (int i = 0; i < _mocks.Capacity; i++)
        {
            Assert.Equal(i, _pool.NextClientIndex);
            _pool.SendMessage(new TcpPing(), TestContext.Current.CancellationToken);
        }

        Assert.Equal(0, _pool.NextClientIndex);
    }

    [Fact]
    public void ChangeIndexAfterRemove()
    {
        _pool.SendMessage(new TcpPing(), TestContext.Current.CancellationToken);
        _pool.SendMessage(new TcpPing(), TestContext.Current.CancellationToken);
        Assert.Equal(2, _pool.NextClientIndex);

        // remove last connection
        Assert.True(_pool.RemoveClient(_pool.Clients[^1]));
        Assert.Equal(2, _pool.NextClientIndex);

        // remove first connection
        Assert.True(_pool.RemoveClient(_pool.Clients[0]));
        Assert.Equal(1, _pool.NextClientIndex);

        // remove next connection
        Assert.True(_pool.RemoveClient(_pool.Clients[1]));
        Assert.Equal(1, _pool.NextClientIndex);
    }

    [Fact]
    public void SendMessage()
    {
        TcpPing tcpPing = new();
        int countSend = 2;

        for (int i = 0; i < countSend; i++)
        {
            _pool.SendMessage(tcpPing, TestContext.Current.CancellationToken);

            Mock<AdnlClient> mock = _mocks[i];
            mock.Verify(x => x.SendMessage(tcpPing, It.IsAny<CancellationToken>()));
            mock.VerifyNoOtherCalls();
        }

        for (int i = countSend; i < _pool.Clients.Count; i++)
            _mocks[i].VerifyNoOtherCalls();
    }
}