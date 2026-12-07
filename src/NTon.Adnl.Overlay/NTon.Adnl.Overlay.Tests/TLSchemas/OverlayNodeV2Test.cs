using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Utils;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class OverlayNodeV2Test
{
    private static readonly AdnlEd25519KeyPair Keys = new(
        Convert.FromHexString("1111111111111111111111111111111111111111111111111111111111111111")
    );
    private static readonly PubOverlay OverlayId = new()
    {
        Name = Hash.FromBase64("xoTNMOgeOtcVm772idrqACHa4rkN0aZdFP6MwR81I7E=")
    };

    [Fact]
    public void Create()
    {
        OverlayNodeV2 overlayNode = InternalCreate();

        Assert.Equal(Keys.PublicKey, overlayNode.Id);
        Assert.Equal(OverlayId.GetHash(), overlayNode.Overlay);
        Assert.Equal(2, overlayNode.Flags);
        Assert.Equal(1, overlayNode.Version);
        Assert.Equal(EmptyMemberCertificate.Instance, overlayNode.Certificate);
        Assert.Equal(
            "6A76C8TU9SaQpNNjQ14LU+98wMa7xfegscyWrltRIxRcNHAGNlQl5j6cKii2SQS3guCQ5+ayqAHodZ6uHgcUCw==",
            overlayNode.Signature.ToString(BytesEncoding.Base64)
        );
        Assert.Equal(
            "nGkM/Q5oJxnGxTkMN9praNihMreiEPIUImrWDoJjIwU=",
            overlayNode.GetHash().ToString(BytesEncoding.Base64)
        );
    }

    [Fact]
    public void Verify()
    {
        Assert.True(InternalCreate().VerifySign());
    }

    [Fact]
    public void FailedVerify()
    {
        OverlayNodeV2 overlayNode = new()
        {
            Id = Keys.PublicKey,
            Overlay = OverlayId.GetHash(),
            Flags = 2,
            Version = 1,
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize)),
            Certificate = EmptyMemberCertificate.Instance
        };

        Assert.False(overlayNode.VerifySign());
    }
    private static OverlayNodeV2 InternalCreate()
    {
        OverlayNodeV2 overlayNode = new()
        {
            Id = Keys.PublicKey,
            Overlay = OverlayId.GetHash(),
            Flags = 2,
            Version = 1,
            Certificate = EmptyMemberCertificate.Instance
        };
        overlayNode.Sign(Keys);

        return overlayNode;
    }
}