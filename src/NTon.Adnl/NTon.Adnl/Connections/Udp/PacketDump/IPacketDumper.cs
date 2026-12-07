using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Udp;

public interface IPacketDumper : IDisposable
{
    void Post(PacketContentsSlim packet, bool isClientChannel, bool outgoing);
    void Post(PacketContents packet, bool isClientChannel, bool outgoing);
}