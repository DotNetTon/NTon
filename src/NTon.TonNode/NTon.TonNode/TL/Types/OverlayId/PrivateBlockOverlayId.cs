using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.privateBlockOverlayId " +
    "zero_state_file_hash:int256 " +
    "nodes:(vector int256) " +
    "= tonNode.PrivateBlockOverlayId"
)]
public record PrivateBlockOverlayId : TLSchema<PrivateBlockOverlayId>, IDeserializableTLSchema
{
    [JsonPropertyName("zero_state_file_hash")]
    public Hash ZeroStateFileHash { get; init; } = Hash.Zero;

    [JsonPropertyName("nodes")]
    public required IReadOnlyList<Hash> Nodes { get; init; }

    /// <inheritdoc/>
    public PrivateBlockOverlayId() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrivateBlockOverlayId(ref TLReader reader)
    {
        ZeroStateFileHash = new(ref reader);
        Nodes = reader.ReadSchemas<Hash>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ZeroStateFileHash.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Nodes, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(ZeroStateFileHash, false);
        writer.WriteSchemas(Nodes, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new PrivateBlockOverlayId(ref reader);
}