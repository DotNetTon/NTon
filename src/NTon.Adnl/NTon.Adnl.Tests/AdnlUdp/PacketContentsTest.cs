using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Tests.AdnlUdp;

public class PacketContentsTest
{
    private static readonly AdnlEd25519KeyPair Keys = new(
        Convert.FromHexString("2B44DBE8BCDE666F15213F02DDEA64E9D440E37DCFBB33BF1CA6881908938F89")
    );

    [Fact]
    public void RandConstraints()
    {
        byte[][] validSizes = [
            new byte[PacketContents.RandSize1],
            new byte[PacketContents.RandSize2],
        ];
        byte[][] invalidSizes = [
            [],
            new byte[1],
            new byte[6],
            new byte[8],
            new byte[14],
            new byte[16]
        ];

        foreach (byte[] size in invalidSizes)
        {
            Assert.Throws<ArgumentException>(() => new PacketContents { Rand1 = new(size) });
            Assert.Throws<ArgumentException>(() => new PacketContents { Rand2 = new(size) });
        }

        foreach (byte[] size in validSizes)
        {
            _ = new PacketContents { Rand1 = new(size) };
            _ = new PacketContents { Rand2 = new(size) };
        }
    }

    [Fact]
    public void PayloadSize()
    {
        PacketContents packet = new();
        Assert.Equal(PacketContents.MinPayloadSize, packet.GetPayloadSize(true));

        packet = packet with
        {
            Rand1 = new(new byte[PacketContents.RandSize1]),
            Rand2 = new(new byte[PacketContents.RandSize2])
        };
        Assert.Equal(32, packet.GetPayloadSize(true));

        packet = packet with { From = new PubED25519 { Key = Hash.Zero } };
        Assert.Equal(32 + packet.From.GetPayloadSize(true), packet.GetPayloadSize(true));
        Assert.Equal(68, packet.GetPayloadSize(true));

        packet = packet with { FromShort = new() { Id = Hash.Zero } };
        Assert.Equal(68 + packet.FromShort.GetPayloadSize(false), packet.GetPayloadSize(true));
        Assert.Equal(100, packet.GetPayloadSize(true));

        packet = packet with { Message = AdnlNop.Instance };
        Assert.Equal(100 + packet.Message.GetPayloadSize(true), packet.GetPayloadSize(true));
        Assert.Equal(104, packet.GetPayloadSize(true));

        packet = packet with { Message = null, Messages = [AdnlNop.Instance, AdnlNop.Instance] };
        Assert.Equal(112, packet.GetPayloadSize(true));

        packet = packet with { Addresses = new() { Addresses = [] } };
        Assert.Equal(112 + packet.Addresses.GetPayloadSize(false), packet.GetPayloadSize(true));
        Assert.Equal(132, packet.GetPayloadSize(true));

        packet = packet with { PriorityAddresses = new() { Addresses = [] } };
        Assert.Equal(132 + packet.PriorityAddresses.GetPayloadSize(false), packet.GetPayloadSize(true));
        Assert.Equal(152, packet.GetPayloadSize(true));

        packet = packet with { SeqNo = 1 };
        Assert.Equal(160, packet.GetPayloadSize(true));

        packet = packet with { ConfirmSeqNo = 1 };
        Assert.Equal(168, packet.GetPayloadSize(true));

        packet = packet with { RecvAddrListVersion = 1 };
        Assert.Equal(172, packet.GetPayloadSize(true));

        packet = packet with { RecvPriorityAddrListVersion = 1 };
        Assert.Equal(176, packet.GetPayloadSize(true));

        packet = packet with { ReinitDate = 1 };
        Assert.Equal(184, packet.GetPayloadSize(true));

        packet = packet with { ReinitDate = null, DstReinitDate = 1 };
        Assert.Equal(184, packet.GetPayloadSize(true));

        packet = packet with { ReinitDate = 1 };
        Assert.Equal(184, packet.GetPayloadSize(true));

        packet = packet with { Signature = new(new byte[Ed25519Signature.BytesSize]) };
        Assert.Equal(252, packet.GetPayloadSize(true));
    }

    [Fact]
    public void Serialize()
    {
        PacketContents packet = new()
        {
            Rand1 = new(RandomNumberGenerator.GetBytes(PacketContents.RandSize1)),
            Rand2 = new(RandomNumberGenerator.GetBytes(PacketContents.RandSize2))
        };
        AssertSerialize(packet);

        packet = packet with { From = new PubED25519 { Key = Hash.Zero } };
        AssertSerialize(packet);

        packet = packet with { FromShort = new() { Id = Hash.Zero } };
        AssertSerialize(packet);

        packet = packet with { Message = AdnlNop.Instance };
        AssertSerialize(packet);

        packet = packet with { Message = null, Messages = [AdnlNop.Instance, AdnlNop.Instance] };
        AssertSerialize(packet);

        packet = packet with { Addresses = new() { Addresses = [] } };
        AssertSerialize(packet);

        packet = packet with { PriorityAddresses = new() { Addresses = [] } };
        AssertSerialize(packet);

        packet = packet with { SeqNo = 1 };
        AssertSerialize(packet);

        packet = packet with { ConfirmSeqNo = 1 };
        AssertSerialize(packet);

        packet = packet with { RecvAddrListVersion = 1 };
        AssertSerialize(packet);

        packet = packet with { RecvPriorityAddrListVersion = 1 };
        AssertSerialize(packet);

        packet = packet with { ReinitDate = 1 };
        AssertSerialize(packet);

        packet = packet with { ReinitDate = null, DstReinitDate = 1 };
        AssertSerialize(packet);

        packet = packet with { ReinitDate = 1 };
        AssertSerialize(packet);

        packet = packet with { Signature = new(new byte[Ed25519Signature.BytesSize]) };
        AssertSerialize(packet);
    }

    [Fact]
    public void Flags()
    {
        PacketContents packet = new() {
            Rand1 = new(new byte[PacketContents.RandSize1]),
            Rand2 = new(new byte[PacketContents.RandSize2])
        };
        Assert.Equal(0, packet.Flags);

        packet = packet with { From = new PubED25519 { Key = Hash.Zero } };
        PacketContents nullPacket = packet with { From = null };
        Assert.Equal(1, packet.Flags);
        Assert.Equal(0, nullPacket.Flags);

        packet = packet with { FromShort = new() { Id = Hash.Zero } };
        nullPacket = packet with { FromShort = null };
        Assert.Equal(3, packet.Flags);
        Assert.Equal(1, nullPacket.Flags);

        packet = packet with { Message = AdnlNop.Instance };
        nullPacket = packet with { Message = null };
        Assert.Equal(7, packet.Flags);
        Assert.Equal(3, nullPacket.Flags);

        packet = packet with { Message = null, Messages = [AdnlNop.Instance, AdnlNop.Instance] };
        nullPacket = packet with { Messages = null };
        Assert.Equal(11, packet.Flags);
        Assert.Equal(3, nullPacket.Flags);

        packet = packet with { Addresses = new() { Addresses = [] } };
        nullPacket = packet with { Addresses = null };
        Assert.Equal(27, packet.Flags);
        Assert.Equal(11, nullPacket.Flags);

        packet = packet with { PriorityAddresses = new() { Addresses = [] } };
        nullPacket = packet with { PriorityAddresses = null };
        Assert.Equal(59, packet.Flags);
        Assert.Equal(27, nullPacket.Flags);

        packet = packet with { SeqNo = 1 };
        nullPacket = packet with { SeqNo = null };
        Assert.Equal(123, packet.Flags);
        Assert.Equal(59, nullPacket.Flags);

        packet = packet with { ConfirmSeqNo = 1 };
        nullPacket = packet with { ConfirmSeqNo = null };
        Assert.Equal(251, packet.Flags);
        Assert.Equal(123, nullPacket.Flags);

        packet = packet with { RecvAddrListVersion = 1 };
        nullPacket = packet with { RecvAddrListVersion = null };
        Assert.Equal(507, packet.Flags);
        Assert.Equal(251, nullPacket.Flags);

        packet = packet with { RecvPriorityAddrListVersion = 1 };
        nullPacket = packet with { RecvPriorityAddrListVersion = null };
        Assert.Equal(1019, packet.Flags);
        Assert.Equal(507, nullPacket.Flags);

        packet = packet with { ReinitDate = 1 };
        nullPacket = packet with { ReinitDate = null };
        Assert.Equal(2043, packet.Flags);
        Assert.Equal(1019, nullPacket.Flags);

        packet = packet with { DstReinitDate = 1 };
        nullPacket = packet with { DstReinitDate = null };
        Assert.Equal(2043, packet.Flags);
        Assert.Equal(1019, nullPacket.Flags);

        packet = packet with { Signature = new(new byte[Ed25519Signature.BytesSize]) };
        nullPacket = packet with { Signature = null };
        Assert.Equal(4091, packet.Flags);
        Assert.Equal(2043, nullPacket.Flags);
    }

    [Fact]
    public void Signature()
    {
        PacketContents packet = new PacketContents
        {
            Rand1 = new(new byte[PacketContents.RandSize1]),
            From = Keys.PublicKey,
            FromShort = new() { Id = Keys.PublicKey.GetHash() },
            Messages = [AdnlNop.Instance, AdnlNop.Instance],
            Addresses = new() { Addresses = [] },
            PriorityAddresses = new() { Addresses = [] },
            SeqNo = 1,
            ConfirmSeqNo = 2,
            RecvAddrListVersion = 3,
            RecvPriorityAddrListVersion = 4,
            ReinitDate = 5,
            DstReinitDate = 6,
            Rand2 = new(new byte[PacketContents.RandSize2])
        }.Sign(Keys);

        Assert.NotNull(packet.Signature);
        Assert.Equal(
      "MdS+/QTJJCaSrceJ6VQ8Xyz3549LVCWQfy5M1rqFEtL7N6BKhFbouaTvDsbo/ghNNi5+aiFYauf7bBsGnNWuDw==",
            packet.Signature.ToString(Utils.BytesEncoding.Base64)
        );
        Assert.True(packet.VerifySign(Keys.PublicKey));
        Assert.False(packet.VerifySign(new Ed25519KeyPair().PublicKey.Span));
    }

    [Fact]
    public void EmptySignature()
    {
        PacketContents packet = new();

        Assert.Null(packet.Signature);
        Assert.False(packet.VerifySign(Keys.PublicKey));
    }

    [Fact]
    public void Constraints()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            _ = new PacketContents
            {
                Message = AdnlNop.Instance,
                Messages = [AdnlNop.Instance, AdnlNop.Instance]
            };
        });
        Assert.Throws<ArgumentException>(() =>
        {
            _ = new PacketContents
            {
                Messages = [AdnlNop.Instance, AdnlNop.Instance],
                Message = AdnlNop.Instance
            };
        });
    }
    private static void AssertSerialize(PacketContents packet)
    {
        TLWriter writer = new(new byte[packet.GetPayloadSize(true)]);
        writer.WriteSchema(packet, true);
        writer.EndWrite();

        Assert.Equal(0, writer.AvailableLength);
    }
}