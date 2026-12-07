using System.Net;
using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Udp;

internal readonly struct AdnlUdpPacket(
    AdnlUdpArrayPool arrayPool,
    byte[] buffer,
    int dataSize,
    IPEndPoint remoteEndPoint
)
{
    public const int MaxDataSize = 1440;
    public const int MaxDataSizeReserved = MaxDataSize + 128;
    public const int MinDataSize = ClientChannel.PacketHeaderSize + PacketContents.MinPayloadSize;
    public Memory<byte> Data { get; } = new(buffer, 0, dataSize);
    public IPEndPoint RemoteEndPoint { get; } = remoteEndPoint;
    public Hash RecipientId { get; } = new(new(buffer, 0, Hash.BytesSize), false);
    public void ReturnBuffer() => arrayPool.Return(buffer);
}