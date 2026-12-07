using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Utils;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class BroadcastSimpleTest
{
    private static readonly BroadcastSimple Broadcast = new()
    {
        Source = new PubED25519 { Key = Hash.FromBase64("F49Iles5bjmesP06x6Y6YaWqCaYIYLjAZDTImVD7UA4=") },
        Certificate = new OverlayCertificateV1
        {
            IssuedBy = new PubED25519 { Key = Hash.FromBase64("k42OUjBu/+dhfovdNr+m5GGjcmkUNUqAj7LyTm0gvjw=") },
            ExpireAt = 1763024392,
            MaxSize = 16777216,
            Signature = Ed25519Signature.FromBase64("E2t6RavbM0RGXScXu4+6392vzrEGq/GpJHCag5FLzOt7ACvyVTo5oZrRgDCsYLZ3hNrd44lE1gbhbQngCUmHAA==")
        },
        Flags = 0,
        Data = ByteArray.FromBase64("ZxgbPbm17pxyQQECAQCqAAHfif8lC/xy2OFn77qklsX6gqrOm2OHTpiy8hdepRhq0MftgAcyJgW+jY+d/eV6ifEdfwH0Dx6iFDOq5LrKRhmGMIz4zzIRWXLfGvOYXTf5VAQ17h2mvV4dYqZEqrrl+HIhWLBRTU0Ys0isgfAAAGlwHAEAamIAD1EEA/MgJw7wWvAAigu7G2aldx+re+toPy2QwR+17QWpWnO2IAAAAAAAAAAAAAAAAAAArsZgAAAA"),
        Date = 1763020802,
        Signature = Ed25519Signature.FromBase64("ketzfLFCXy8ihKHrLbZdmD5rZhovyDK/sZrWDxh61LaDp0fkGuiLXaIAZRsGv6/H2DeInjaAdtyyMaQ2LfmkCg==")
    };

    [Fact]
    public void Serialize()
    {
        Assert.Equal(
     "7rFr/HaTP1OSaagf/hWF0P53IBVLod9BSmeiTJBD6Fw=",
            Broadcast.GetHash().ToString(BytesEncoding.Base64)
        );
    }

    [Fact]
    public void BroadcastIdHash()
    {
        Hash hash = Hash.FromHex("2C93823E82ACD93705272CE3DA4D655D836C14AFF373445B7D67EEBC60154140");
        BroadcastId broadcastFecId = new(Broadcast);

        Assert.Equal(hash, broadcastFecId.GetHash());
        Assert.Equal(hash, BroadcastId.GetHash(Broadcast));
        Assert.Equal(hash, Broadcast.GetBroadcastIdHash());
        Assert.Equal(72, broadcastFecId.GetPayloadSize(true));
        Assert.Equal(68, broadcastFecId.GetPayloadSize(false));
    }

    [Fact]
    public void AnySender()
    {
        BroadcastSimple broadcast1 = Broadcast with { Flags = BroadcastFlag.AnySender };
        BroadcastSimple broadcast2 = broadcast1 with { Source = new PubED25519 { Key = Hash.CreateRandom() } };

        Assert.True(broadcast1.AnySenderAllowed);
        Assert.Equal(broadcast1.GetBroadcastIdHash(), broadcast2.GetBroadcastIdHash());
    }

    [Fact]
    public void SingleSource()
    {
        BroadcastSimple broadcast1 = Broadcast with { Flags = BroadcastFlag.None };
        BroadcastSimple broadcast2 = broadcast1 with { Source = new PubED25519 { Key = Hash.CreateRandom() } };

        Assert.False(broadcast1.AnySenderAllowed);
        Assert.NotEqual(broadcast1.GetBroadcastIdHash(), broadcast2.GetBroadcastIdHash());
    }
}