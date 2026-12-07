namespace NTon.Adnl.Overlay.TL;

[Flags]
public enum OverlayMessageExtraFlags : uint
{
    None = 0,

    /// <summary>
    /// flags.0
    /// </summary>
    WithCertificate = 1
}