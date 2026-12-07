using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a notification about FEC broadcast that was completed (received fully).
/// </summary>
[TLSchema("overlay.fec.completed hash:int256 = overlay.Broadcast")]
public record BroadcastFecCompleted : TLSchema<BroadcastFecCompleted>, IDeserializableTLSchema
{
    /// <inheritdoc cref="BroadcastFec.GetBroadcastIdHash()" path="/returns"/>
    public Hash Hash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public BroadcastFecCompleted() { }

    /// <inheritdoc/>
    public BroadcastFecCompleted(ref TLReader reader) => Hash = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Hash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastFecCompleted(ref reader);
}