using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Utils;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class CertificateV1Test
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
        OverlayCertificateV1 overlayCertificate = InternalCreate();

        Assert.Equal(Keys.PublicKey, overlayCertificate.IssuedBy);
        Assert.Equal(1, overlayCertificate.ExpireAt);
        Assert.Equal(2, overlayCertificate.MaxSize);
        Assert.Equal(
     "V3tclvya1TX3bH+TgMwzJ7pVAE/vIxTPsXX3In/8Puq6Yu7ye4s+//8SpId6zgSYlEeXtMYfkhLGiZ29bimqCg==",
            overlayCertificate.Signature.ToString(BytesEncoding.Base64)
        );
        Assert.Equal(
     "FSLW48OZMUWqtY755898YuLMMbzjW5/hMePlIsWJXDo=",
            overlayCertificate.GetHash().ToString(BytesEncoding.Base64)
        );
    }

    [Theory]
    [InlineData(10, OverlayCertificateFlag.Trusted)]
    [InlineData(BroadcastSimple.MaxDataSize, OverlayCertificateFlag.Trusted)]
    [InlineData(BroadcastSimple.MaxDataSize + 1, OverlayCertificateFlag.AllowFec | OverlayCertificateFlag.Trusted)]
    public void Flags(int maxSize, OverlayCertificateFlag expectedFlags)
    {
        OverlayCertificateV1 overlayCertificate = new()
        {
            IssuedBy = Source,
            Signature = Ed25519Signature.Empty,
            MaxSize = maxSize
        };

        Assert.Equal(expectedFlags, overlayCertificate.Flags);
    }

    [Fact]
    public void Verify()
    {
        Assert.True(InternalCreate().VerifyIssuedPublicKey(OverlayId, Source));
    }

    [Fact]
    public void FailedVerify()
    {
        PubED25519 fakeSource = new() { Key = Hash.CreateRandom() };

        Assert.False(InternalCreate().VerifyIssuedPublicKey(OverlayId, fakeSource));
    }
    private static OverlayCertificateV1 InternalCreate()
    {
        return OverlayCertificateV1.CreateSigned(Keys, new(OverlayId, Source, 1, 2));
    }
}