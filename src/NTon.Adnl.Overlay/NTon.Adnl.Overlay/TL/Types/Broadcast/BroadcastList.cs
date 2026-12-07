using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcastList hashes:(vector int256) = overlay.BroadcastList")]
public record BroadcastList : TLSchema<BroadcastList>, IDeserializableTLSchema
{
    [JsonPropertyName("hashes")]
    public required IReadOnlyList<Hash> Hashes { get; init; }

    /// <inheritdoc/>
    public BroadcastList() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastList(ref TLReader reader) => Hashes = reader.ReadSchemas<Hash>().AsReadOnly();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Hashes, false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Hashes, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastList(ref reader);
}