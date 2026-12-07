using System.Text;
using NTon.Adnl.TL;
using NTon.Json;
using NTon.Utils;

namespace NTon.Adnl.Connections.Udp;

internal class FilePacketDumper(string filePath) : IPacketDumper
{
    private readonly StreamWriter _stream = new(filePath);
    private readonly AsyncLock _lock = new();
    private bool _isDisposed;
    public void Post(PacketContentsSlim packet, bool isClientChannel, bool outgoing)
        => Write(packet.ToFull().AsJson(), isClientChannel, outgoing);
    public void Post(PacketContents packet, bool isClientChannel, bool outgoing)
        => Write(packet.AsJson(), isClientChannel, outgoing);
    private async void Write(string packetData, bool isClientChannel, bool outgoing)
    {
        StringBuilder sb = new();
        sb.Append($"[{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")}]");
        sb.Append(' ');
        sb.Append(isClientChannel ? "Channel" : "Root");
        sb.Append(' ');
        sb.AppendLine(outgoing ? "Outgoing" : "Incoming");
        sb.AppendLine(packetData);

        using (await _lock.LockAsync().ConfigureAwait(false))
        {
            try
            {
                await _stream.WriteAsync(sb.ToString()).ConfigureAwait(false);
                await _stream.FlushAsync().ConfigureAwait(false);
            }
            catch { }
        }
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _stream.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}