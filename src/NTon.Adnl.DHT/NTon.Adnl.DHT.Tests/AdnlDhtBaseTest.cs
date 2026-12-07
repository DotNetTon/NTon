using System.Buffers.Binary;
using System.Net;
using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;
using NTon.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT.Tests;

public abstract class AdnlDhtBaseTest : IAsyncLifetime
{
    protected AdnlEd25519KeyPair ServerKeys { get; } = new(
        Convert.FromHexString("E57275E2E38BC80D44F3604993B56F8FE33A81A1C99FFE41AEC877628EF741FF")
    );
    protected IPEndPoint ServerEndPoint { get; }
    protected DhtKey SelfNodeKey { get; }
    protected Mock<DhtServer> DhtServerMock { get; }
    protected DhtServer DhtServer { get; }
    protected List<Mock<DhtClient>> Clients { get; } = [];

    private bool _isDisposed;
    protected AdnlDhtBaseTest()
    {
        DhtServerConfig config = new()
        {
            ServerKeys = ServerKeys,
            EndPoint = new IPEndPoint(IPAddress.Loopback, 0),
            PropagateHimself = false
        };
        DhtServerMock = new(config, null!) { CallBase = true };
        DhtServer = DhtServerMock.Object;
        SelfNodeKey = new()
        {
            Id = ServerKeys.PublicKey.GetHash(),
            Name = DhtKey.NameAddress,
            Index = 0
        };
        ServerEndPoint = DhtServer.PublicEndPoint;

        DhtServerMock
            .Setup(x => x.ClientFactory(It.IsAny<IAdnlNode>(), It.IsAny<IPEndPoint>(), It.IsAny<AdnlClientType>()))
            .Returns<IAdnlNode, IPEndPoint, AdnlClientType>(CreateClientMock);
    }
    public virtual async ValueTask InitializeAsync()
    {
        Assert.True(await DhtServer.Start());

        DhtServerMock.Verify(x => x.Start());
        DhtServerMock.VerifyNoOtherCalls();
        DhtServerMock.Invocations.Clear();

        Assert.Single(DhtServer.DataBase.Values);
    }
    protected void CreateClients(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AdnlEd25519KeyPair clientKeys = GetKeys(i);
            CreateClient(clientKeys);
            clientKeys.Dispose();
        }

        DhtServerMock.Verify(x => x.ClientFactory(
            It.IsAny<IAdnlNode>(),
            It.IsAny<IPEndPoint>(),
            It.IsAny<AdnlClientType>()
        ), Times.Exactly(count));
    }
    protected DhtClient CreateClientMock(
        IAdnlNode peerNode,
        IPEndPoint remoteEndPoint,
        AdnlClientType clientType
    )
    {
        Mock<DhtClient> client = new(DhtServer, peerNode, remoteEndPoint, clientType) { CallBase = true };

        Clients.Add(client);

        client.VerifyNoOtherCalls();
        client.Invocations.Clear();

        return client.Object;
    }
    protected void SetupFindValueResponse(DhtValue value)
    {
        DhtServerMock
            .Setup(x => x.InternalFindAsync(
                It.IsAny<Hash>(),
                It.IsAny<FindValueParams>(),
                It.IsAny<IDhtUpdateRule>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync(value);
    }
    protected void SetupFindNotValueResponse(Hash keyHash)
    {
        DhtServerMock
            .Setup(x => x.InternalFindAsync(
                It.IsAny<Hash>(),
                It.IsAny<FindValueParams>(),
                It.IsAny<IDhtUpdateRule>(),
                It.IsAny<CancellationToken>()
            ))
            .ThrowsAsync(
                new DhtException($"Value '{keyHash.ToString(BytesEncoding.Base64)}' not found.")
            );
    }
    protected void CreateClient(AdnlEd25519KeyPair clientKeys)
    {
        DhtNode node = new()
        {
            Id = clientKeys.PublicKey,
            AddressList = new AddressList
            {
                Addresses = [
                    new UdpAddress(IPAddress.Loopback, RandomNumberGenerator.GetInt32(0, 65535))
                ]
            }
        };
        node.Sign(clientKeys);
        DhtServer.GetOrAddClient(node);
    }
    protected Task SetResponseToAllClients(IDhtValueResult result, int start = 0, int? count = null)
    {
        Task[] tasks = new Task[count ?? Clients.Count];

        for (int i = start; i < tasks.Length; i++)
            tasks[i] = SetResponseToClient(Clients[i], result);

        return Task.WhenAll(tasks);
    }
    protected Task SetResponseToAllClients<T>(Task<T> task, int start = 0, int? count = null)
        where T : IDeserializableTLSchema
    {
        Task[] tasks = new Task[count ?? Clients.Count];

        for (int i = start; i < tasks.Length; i++)
            tasks[i] = SetResponseToClient(Clients[i], task);

        return Task.WhenAll(tasks);
    }
    protected static Task SetResponseToClient(Mock<DhtClient> udpClient, IDhtValueResult result)
    {
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        udpClient
            .Setup(x => x.ExecuteQuery<IDhtValueResult>(
                It.IsAny<ITLSchema>(),
                It.IsAny<Hash>(),
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs.TrySetResult())
            .ReturnsAsync(result);

        return tcs.Task;
    }
    protected static Task SetResponseToClient<T>(Mock<DhtClient> udpClient, Task<T> task)
        where T : IDeserializableTLSchema
    {
        TaskCompletionSource tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

        udpClient
            .Setup(x => x.ExecuteQuery<T>(
                It.IsAny<ITLSchema>(),
                It.IsAny<Hash>(),
                It.IsAny<CancellationToken>()
            ))
            .Callback(() => tcs.TrySetResult())
            .Returns<ITLSchema, Hash, CancellationToken>((_, _, ct) => task.WaitAsync(ct));

        return tcs.Task;
    }
    protected void AssertExecuteQuery<T>(int clientIndex, ITLSchema request)
        where T : IDeserializableTLSchema
    {
        Mock<DhtClient> client = Clients[clientIndex];

        client.Verify(x => x.ExecuteQuery<T>(
            request,
            It.IsAny<Hash>(),
            It.IsAny<CancellationToken>()
        ));
    }
    protected void AssertExecuteQueryAll<T>(ITLSchema request)
        where T : IDeserializableTLSchema
    {
        for (int i = 0; i < DhtServer.Clients.Count; i++)
            AssertExecuteQuery<T>(i, request);
    }
    protected static AdnlEd25519KeyPair GetKeys(int index)
    {
        byte[] privateKey = new byte[Hash.BytesSize];
        BinaryPrimitives.WriteInt32BigEndian(privateKey, index);

        return new(privateKey);
    }
    protected void AssertSelfNodeInfo(DhtValue value)
    {
        Assert.Equal(SelfNodeKey, value.KeyDescription.Key);
        Assert.Equal(DhtServer.DhtNode.Id, value.KeyDescription.Id);
        Assert.Equal(DhtUpdateRuleSignature.Instance, value.KeyDescription.UpdateRule);
        Assert.True(value.Data.Span.SequenceEqual(DhtServer.DhtNode.AddressList.ToBytes(true)));
        Assert.True(value.TTL >= DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTL);
        Assert.False(value.IsExpired);
        Assert.True(value.VerifySign());
    }
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();
        GC.SuppressFinalize(this);
    }
    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        DhtServerMock.VerifyNoOtherCalls();
        await DhtServer.DisposeAsync().ConfigureAwait(false);

        foreach (Mock<DhtClient> client in Clients)
            client.VerifyNoOtherCalls();
    }
}