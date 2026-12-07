using System.Security.Cryptography;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Utils;

namespace NTon.Adnl.Tests.AdnlUdp;

public class PacketContentsSlimTest
{
    private static readonly Ed25519KeyPair Keys = new(
        Convert.FromHexString("2B44DBE8BCDE666F15213F02DDEA64E9D440E37DCFBB33BF1CA6881908938F89")
    );
    private static readonly PubED25519 PublicKey = new() { Key = new(Keys.PublicKey) };
    private static readonly PacketContents Packet = new PacketContents
    {
        Rand1 = new(new byte[PacketContents.RandSize1]),
        From = PublicKey,
        FromShort = new() { Id = PublicKey.GetHash() },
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
    private readonly byte[] _packetData = Packet.ToBytes(true);
    static PacketContentsSlimTest()
    {
        Assert.NotNull(Packet.Signature);
        Assert.Equal(
      "MdS+/QTJJCaSrceJ6VQ8Xyz3549LVCWQfy5M1rqFEtL7N6BKhFbouaTvDsbo/ghNNi5+aiFYauf7bBsGnNWuDw==",
            Packet.Signature.ToString(BytesEncoding.Base64)
        );
        Assert.True(Packet.VerifySign(Keys.PublicKey.Span));
    }

    [Fact]
    public void PayloadSize()
    {
        PacketContents packet = new()
        {
            Rand1 = new(new byte[PacketContents.RandSize1]),
            Rand2 = new(new byte[PacketContents.RandSize1])
        };
        Assert.Equal(24, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { From = new PubED25519 { Key = Hash.Zero } };
        Assert.Equal(24 + packet.From.GetPayloadSize(true), packet.ToSlim(Keys).PayloadSize);
        Assert.Equal(60, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { FromShort = new() { Id = Hash.Zero } };
        Assert.Equal(60 + packet.FromShort.GetPayloadSize(false), packet.ToSlim(Keys).PayloadSize);
        Assert.Equal(92, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { Message = AdnlNop.Instance };
        Assert.Equal(92 + packet.Message.GetPayloadSize(true), packet.ToSlim(Keys).PayloadSize);
        Assert.Equal(96, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { Message = null, Messages = [AdnlNop.Instance, AdnlNop.Instance] };
        Assert.Equal(104, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { Addresses = new() { Addresses = [] } };
        Assert.Equal(104 + packet.Addresses.GetPayloadSize(false), packet.ToSlim(Keys).PayloadSize);
        Assert.Equal(124, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { PriorityAddresses = new() { Addresses = [] } };
        Assert.Equal(124 + packet.PriorityAddresses.GetPayloadSize(false), packet.ToSlim(Keys).PayloadSize);
        Assert.Equal(144, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { SeqNo = 1 };
        Assert.Equal(152, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { ConfirmSeqNo = 1 };
        Assert.Equal(160, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { RecvAddrListVersion = 1 };
        Assert.Equal(164, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { RecvPriorityAddrListVersion = 1 };
        Assert.Equal(168, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { ReinitDate = 1 };
        Assert.Equal(176, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { ReinitDate = null, DstReinitDate = 1 };
        Assert.Equal(176, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { ReinitDate = 1 };
        Assert.Equal(176, packet.ToSlim(Keys).PayloadSize);

        packet = packet with { Signature = new(new byte[Ed25519Signature.BytesSize]) };
        Assert.Equal(244, packet.ToSlim(Keys).PayloadSize);
    }

    [Fact]
    public void Serialize()
    {
        PacketContents packet = new()
        {
            Rand1 = new(RandomNumberGenerator.GetBytes(PacketContents.RandSize1)),
            Rand2 = new(RandomNumberGenerator.GetBytes(PacketContents.RandSize1))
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
    public void Sign()
    {
        PacketContentsSlim packetSlim = Packet.ToSlim(Keys);
        byte[] packetData = new byte[packetSlim.PayloadSize];
        packetSlim.Serialize(packetData);

        TLReader reader = new(packetData) { Position = 4 };
        PacketContents packet = new(ref reader);

        Assert.NotNull(packet.Signature);
        Assert.False(packet.Signature.IsEmpty);
        Assert.True(packet.VerifySign(Keys.PublicKey.Span));

        packetSlim = new(packetData);
        Assert.True(packetSlim.VerifySign(Keys.PublicKey.Span));
    }

    [Fact]
    public void VerifySign()
    {
        PacketContentsSlim packetSlim = new(_packetData);

        Assert.Equal(Ed25519Signature.BytesSize, packetSlim.Signature.Length);
        Assert.Equal(packetSlim.Signature, Packet.Signature!.AsSpan());
        Assert.True(packetSlim.VerifySign(Keys.PublicKey.Span));
    }

    [Fact]
    public void SignatureMismatch()
    {
        PacketContentsSlim packetSlim = new(_packetData);

        Assert.Equal(Ed25519Signature.BytesSize, packetSlim.Signature.Length);
        Assert.Equal(packetSlim.Signature, Packet.Signature!.AsSpan());
        Assert.False(packetSlim.VerifySign(new Ed25519KeyPair().PublicKey.Span));
    }

    [Fact]
    public void EmptySignature()
    {
        PacketContents packet = new();

        Assert.Null(packet.Signature);
        Assert.False(packet.VerifySign(Keys.PublicKey.Span));
    }

    [Fact]
    public void WrongOpcode()
    {
        byte[] buffer = RandomNumberGenerator.GetBytes(4);
        int opCode = BitConverter.ToInt32(buffer, 0);

        TLReaderException ex = Assert.Throws<TLReaderException>(() => _ = new PacketContentsSlim(buffer));
        Assert.Equal(
            $"Invalid prefix: 0x{PacketContents.OpCode.ToHex()} expected, actual 0x{opCode.ToHex()}.",
            ex.Message
        );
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
        int payloadSize = packet.GetPayloadSize(true);
        int endPos = payloadSize - (packet.Signature is null ? 7 : 75);
        PacketContentsSlim packetSlim = packet.ToSlim(Keys);
        Span<byte> packetDataSlim = new byte[payloadSize];
        packetSlim.Serialize(packetDataSlim);

        Span<byte> packetData = new byte[payloadSize];
        TLWriter writer = new(packetData);
        writer.WriteSchema(packet, true);
        writer.EndWrite();

        Assert.Equal(0, writer.AvailableLength);
        Assert.Equal(packetData[0..4], packetDataSlim[0..4]); // assert opcode
        Assert.Equal(packetData[12..endPos], packetDataSlim[12..endPos]); // assert packet params + 1 byte of signature TL array
        Assert.Equal(packetData[^11..^7], packetDataSlim[^11..^7]); // 3 byte of signature TL array + 1 byte of rand2 TL array
    }
}