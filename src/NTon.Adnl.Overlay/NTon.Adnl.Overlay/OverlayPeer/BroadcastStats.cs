namespace NTon.Adnl.Overlay;

public class BroadcastStats
{
    public DateTimeOffset LastReceivedTime { get; private set; } = DateTimeOffset.UnixEpoch;
    public uint Total { get; private set; }
    public void Notify()
    {
        LastReceivedTime = DateTimeOffset.UtcNow;
        Total++;
    }
}