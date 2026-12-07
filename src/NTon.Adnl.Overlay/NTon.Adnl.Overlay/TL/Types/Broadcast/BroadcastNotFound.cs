using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastNotFound = overlay.Broadcast")]
public record BroadcastNotFound : TLSchema<BroadcastNotFound>, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static BroadcastNotFound Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}