namespace NTon.Adnl.Connections.Udp;

public interface IPacketDumpFactory
{
    IPacketDumper CreateDumper(IAdnlUdpClient udpClient);
}