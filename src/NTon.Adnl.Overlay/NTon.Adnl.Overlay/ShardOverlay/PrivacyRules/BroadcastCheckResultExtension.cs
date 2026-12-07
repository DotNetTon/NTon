namespace NTon.Adnl.Overlay;

public static class BroadcastCheckResultExtension
{
    public static BroadcastCheckResult Max(this BroadcastCheckResult self, BroadcastCheckResult other)
        => (BroadcastCheckResult)Math.Max((int)self, (int)other);
    public static BroadcastCheckResult Min(this BroadcastCheckResult self, BroadcastCheckResult other)
        => (BroadcastCheckResult)Math.Min((int)self, (int)other);
}