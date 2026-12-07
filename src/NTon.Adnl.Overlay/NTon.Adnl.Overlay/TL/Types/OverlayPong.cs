using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.pong = overlay.Pong")]
public record OverlayPong : TLSchema<OverlayPong>, IOverlayTLSchema, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static OverlayPong Instance { get; } = new();

    /// <inheritdoc/>
    public OverlayPong() { }

    /// <inheritdoc/>
    public OverlayPong(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => Instance;
}