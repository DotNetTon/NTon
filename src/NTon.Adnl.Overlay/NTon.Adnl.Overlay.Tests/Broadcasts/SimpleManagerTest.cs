using System.Security.Cryptography;
using Moq;
using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Overlay.Tests.Broadcasts;

public class SimpleManagerTest : ManagerBaseTest
{
    private static readonly BroadcastSimple Broadcast = new()
    {
        Source = SourceKeys.PublicKey,
        Certificate = OverlayEmptyCertificate.Instance,
        Data = RandomNumberGenerator.GetBytes(32),
        Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
    };
    private readonly BroadcastSimpleManager _manager;
    private readonly List<BroadcastSimpleReceiver> _receivedBroadcasts = [];
    static SimpleManagerTest()
    {
        Broadcast.Sign(SourceKeys);

        Assert.False(Broadcast.IsOutdated);
        Assert.True(Broadcast.VerifySign());
    }
    public SimpleManagerTest()
    {
        _manager = new(Overlay.Object);
        _manager.OnBroadcastReceived += _receivedBroadcasts.Add;
    }

    [Fact]
    public void AcceptBroadcast()
    {
        BroadcastSimple broadcast = Broadcast with { };

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Single(_receivedBroadcasts);

        PrivacyRules.Verify(x => x.CheckBroadcast(broadcast, OverlayId));
    }

    [Fact]
    public void SkipZeroDataSize()
    {
        BroadcastSimple broadcast = Broadcast with
        {
            Data = ByteArray.Empty
        };
        broadcast.Sign(SourceKeys);

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.False(broadcast.IsOutdated);
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipOutdatedBroadcast()
    {
        BroadcastSimple broadcast = Broadcast with
        {
            Date = Broadcast.Date - IOverlayBroadcast.AcceptWindow - 1
        };
        broadcast.Sign(SourceKeys);

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.True(broadcast.IsOutdated);
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }

    [Fact]
    public void SkipDuplicateBroadcastById()
    {
        AcceptBroadcast();

        BroadcastSimple broadcast = Broadcast with { };

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Single(_receivedBroadcasts);
    }

    [Fact]
    public void SkipDuplicateBroadcastByData()
    {
        AcceptBroadcast();

        AdnlEd25519KeyPair anotherKeys = new();
        BroadcastSimple broadcast = Broadcast with
        {
            Source = anotherKeys.PublicKey
        };
        broadcast.Sign(anotherKeys);

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.Equal(1, _manager.BroadcastsCount);
        Assert.Single(_receivedBroadcasts);
    }

    [Fact]
    public void SkipForbiddenBroadcast()
    {
        BroadcastSimple broadcast = Broadcast with { };
        PrivacyRules
            .Setup(x => x.CheckBroadcast(It.IsAny<IOverlayBroadcast>(), It.IsAny<PubOverlay>()))
            .Returns(BroadcastCheckResult.Forbidden);

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);

        PrivacyRules.Verify(x => x.CheckBroadcast(broadcast, OverlayId));
    }

    [Fact]
    public void SkipMismatchSignature()
    {
        BroadcastSimple broadcast = Broadcast with
        {
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };

        _manager.PostBroadcast(broadcast, SenderMock.Object);
        Assert.False(broadcast.VerifySign());
        Assert.Equal(0, _manager.BroadcastsCount);
        Assert.Empty(_receivedBroadcasts);
    }
}