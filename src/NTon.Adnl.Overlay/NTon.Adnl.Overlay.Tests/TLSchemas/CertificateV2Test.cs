using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Utils;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class CertificateV2Test
{
    private static readonly AdnlEd25519KeyPair Keys = new(
        Convert.FromHexString("1111111111111111111111111111111111111111111111111111111111111111")
    );
    private static readonly PubOverlay OverlayId = new()
    {
        Name = Hash.FromBase64("xoTNMOgeOtcVm772idrqACHa4rkN0aZdFP6MwR81I7E=")
    };
    private static readonly PubED25519 Source = new()
    {
        Key = Hash.FromHex("2222222222222222222222222222222222222222222222222222222222222222")
    };

    [Fact]
    public void Create()
    {
        OverlayCertificateV2 overlayCertificate = InternalCreate();

        Assert.Equal(Keys.PublicKey, overlayCertificate.IssuedBy);
        Assert.Equal(1, overlayCertificate.ExpireAt);
        Assert.Equal(2, overlayCertificate.MaxSize);
        Assert.Equal(OverlayCertificateFlag.AllowFec, overlayCertificate.Flags);
        Assert.Equal(
            "bKEwfdHuSN/9iP/az12lvGX8ygj5k7tSrbWi1pGMKu2qn35qqseHTB+uPHtQxB3TyzUDf6eBgtkHtJvvYbzFDw==",
            overlayCertificate.Signature.ToString(BytesEncoding.Base64)
        );
        Assert.Equal(
            "jwQC5obI1Eyun836Sxv0dROxSyQRLalbCbhl/27Mgjw=",
            overlayCertificate.GetHash().ToString(BytesEncoding.Base64)
        );
    }

    [Fact]
    public void Verify()
    {
        OverlayCertificateV2 overlayCertificate = InternalCreate();

        Assert.True(overlayCertificate.VerifyIssuedPublicKey(OverlayId, Source));
    }

    [Fact]
    public void FailedVerify()
    {
        PubED25519 fakeSource = new() { Key = Hash.CreateRandom() };

        Assert.False(InternalCreate().VerifyIssuedPublicKey(OverlayId, fakeSource));
    }
    private static OverlayCertificateV2 InternalCreate()
    {
        OverlayCertificateIdV2 certificateId = new(OverlayId, Source, 1, 2, OverlayCertificateFlag.AllowFec);

        return OverlayCertificateV2.CreateSigned(Keys, certificateId);
    }
}