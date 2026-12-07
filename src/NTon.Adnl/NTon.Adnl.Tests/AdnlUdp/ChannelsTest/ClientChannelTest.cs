using System.Security.Cryptography;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Adnl.Tests.Helpers;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlUdp;

public class ClientChannelTest
{
    private static readonly PubED25519 _pubKey1 = new() { Key = Hash.CreateRandom() };
    private static readonly PubED25519 _pubKey2 = new() { Key = Hash.CreateRandom() };
    private static readonly AdnlEd25519KeyPair _channelKeys1 = new();
    private static readonly AdnlEd25519KeyPair _channelKeys2 = new();
    private static readonly ClientChannel _channel1 = new(
        _pubKey1,
        _pubKey2,
        _channelKeys1,
        _channelKeys2.PublicKey.Key
    );
    private static readonly ClientChannel _channel2 = new(
        _pubKey2,
        _pubKey1,
        _channelKeys2,
        _channelKeys1.PublicKey.Key
    );
    private ulong _seqNo;

    [Fact]
    public void Messaging()
    {
        SendPacketTo(_channel1, _channel2);
        SendPacketTo(_channel2, _channel1);
    }

    [Fact]
    public void MultiMessaging()
    {
        for (int i = 0; i < 10; i++)
        {
            SendPacketTo(_channel1, _channel2);
            SendPacketTo(_channel2, _channel1);
        }
    }

    [Fact]
    public void InvalidChecksum()
    {
        PacketContents packet = GetPacket();
        byte[] buffer = new byte[_channel1.GetBufferSize(packet)];

        _channel1.SerializePacket(buffer, packet);
        RandomNumberGenerator.Fill(buffer.AsSpan(ClientChannel.ChecksumPosition, Hash.BytesSize));

        TLReaderException ex = Assert.Throws<TLReaderException>(() => _channel2.DeserializePacket(buffer));
        Assert.Equal(
            $"Invalid checksum of a channel {nameof(PacketContents)} data.",
            ex.Message
        );
    }

    [Fact]
    public void ChannelKey()
    {
        Assert.Equal(_channel1.DecryptKey.GetHash(), _channel1.GetChannelKey());
    }
    private void SendPacketTo(ClientChannel from, ClientChannel to)
    {
        PacketContents packet = GetPacket();
        byte[] buffer = new byte[from.GetBufferSize(packet)];

        from.SerializePacket(buffer, packet);

        Assert.Equal(from.EncryptKey.GetHash(), new Hash(buffer.AsMemory(0, Hash.BytesSize), false));
        AssertPacketContents.Equal(packet, to.DeserializePacket(buffer));
    }
    private PacketContents GetPacket()
    {
        return new PacketContents
        {
            Message = new AdnlQuery { QueryId = Hash.CreateRandom(), Data = new(AdnlNop.Instance) },
            SeqNo = ++_seqNo,
            ConfirmSeqNo = _seqNo
        }.GenerateRand();
    }
}