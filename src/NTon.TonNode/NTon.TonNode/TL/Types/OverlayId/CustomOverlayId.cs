using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.customOverlayId " +
    "zero_state_file_hash:int256 " +
    "name:string " +
    "nodes:(vector int256) " +
    "= tonNode.CustomOverlayId"
)]
public record CustomOverlayId : TLSchema<CustomOverlayId>, IDeserializableTLSchema
{
    [JsonPropertyName("zero_state_file_hash")]
    public Hash ZeroStateFileHash { get; init; } = Hash.Zero;

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("nodes")]
    public required IReadOnlyList<Hash> Nodes { get; init; }

    /// <inheritdoc/>
    public CustomOverlayId() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CustomOverlayId(ref TLReader reader)
    {
        ZeroStateFileHash = new(ref reader);
        Name = reader.ReadString(Encoding.ASCII);
        Nodes = reader.ReadSchemas<Hash>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ZeroStateFileHash.GetPayloadSize(false) +
            TLArray.GetSize(Name.Length) +
            ITLSchema.GetPayloadSize(Nodes, false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(ZeroStateFileHash, false);
        writer.Write(Name, Encoding.ASCII);
        writer.WriteSchemas(Nodes, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new CustomOverlayId(ref reader);
}