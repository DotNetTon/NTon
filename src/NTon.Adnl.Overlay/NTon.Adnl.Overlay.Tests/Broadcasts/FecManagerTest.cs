using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.Overlay.Tests.Broadcasts;

public class FecManagerTest : ManagerBaseTest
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
    private readonly BroadcastFecManager _manager;
    private readonly List<BroadcastFecReceiver> _receivedBroadcasts = [];
    static FecManagerTest()
    {
        Broadcast.Sign(SourceKeys);

        Assert.False(Broadcast.IsOutdated);
        Assert.True(Broadcast.VerifySign());
    }
    public FecManagerTest()
    {
        _manager = new(Overlay.Object);
        _manager.OnBroadcastReceived += _receivedBroadcasts.Add;
        Overlay.VerifyGet(x => x.Config);
    }

    [Fact]
    public void AcceptBroadcast()
    {
        BroadcastFec broadcast = Broadcast with { };
        ITLSchema? response = _manager.PostBroadcast(broadcast, SenderMock.Object);

        AssertPartReceived(response, broadcast);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);

        Overlay.Verify(x => x.GetBroadcastFanout());
        PrivacyRules.Verify(x => x.CheckBroadcast(broadcast, OverlayId));
    }

    [Fact]
    public void ReceiveBroadcast()
    {
        AcceptBroadcast();

        byte[] data = new byte[IFecType.DefaultSymbolSize];
        Data.AsSpan(IFecType.DefaultSymbolSize).CopyTo(data);

        BroadcastFec broadcast = Broadcast with
        {
            SeqNo = 1,
            Data = new(data)
        };
        broadcast.Sign(SourceKeys);
        ITLSchema? response = _manager.PostBroadcast(broadcast, SenderMock.Object);

        AssertCompleted(response, broadcast);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Single(_receivedBroadcasts);
    }

    [Fact]
    public void ReceiveSinglePartBroadcast()
    {
        BroadcastFec broadcast = Broadcast with
        {
            DataSize = IFecType.DefaultSymbolSize,
            FecType = new FecRaptorQ(IFecType.DefaultSymbolSize)
        };
        broadcast.Sign(SourceKeys);
        ITLSchema? response = _manager.PostBroadcast(broadcast, SenderMock.Object);

        AssertCompleted(response, broadcast);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Single(_receivedBroadcasts);

        Overlay.Verify(x => x.GetBroadcastFanout());
        PrivacyRules.Verify(x => x.CheckBroadcast(broadcast, OverlayId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(769)]
    public void SkipInvalidPartDataSize(int dataSize)
    {
        BroadcastFec broadcast = Broadcast with
        {
            Data = RandomNumberGenerator.GetBytes(dataSize)
        };
        broadcast.Sign(SourceKeys);

        Assert.Null(_manager.PostBroadcast(broadcast, SenderMock.Object));
        Assert.False(broadcast.IsOutdated);
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipZeroDataSize()
    {
        BroadcastFec broadcast = Broadcast with
        {
            DataSize = 0
        };
        broadcast.Sign(SourceKeys);

        Assert.Null(_manager.PostBroadcast(broadcast, SenderMock.Object));
        Assert.False(broadcast.IsOutdated);
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipOutdatedBroadcast()
    {
        BroadcastFec broadcast = Broadcast with
        {
            Date = Broadcast.Date - IOverlayBroadcast.AcceptWindow - 1
        };
        broadcast.Sign(SourceKeys);

        Assert.Null(_manager.PostBroadcast(broadcast, SenderMock.Object));
        Assert.True(broadcast.IsOutdated);
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipDuplicateBroadcastById()
    {
        AcceptBroadcast();

        BroadcastFec broadcast = Broadcast with { };
        ITLSchema? response = _manager.PostBroadcast(broadcast, SenderMock.Object);

        AssertPartReceived(response, broadcast);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipDuplicateBroadcastByData()
    {
        AcceptBroadcast();

        AdnlEd25519KeyPair anotherKeys = new();
        BroadcastFec broadcast = Broadcast with
        {
            Source = anotherKeys.PublicKey
        };
        broadcast.Sign(anotherKeys);
        ITLSchema? response = _manager.PostBroadcast(broadcast, SenderMock.Object);

        AssertPartReceived(response, broadcast);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipForbiddenBroadcast()
    {
        BroadcastFec broadcast = Broadcast with { };
        PrivacyRules
            .Setup(x => x.CheckBroadcast(It.IsAny<IOverlayBroadcast>(), It.IsAny<PubOverlay>()))
            .Returns(BroadcastCheckResult.Forbidden);

        Assert.Null(_manager.PostBroadcast(broadcast, SenderMock.Object));
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);

        PrivacyRules.Verify(x => x.CheckBroadcast(broadcast, OverlayId));
    }

    [Fact]
    public void SkipMismatchSignature()
    {
        BroadcastFec broadcast = Broadcast with
        {
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };

        Assert.Null(_manager.PostBroadcast(broadcast, SenderMock.Object));
        Assert.False(broadcast.VerifySign());
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipMismatchSignaturePart()
    {
        AcceptBroadcast();

        BroadcastFec broadcast = Broadcast with
        {
            SeqNo = 1,
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };

        Assert.Null(_manager.PostBroadcast(broadcast, SenderMock.Object));
        Assert.Empty(_receivedBroadcasts);
    }
    private static void AssertPartReceived(ITLSchema? response, BroadcastFec broadcast)
    {
        Assert.NotNull(response);
        BroadcastFecReceived partReceived = Assert.IsType<BroadcastFecReceived>(response);
        Assert.Equal(broadcast.GetBroadcastIdHash(), partReceived.Hash);
    }
    private static void AssertCompleted(ITLSchema? response, BroadcastFec broadcast)
    {
        Assert.NotNull(response);
        BroadcastFecCompleted completed = Assert.IsType<BroadcastFecCompleted>(response);
        Assert.Equal(broadcast.GetTransferId(), completed.Hash);
    }
}