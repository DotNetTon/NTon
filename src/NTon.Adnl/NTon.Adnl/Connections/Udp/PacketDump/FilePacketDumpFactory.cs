using NTon.Utils;

namespace NTon.Adnl.Connections.Udp;

public class FilePacketDumpFactory : IPacketDumpFactory
{
    public const string DumpsDirectory = "dumps";
    public FilePacketDumpFactory()
    {
        if (!Directory.Exists(DumpsDirectory))
            Directory.CreateDirectory(DumpsDirectory);
    }
    public IPacketDumper CreateDumper(IAdnlUdpClient udpClient)
    {
        string fileName = $"{udpClient.GetType().Name}_{udpClient.Node.IdShort.Id.ToString(BytesEncoding.Hex)}";
        string filePath = $"{DumpsDirectory}{Path.DirectorySeparatorChar}{fileName}.json";

        return new FilePacketDumper(filePath);
    }
}