using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Overlay.TL;
using NTon.FEC.TL;

namespace NTon.Adnl.Overlay.Tests.Broadcasts;

public class FecReceiverTest : ManagerBaseTest
{
    private static readonly byte[] Data = RandomNumberGenerator.GetBytes(IFecType.DefaultSymbolSize * 2);
    private static readonly BroadcastFec Broadcast = new()
    {
        Source = SourceKeys.PublicKey,
        Certificate = null!,
        DataHash = Hash.FromSha256Hash(Data),
        DataSize = Data.Length,
        Flags = BroadcastFlag.AnySender,
        Data = new(Data.AsSpan(0, IFecType.DefaultSymbolSize).ToArray()),
        SeqNo = 0,
        FecType = new FecRaptorQ(Data.Length),
        Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
    };
    private readonly BroadcastFecReceiver _receiver = new(Broadcast, BroadcastCheckResult.Allowed, []);
    private bool _isDisposed;
    static FecReceiverTest()
    {
        Broadcast.Sign(SourceKeys);

        Assert.False(Broadcast.IsOutdated);
        Assert.True(Broadcast.VerifySign());
    }

    [Fact]
    public void Init()
    {
        Assert.Equal(Broadcast.GetTransferId(), _receiver.TransferId);
        Assert.Equal(Data.Length, _receiver.DataSize);
        Assert.Equal(Hash.FromSha256Hash(Data), _receiver.DataHash);
        Assert.True(_receiver.AnySenderAllowed);
        Assert.False(_receiver.IsCompleted);
    }

    [Fact]
    public void InvalidDataHash()
    {
        Assert.False(_receiver.AddPart(Broadcast));

        BroadcastFec broadcast = Broadcast with { SeqNo = 1 };
        broadcast.Sign(SourceKeys);

        Assert.True(_receiver.AddPart(broadcast));
        Assert.True(_receiver.IsCompleted);

        BroadcastException ex = Assert.Throws<BroadcastException>(_receiver.GetData<Hash>);
        Assert.Equal("The hash of the received data is not equals to broadcast data hash.", ex.Message);
    }

    [Fact]
    public async Task PropagateParts()
    {
        Mock<IOverlayPeer>[] neighborMocks = new Mock<IOverlayPeer>[5];
        IOverlayPeer[] neighbors = new IOverlayPeer[neighborMocks.Length];
        BroadcastFec broadcast = Broadcast with { SeqNo = 1 };

        for (int i = 0; i < neighbors.Length; i++)
        {
            Mock<IOverlayPeer> mock = new();

            neighborMocks[i] = mock;
            neighbors[i] = mock.Object;
        }

        BroadcastFecReceiver receiver = new(Broadcast, BroadcastCheckResult.Allowed, neighbors);
        Assert.False(receiver.AddPart(Broadcast));
        Assert.True(receiver.AddPart(broadcast));

        await receiver.DisposeAsync();

        AssertBroadcastPartSent(neighborMocks, broadcast);
        AssertBroadcastPartSent(neighborMocks, Broadcast);
    }

    [Fact]
    public async Task DisposeAsync()
    {
        Mock<IOverlayPeer> neighbor = new();
        BroadcastFecReceiver receiver = new(Broadcast, BroadcastCheckResult.Allowed, [neighbor.Object]);

        await receiver.DisposeAsync();
    }
    private static void AssertBroadcastPartSent(Mock<IOverlayPeer>[] neighborMocks, BroadcastFec broadcast)
    {
        foreach (Mock<IOverlayPeer> t in neighborMocks)
            t.Verify(x => x.SendBroadcast(broadcast, It.IsAny<CancellationToken>()));
    }
    protected override void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _receiver.Dispose();
        }

        base.Dispose(disposing);
    }
}