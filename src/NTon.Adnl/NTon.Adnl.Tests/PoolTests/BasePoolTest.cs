using Moq;
using Moq.Protected;
using NTon.Adnl.Connections;

namespace NTon.Adnl.Tests.PoolTests;

public class BasePoolTest
{
    private readonly List<Mock<IAdnlClient>> _mocks = new(10);
    private Mock<AdnlClientsPool<IAdnlClient>> _pool = new() { CallBase = true };
    public BasePoolTest()
    {
        for (int i = 0; i < _mocks.Capacity; i++)
        {
            Mock<IAdnlClient> connectionMock = new();
            _mocks.Add(connectionMock);
        }

        Assert.False(_pool.Object.IsConnected);
        Assert.Empty(_pool.Object.Clients);
    }

    [Fact]
    public void InitFromList()
    {
        int duplicateCount = 2;

        for (int i = 0; i < duplicateCount; i++)
            _mocks.Add(_mocks[duplicateCount]);

        _pool = new(_mocks.Select(x => x.Object)) { CallBase = true };

        Assert.True(_pool.Object.IsConnected);
        Assert.Equal(_mocks.Count - duplicateCount, _pool.Object.Clients.Count);
    }

    [Fact]
    public void Add()
    {
        for (int i = 0; i < _mocks.Count; i++)
        {
            Mock<IAdnlClient> connectionMock = _mocks[i];

            Assert.True(_pool.Object.AddClient(connectionMock.Object));
            VerifyAdd(connectionMock);
            connectionMock.VerifyNoOtherCalls();
        }

        Assert.Equal(_mocks.Count, _pool.Object.Clients.Count);
        Assert.True(_pool.Object.IsConnected);
    }

    [Fact]
    public void AddExists()
    {
        Mock<IAdnlClient> connectionMock = _mocks[0];

        Assert.True(_pool.Object.AddClient(connectionMock.Object));
        Assert.False(_pool.Object.AddClient(connectionMock.Object));

        VerifyAdd(connectionMock);
        connectionMock.VerifyNoOtherCalls();

        Assert.True(_pool.Object.IsConnected);
    }

    [Fact]
    public void Remove()
    {
        Mock<IAdnlClient> connectionMock = _mocks[0];

        Assert.True(_pool.Object.AddClient(connectionMock.Object));
        Assert.True(_pool.Object.RemoveClient(connectionMock.Object));

        VerifyAdd(connectionMock);
        VerifyRemove(connectionMock, 0);
        connectionMock.VerifyNoOtherCalls();

        Assert.False(_pool.Object.IsConnected);
    }

    [Fact]
    public void RemoveExists()
    {
        Mock<IAdnlClient> connectionMock = _mocks[0];

        Assert.True(_pool.Object.AddClient(connectionMock.Object));
        Assert.True(_pool.Object.RemoveClient(connectionMock.Object));
        Assert.False(_pool.Object.RemoveClient(connectionMock.Object));

        VerifyAdd(connectionMock);
        VerifyRemove(connectionMock, 0);
        connectionMock.VerifyNoOtherCalls();

        Assert.False(_pool.Object.IsConnected);
    }

    [Fact]
    public void Dispose()
    {
        for (int i = 0; i < _mocks.Count; i++)
        {
            Mock<IAdnlClient> connectionMock = _mocks[i];

            Assert.True(_pool.Object.AddClient(connectionMock.Object));
            VerifyAdd(connectionMock);
            connectionMock.VerifyNoOtherCalls();
        }

        _pool.Object.Dispose();

        for (int i = 0; i < _mocks.Count; i++)
        {
            Mock<IAdnlClient> connectionMock = _mocks[i];

            connectionMock.Verify(x => x.Dispose());
            connectionMock.VerifyNoOtherCalls();
        }

        Assert.False(_pool.Object.IsConnected);
        Assert.Empty(_pool.Object.Clients);
    }
    private void VerifyAdd(Mock<IAdnlClient> connectionMock)
    {
        connectionMock.VerifyAdd(x => x.OnDisconnect += It.IsAny<IAdnlClient.DisconnectEvent>());
        _pool.Protected().Verify("AfterAddClient", Times.Once(), connectionMock.Object);
    }
    private void VerifyRemove(Mock<IAdnlClient> connectionMock, int index)
    {
        connectionMock.VerifyRemove(x => x.OnDisconnect -= It.IsAny<IAdnlClient.DisconnectEvent>());
        _pool.Protected().Verify("AfterRemoveClient", Times.Once(), connectionMock.Object, index);
    }
}