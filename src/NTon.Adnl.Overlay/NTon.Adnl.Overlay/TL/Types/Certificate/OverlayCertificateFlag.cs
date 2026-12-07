namespace NTon.Adnl.Overlay.TL;

[Flags]
public enum OverlayCertificateFlag
{
    None = 0,
    AllowFec = 1, // 1 << 0
    Trusted = 2 // 1 << 1
}