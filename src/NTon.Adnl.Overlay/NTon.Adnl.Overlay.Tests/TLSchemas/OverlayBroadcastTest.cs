using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class OverlayBroadcastTest
{
    private const int Date = 1762335405;
    private const int DataSize = 128;
    private static readonly PubOverlay OverlayId = new()
    {
        Name = Hash.FromBase64("xoTNMOgeOtcVm772idrqACHa4rkN0aZdFP6MwR81I7E=")
    };
    private static readonly Hash BroadcastIdHash = Hash.FromHex("76F3DF1E0EA75B4D754014FDC851AEEA39EE234C1DDCF29B26186F824C7DC806");
    private static readonly AdnlEd25519KeyPair Keys = new();
    private static readonly AdnlEd25519KeyPair CertKeys = new();
    private static readonly OverlayCertificateIdV2 OverlayCertificateId = new()
    {
        OverlayId = OverlayId.GetHash(),
        Node = Keys.PublicKey.GetHash(),
        ExpireAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 60,
        MaxSize = DataSize,
        Flags = OverlayCertificateFlag.Trusted | OverlayCertificateFlag.AllowFec
    };
    private readonly OverlayBroadcastMock _broadcast = new(true, BroadcastIdHash, DataSize)
    {
        Source = Keys.PublicKey,
        Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId),
        Data = new(RandomNumberGenerator.GetBytes(DataSize)),
        Date = Date
    };

    [Theory]
    [InlineData(21, true)]
    [InlineData(-21, true)]
    [InlineData(19, false)]
    [InlineData(-19, false)]
    public void IsOutdated(int offset, bool isOutdated)
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Date = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + offset
        };

        Assert.Equal(isOutdated, broadcast.IsOutdated);
    }

    [Fact]
    public void BroadcastToSign()
    {
        Hash broadcastToSignHash = Hash.FromHex("F298B6645A18704D5FEC8807F5189055C8864584D42C412FC42C923A8184B0E1");
        BroadcastToSign broadcastToSign = new(_broadcast);

        Assert.Equal(broadcastToSignHash, broadcastToSign.GetHash());
        Assert.Equal(broadcastToSignHash, TL.BroadcastToSign.GetHash(_broadcast));
        Assert.Equal(40, broadcastToSign.GetPayloadSize(true));
        Assert.Equal(36, broadcastToSign.GetPayloadSize(false));
    }

    [Fact]
    public void VerifySignature()
    {
        Sign();

        Assert.True(_broadcast.VerifySign());
    }

    [Fact]
    public void FailedVerifySignature()
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };
        Assert.False(broadcast.VerifySign());
    }

    [Fact]
    public void Sign()
    {
        _broadcast.Sign(Keys);

        Assert.False(_broadcast.Signature.IsEmpty);
    }

    [Fact]
    public void CertificateAllowed()
    {
        Assert.Equal(BroadcastCheckResult.Allowed, _broadcast.CertificateCheck(OverlayId));
    }

    [Fact]
    public void CertificateNeedCheck()
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId with
            {
                Flags = OverlayCertificateFlag.AllowFec
            })
        };

        Assert.Equal(BroadcastCheckResult.NeedCheck, broadcast.CertificateCheck(OverlayId));
    }

    [Fact]
    public void CertificateExpired()
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId with
            {
                ExpireAt = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 60,
            })
        };

        Assert.Equal(BroadcastCheckResult.Forbidden, broadcast.CertificateCheck(OverlayId));
    }

    [Fact]
    public void CertificateDataSizeLimit()
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId with
            {
                MaxSize = DataSize - 1
            })
        };

        Assert.Equal(BroadcastCheckResult.Forbidden, broadcast.CertificateCheck(OverlayId));
    }

    [Fact]
    public void CertificateDisallowFec()
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId with
            {
                Flags = OverlayCertificateFlag.Trusted
            })
        };

        Assert.Equal(BroadcastCheckResult.Forbidden, broadcast.CertificateCheck(OverlayId));
    }

    [Fact]
    public void CertificateAllowSimple()
    {
        OverlayBroadcastMock broadcast = new(false, BroadcastIdHash, DataSize)
        {
            Source = Keys.PublicKey,
            Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId with
            {
                Flags = OverlayCertificateFlag.Trusted
            }),
            Data = new(RandomNumberGenerator.GetBytes(DataSize)),
            Date = Date
        };

        Assert.Equal(BroadcastCheckResult.Allowed, broadcast.CertificateCheck(OverlayId));
    }

    [Fact]
    public void CertificateWrongPublicKey()
    {
        OverlayBroadcastMock broadcast = _broadcast with
        {
            Certificate = OverlayCertificateV2.CreateSigned(CertKeys, OverlayCertificateId with
            {
                Node = Hash.CreateRandom()
            })
        };

        Assert.Equal(BroadcastCheckResult.Forbidden, broadcast.CertificateCheck(OverlayId));
    }

    [TLSchema("overlay.broadcastFecMock = overlay.Broadcast")]
    private record OverlayBroadcastMock : OverlayBroadcast<OverlayBroadcastMock>, IDeserializableTLSchema
    {
        public override bool IsFec { get; }

        private readonly Hash _broadcastHash;
        private readonly int _dataSize;
        public OverlayBroadcastMock(bool isFec, Hash broadcastHash, int dataSize)
        {
            IsFec = isFec;
            _broadcastHash = broadcastHash;
            _dataSize = dataSize;
        }
        public override Hash GetBroadcastIdHash() => _broadcastHash;
        public override int GetDataSize() => _dataSize;
        public override Hash GetDataHash() => throw new NotSupportedException();
        public static IDeserializableTLSchema Deserialize(ref TLReader reader) => throw new NotSupportedException();
    }
}