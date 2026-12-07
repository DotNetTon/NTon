using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.FEC.TL;
using NTon.Utils;

namespace NTon.Adnl.Overlay.Tests.TLSchemas;

public class BroadcastFecTest
{
    private static readonly BroadcastFec Broadcast = new()
    {
        Source = new PubED25519 { Key = Hash.FromBase64("afeC44rYqhj76bvFeRi7iuAx0CaC5vmUg3RQeHFJbrU=") },
        Certificate = new OverlayCertificateV1
        {
            IssuedBy = new PubED25519 { Key = Hash.FromBase64("WCZbqnXc9Kp3iPfDixZULqiVIQCtL3hTjJ9L0ilwvPA=") },
            ExpireAt = 1762338986,
            MaxSize = 16777216,
            Signature = Ed25519Signature.FromBase64("slZ86OCxGZP2/PmpeRwVxiy0B/uVKBw83oOIepmvJH7GMuJc9KYBt03uDjIdFVLY8wIFaRXBKyg8zStcfthNCg==")
        },
        DataHash = Hash.FromBase64("cYALr6wtgch9XXEh9IAB6drCykJuLeS0SESpdiXrwBY="),
        DataSize = 4988,
        Flags = BroadcastFlag.AnySender,
        Data = ByteArray.FromBase64("WImYkkrhMtgsXSHY9ZU4mslsAJgAADmRB+zKiQN+5Z8IWOrxTh6YtfuQA8oL3CKkrPwBwXRu+xj4r/pfu6a0ZQw6n9lvvCmdSZnVzHlSk4QxLk+9j6b9ePqQqqCkEExoAiWCtFdF7yHwsGwVorovdmLqhsAIW1tojAEDY6iWqNxDbCHY71vgIF2ii6DVtpYNje6NxCsv1Ht3/1sz5VO+/HfEsOm7tJ09t7LiA0NL+T62Y2XlHROp+3l9AAIhACNojAEDEA9FT0laZAi/3mH1BrJ4TRxtTFTNQC5zH1BFahsi7ZSRn0p2Jl+y1RjxgCoUNUQN5eyOiQ6jEdxjPIy2vULL2QIhACMoSAEBvWSignawQd1kP78+xHa4QRCFX8AkLQj87qe2Juz1/kMAFShIAQGd+H8dbUkRfavO8yn/ySaetNi44olEfBEMBXYnTNh8wAAUKEgBAVfrLYSCPC+SMX0XolIOC7yt+l/VD3zOBDxcApXeMA9DABUJRgMIWOrxTh6YtfuQA8oL3CKkrPwBwXRu+xj4r/pfu6a0ZQAtUiQQEe9Vqv///xFTVFVWAqCbx6mHAAAAAIQBA37lnwAAAAEAAAAAAAAAAAAAAAAAaQsapAAAOZEH7MqAAAA5kQfsyom4iWYKAAuA8QMzFoQDMsepxAAAAAwAAAAAAAAD7ldYAhG45I37RAw0RTRZWiqKBJ/YFN4aNT9bitb4fJoNmrGjFhqWW4mHK8W3HqkYaQ6IY6iWqNxDbCHY71vgIF2ii6DVtpYNje6NxCsv1Ht3/1sCIQIhXl8jiUoz9v0nAfowJAa32ukK4ZqMjMunM7RfGjAkA+yLfWR3L6JvwdNf0nYu8Pkttb7JW/GCopjd6TBDgqvKfyDrKutoyhLxQGBhYgCYAAA5kQfORgQDMxaE5h+YyPv5Ab0he+X0V04LTU5y9jHhfrNdkp5eyQ5BhcPuqXB1lCEqPAYCKf1eTtUuOGhxe703W5RaV+4lTYriTwCYAAA5kQfdiE0DfuWePi7v"),
        SeqNo = 5,
        FecType = new FecRaptorQ
        {
            DataSize = 4988,
            SymbolSize = 768,
            SymbolsCount = 7
        },
        Date = 1762335405,
        Signature = Ed25519Signature.FromBase64("fglSA1PCYL+n63eeuZHP/YM8s8iy+vDTiJgpPSwl11zwD8TOcHzDuNrn+boy8nJ2x6/NesC9Tphv2uL3x05JCQ==")
    };

    [Fact]
    public void Serialize()
    {
        Assert.Equal(
     "jCAaxt8QciLYA+aYgPlvRG2zC7X2vZ2CeTnlgwy56X0=",
            Broadcast.GetHash().ToString(BytesEncoding.Base64)
        );
    }

    [Fact]
    public void TransferId()
    {
        Hash hash = Hash.FromHex("3BAA789267B2C54DB196FB983410C3D339B2B0AB49AE37CC7ABE2E0CA8117571");
        BroadcastFecId broadcastFecId = new(Broadcast);

        Assert.Equal(hash, broadcastFecId.GetHash());
        Assert.Equal(hash, BroadcastFecId.GetHash(Broadcast));
        Assert.Equal(hash, Broadcast.GetTransferId());
        Assert.Equal(108, broadcastFecId.GetPayloadSize(true));
        Assert.Equal(104, broadcastFecId.GetPayloadSize(false));
    }

    [Fact]
    public void BroadcastIdHash()
    {
        Hash hash = Hash.FromHex("76F3DF1E0EA75B4D754014FDC851AEEA39EE234C1DDCF29B26186F824C7DC806");
        BroadcastFecPartId broadcastFecPartId = new(Broadcast);

        Assert.Equal(hash, broadcastFecPartId.GetHash());
        Assert.Equal(hash, BroadcastFecPartId.GetHash(Broadcast));
        Assert.Equal(hash, Broadcast.GetBroadcastIdHash());
        Assert.Equal(72, broadcastFecPartId.GetPayloadSize(true));
        Assert.Equal(68, broadcastFecPartId.GetPayloadSize(false));
    }

    [Fact]
    public void AnySender()
    {
        BroadcastFec broadcast1 = Broadcast with { Flags = BroadcastFlag.AnySender };
        BroadcastFec broadcast2 = broadcast1 with { Source = new PubED25519 { Key = Hash.CreateRandom() } };

        Assert.True(broadcast1.AnySenderAllowed);
        Assert.Equal(broadcast1.GetTransferId(), broadcast2.GetTransferId());
    }

    [Fact]
    public void SingleSource()
    {
        BroadcastFec broadcast1 = Broadcast with { Flags = BroadcastFlag.None };
        BroadcastFec broadcast2 = broadcast1 with { Source = new PubED25519 { Key = Hash.CreateRandom() } };

        Assert.False(broadcast1.AnySenderAllowed);
        Assert.NotEqual(broadcast1.GetTransferId(), broadcast2.GetTransferId());
    }
}