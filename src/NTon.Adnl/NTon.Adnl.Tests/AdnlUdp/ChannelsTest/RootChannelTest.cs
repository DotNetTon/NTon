using System.Security.Cryptography;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Adnl.Tests.Helpers;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.AdnlUdp;

public class RootChannelTest
{
    private static readonly RootChannel _rootChannel1;
    private static readonly RootChannel _rootChannel2;
    static RootChannelTest()
    {
        AdnlEd25519KeyPair keys1 = new();
        AdnlEd25519KeyPair keys2 = new();

        _rootChannel1 = new(keys1, keys2.PublicKey);
        _rootChannel2 = new(keys2, keys1.PublicKey);
    }

    [Fact]
    public void Messaging()
    {
        SendPacketTo(_rootChannel1, _rootChannel2);
        SendPacketTo(_rootChannel2, _rootChannel1);
    }

    [Fact]
    public void NotEnoughData()
    {
        byte[] buffer = new byte[Hash.BytesSize + RootChannel.MinDeserializeDataSize - 1];

        TLReaderException ex = Assert.Throws<TLReaderException>(() => _rootChannel2.DeserializePacket(buffer));
        Assert.Equal(
            $"The data is too short to deserialize a {nameof(PacketContents)}. " +
            $"{RootChannel.MinDeserializeDataSize} bytes needed. " +
            $"{buffer.Length - Hash.BytesSize} bytes available.",
            ex.Message
        );
    }

    [Fact]
    public void InvalidChecksum()
    {
        PacketContents packet = GetPacket(_rootChannel1.Keys);
        byte[] buffer = new byte[_rootChannel1.GetBufferSize(packet)];

        _rootChannel1.SerializePacket(buffer, packet);
        RandomNumberGenerator.Fill(buffer.AsSpan(RootChannel.ChecksumPosition, Hash.BytesSize));

        TLReaderException ex = Assert.Throws<TLReaderException>(() => _rootChannel2.DeserializePacket(buffer));
        Assert.Equal(
            $"Invalid checksum of a root {nameof(PacketContents)} data.",
            ex.Message
        );
    }
    private static void SendPacketTo(RootChannel from, RootChannel to)
    {
        PacketContents packet = GetPacket(from.Keys);
        byte[] buffer = new byte[from.GetBufferSize(packet)];
        TLReader reader = new(buffer);

        from.SerializePacket(buffer, packet);

        Assert.Equal(to.Keys.PublicKey.GetHash(), new Hash(ref reader));
        Assert.Equal(from.Keys.PublicKey.Key, new Hash(ref reader));
        AssertPacketContents.Equal(packet, to.DeserializePacket(buffer));
    }
    private static PacketContents GetPacket(AdnlEd25519KeyPair keys)
    {
        return new PacketContents
        {
            From = keys.PublicKey,
            FromShort = new IdShort { Id = keys.PublicKey.GetHash() },
            Message = new AdnlQuery { QueryId = Hash.CreateRandom(), Data = new(AdnlNop.Instance) },
            SeqNo = 1,
            ConfirmSeqNo = 2,
            RecvAddrListVersion = 3,
            ReinitDate = 4,
            DstReinitDate = 5,
            RecvPriorityAddrListVersion = 6
        }.GenerateRand().Sign(keys);
    }
}