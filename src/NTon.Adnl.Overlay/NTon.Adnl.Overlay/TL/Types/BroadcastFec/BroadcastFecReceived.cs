using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a notification about FEC broadcast part that was received.
/// </summary>
[TLSchema("overlay.fec.received hash:int256 = overlay.Broadcast")]
public record BroadcastFecReceived : TLSchema<BroadcastFecReceived>, IDeserializableTLSchema
{
    /// <summary>
    /// The hash of the broadcast part ID.
    /// </summary>
    public Hash Hash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public BroadcastFecReceived() { }

    /// <inheritdoc/>
    public BroadcastFecReceived(ref TLReader reader) => Hash = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Hash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastFecReceived(ref reader);
}