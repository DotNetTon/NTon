using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Udp;

public abstract class AdnlUdpChannel
{
    protected abstract int PacketDataPosition { get; }

    /// <summary>
    /// Calculates a buffer size to store the packet.
    /// </summary>
    /// <param name="packet">The packet.</param>
    /// <returns>The buffer size.</returns>
    public int GetBufferSize(PacketContents packet) => PacketDataPosition + packet.GetPayloadSize(true);

    /// <inheritdoc cref="GetBufferSize(PacketContents)"/>
    public int GetBufferSize(PacketContentsSlim packet) => PacketDataPosition + packet.PayloadSize;

    /// <summary>
    /// Serializes an ADNL UPD packet to the buffer.
    /// </summary>
    /// <param name="buffer">The buffer to receive serialized packet.</param>
    /// <param name="packet">The packet to serialize.</param>
    public void SerializePacket(Span<byte> buffer, PacketContents packet)
    {
        Span<byte> packetData = buffer[PacketDataPosition..];
        packet.Serialize(packetData);
        InternalSerializePacket(buffer, packetData);
    }

    /// <inheritdoc cref="SerializePacket(Span{byte}, PacketContents)"/>
    public void SerializePacket(Span<byte> buffer, PacketContentsSlim packet)
    {
        Span<byte> packetData = buffer[PacketDataPosition..];
        packet.Serialize(packetData);
        InternalSerializePacket(buffer, packetData);
    }

    /// <summary>
    /// Deserializes an ADNL UPD packet.
    /// </summary>
    /// <remarks>
    /// <para>The first 32 bytes (recipient ID) of the <paramref name="buffer"/> will be skipped.</para>
    /// <para>Packet checksum will be verified in this method.</para>
    /// </remarks>
    /// <param name="buffer">The raw packet data.</param>
    /// <returns>The deserialized ADNL UPD packet.</returns>
    /// <inheritdoc cref="TLReaderException"/>
    public PacketContents DeserializePacket(Span<byte> buffer)
    {
        Span<byte> packetData = InternalDeserializePacket(buffer);
        TLReader reader = new(packetData);
        PacketContents packet = reader.ReadSchema<PacketContents>();
        reader.EndRead();

        return packet;
    }

    /// <inheritdoc cref="DeserializePacket(Span{byte})"/>
    public PacketContentsSlim DeserializePacketSlim(Span<byte> buffer)
    {
        Span<byte> packetData = InternalDeserializePacket(buffer);
        PacketContentsSlim packet = new(packetData);

        return packet;
    }

    /// <summary>
    /// Gets a recipient ID of the channel to identify incoming packets.
    /// </summary>
    /// <returns>The recipient ID of the channel.</returns>
    public abstract Hash GetChannelKey();
    protected abstract void InternalSerializePacket(Span<byte> buffer, Span<byte> packetData);
    protected abstract Span<byte> InternalDeserializePacket(Span<byte> buffer);
}