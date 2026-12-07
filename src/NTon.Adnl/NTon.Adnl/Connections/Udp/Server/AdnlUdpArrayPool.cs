using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections.Udp;

internal class AdnlUdpArrayPool(int poolSize, ILogger? logger = null)
    : FixedArrayPool<byte>(AdnlUdpPacket.MaxDataSizeReserved, poolSize, logger)
{
    public byte[] Rent() => Rent(AdnlUdpPacket.MaxDataSizeReserved);
}