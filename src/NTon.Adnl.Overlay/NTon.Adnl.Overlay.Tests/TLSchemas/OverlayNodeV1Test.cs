using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Utils;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class OverlayNodeV1Test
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
        OverlayNodeV1 overlayNode = InternalCreate();

        Assert.Equal(Keys.PublicKey, overlayNode.Id);
        Assert.Equal(OverlayId.GetHash(), overlayNode.Overlay);
        Assert.Equal(1, overlayNode.Version);
        Assert.Equal(
            "R0Dol24NO6D1Dno0CA87euLxFbISyb5aiFka6igoAZvmc4bRWGzO1A7ppNLR8sNNa8/ZVmA/M7iSaHriwOV5Aw==",
            overlayNode.Signature.ToString(BytesEncoding.Base64)
        );
        Assert.Equal(
            "IakSj/zt9LiZRKlmyjjQueBLf0tqlilZhtPCix5Jn30=",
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
        OverlayNodeV1 overlayNode = new()
        {
            Id = Keys.PublicKey,
            Overlay = OverlayId.GetHash(),
            Version = 1,
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };

        Assert.False(overlayNode.VerifySign());
    }
    private static OverlayNodeV1 InternalCreate()
    {
        OverlayNodeV1 overlayNode = new()
        {
            Id = Keys.PublicKey,
            Overlay = OverlayId.GetHash(),
            Version = 1,
        };
        overlayNode.Sign(Keys);

        return overlayNode;
    }
}