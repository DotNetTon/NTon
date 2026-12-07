using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.getBroadcast hash:int256 = overlay.Broadcast")]
public record GetBroadcast : TLSchema<GetBroadcast>, IOverlayTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("hash")]
    public Hash Hash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public GetBroadcast() { }

    /// <inheritdoc/>
    public GetBroadcast(ref TLReader reader) => Hash = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Hash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetBroadcast(ref reader);
}