using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.ping = overlay.Pong")]
public record OverlayPing : TLSchema<OverlayPing>, IOverlayTLSchema, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static OverlayPing Instance { get; } = new();

    /// <inheritdoc/>
    public OverlayPing() { }

    /// <inheritdoc/>
    public OverlayPing(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => Instance;
}