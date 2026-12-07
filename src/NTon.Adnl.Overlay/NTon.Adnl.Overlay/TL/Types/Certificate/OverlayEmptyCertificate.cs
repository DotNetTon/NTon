using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.emptyCertificate = overlay.Certificate")]
public record OverlayEmptyCertificate : TLSchema<OverlayEmptyCertificate>, IOverlayCertificate
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static OverlayEmptyCertificate Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}