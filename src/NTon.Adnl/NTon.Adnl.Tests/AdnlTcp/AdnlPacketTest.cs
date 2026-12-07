using NTon.Adnl.Connections.Tcp;
using NTon.Adnl.TL;

namespace NTon.Adnl.Tests.AdnlTcp;

public class AdnlPacketTest
{
    [Fact]
    public void EmptyPacketDeserialize()
    {
        ArraySegment<byte> data = Convert.FromBase64String("QAAAAH5zvZDYuS+Ni0co48yGSnzPWPNleuHHQhX70n1MGQmtLeAObdpsAXlADaNr80GlqA4066ivxQb8b23RwPVqj3Y=");
        AdnlTcpPacket packet = AdnlTcpPacket.Deserialize(data);

        Assert.Equal(0, packet.PayloadSize);
        Assert.Equal(AdnlTcpPacket.PacketSize, packet.Size.Count);
        Assert.Equal(AdnlTcpPacket.NonceSize, packet.Nonce.Count);
        Assert.Equal(0, packet.Payload.Count);
        Assert.Equal(AdnlTcpPacket.CheckSumSize, packet.CheckSum.Count);
        Assert.True(
            packet.Size.SequenceEqual(data[..AdnlTcpPacket.PacketSize])
        );
        Assert.True(
            packet.Nonce.SequenceEqual(data.Slice(AdnlTcpPacket.PacketSize, AdnlTcpPacket.NonceSize))
        );
        Assert.True(
            packet.Payload.SequenceEqual(
                data.Slice(AdnlTcpPacket.PacketSize + AdnlTcpPacket.NonceSize, packet.PayloadSize)
            )
        );
        Assert.True(
            packet.CheckSum.SequenceEqual(
                data.Slice(
                    AdnlTcpPacket.PacketSize + AdnlTcpPacket.NonceSize + packet.PayloadSize,
                    AdnlTcpPacket.CheckSumSize
                ))
        );
        Assert.True(
            packet.NonceAndPayload.SequenceEqual(
                data.Slice(
                    AdnlTcpPacket.PacketSize,
                    AdnlTcpPacket.NonceSize + packet.PayloadSize
                ))
        );
    }

    [Fact]
    public void PacketDeserialize()
    {
        ArraySegment<byte> data = Convert.FromBase64String("TAAAAH6DIbUy9cqr0Gd3NHeMsqZlJJ8vtmyNi4iBd9R/9Xl/misITU94D7cjzHUIPtQOy/HdED6p9dDU71sDQyAZDnaOUgdPRUXtea3bIhU=");
        AdnlTcpPacket packet = AdnlTcpPacket.Deserialize(data);

        Assert.Equal(12, packet.PayloadSize);
        Assert.Equal(AdnlTcpPacket.PacketSize, packet.Size.Count);
        Assert.Equal(AdnlTcpPacket.NonceSize, packet.Nonce.Count);
        Assert.Equal(12, packet.Payload.Count);
        Assert.Equal(AdnlTcpPacket.CheckSumSize, packet.CheckSum.Count);
        Assert.True(
            packet.Size.SequenceEqual(data[..AdnlTcpPacket.PacketSize])
        );
        Assert.True(
            packet.Nonce.SequenceEqual(data.Slice(AdnlTcpPacket.PacketSize, AdnlTcpPacket.NonceSize))
        );
        Assert.True(
            packet.Payload.SequenceEqual(
                data.Slice(AdnlTcpPacket.PacketSize + AdnlTcpPacket.NonceSize, packet.PayloadSize)
            )
        );
        Assert.True(
            packet.CheckSum.SequenceEqual(
                data.Slice(
                    AdnlTcpPacket.PacketSize + AdnlTcpPacket.NonceSize + packet.PayloadSize,
                    AdnlTcpPacket.CheckSumSize
                ))
        );
        Assert.True(
            packet.NonceAndPayload.SequenceEqual(
                data.Slice(
                    AdnlTcpPacket.PacketSize,
                    AdnlTcpPacket.NonceSize + packet.PayloadSize
                ))
        );
    }

    [Fact]
    public void EmptyPacketSerialize()
    {
        int length = AdnlTcpPacket.EmptyPacketSize;
        ArraySegment<byte> data = new byte[length];
        AdnlTcpPacket packet = new(data, 0);

        packet.Serialize();
        int packetSize = AdnlTcpPacket.DetectSize(data);

        Assert.Equal(AdnlTcpPacket.NonceAndCheckSumSize, packetSize);
        Assert.Equal(0, packet.PayloadSize);
        Assert.Equal(AdnlTcpPacket.PacketSize, packet.Size.Count);
        Assert.Equal(AdnlTcpPacket.NonceSize, packet.Nonce.Count);
        Assert.Equal(0, packet.Payload.Count);
        Assert.Equal(AdnlTcpPacket.CheckSumSize, packet.CheckSum.Count);
        Assert.True(
            packet.Size.SequenceEqual(data[..AdnlTcpPacket.PacketSize])
        );
        Assert.True(packet.ValidateCheckSum());
    }

    [Fact]
    public void PacketSerialize()
    {
        TcpPing ping = TcpPing.CreateRandom();
        int length = AdnlTcpPacket.EmptyPacketSize + ping.GetPayloadSize(true);
        ArraySegment<byte> data = new byte[length];
        AdnlTcpPacket packet = new(data, ping.GetPayloadSize(true));
        TLWriter writer = new(packet.Payload);

        writer.WriteSchema(ping, true);
        writer.EndWrite();
        packet.Serialize();

        int packetSize = AdnlTcpPacket.DetectSize(data);

        Assert.Equal(packetSize, AdnlTcpPacket.NonceAndCheckSumSize + ping.GetPayloadSize(true));
        Assert.Equal(ping.GetPayloadSize(true), packet.PayloadSize);
        Assert.Equal(AdnlTcpPacket.PacketSize, packet.Size.Count);
        Assert.Equal(AdnlTcpPacket.NonceSize, packet.Nonce.Count);
        Assert.Equal(ping.GetPayloadSize(true), packet.Payload.Count);
        Assert.Equal(AdnlTcpPacket.CheckSumSize, packet.CheckSum.Count);
        Assert.True(
            packet.Size.SequenceEqual(data[..AdnlTcpPacket.PacketSize])
        );
        Assert.True(packet.ValidateCheckSum());
    }
}