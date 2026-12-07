namespace NTon.Adnl.Connections.Tcp;

internal abstract class AdnlTcpCore : IDisposable
{
    public const int HandshakePacketSize = 256;
    public const int RandomBytesSize = 160;
    public const int RandomBytesPosition = 96;
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected abstract void Dispose(bool disposing);
}