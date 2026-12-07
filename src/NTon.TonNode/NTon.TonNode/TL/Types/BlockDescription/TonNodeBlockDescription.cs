using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blockDescription id:tonNode.blockIdExt = tonNode.BlockDescription")]
public record TonNodeBlockDescription : TLSchema<TonNodeBlockDescription>, IBlockDescription
{
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    /// <inheritdoc/>
    public TonNodeBlockDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TonNodeBlockDescription(ref TLReader reader) => Id = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new TonNodeBlockDescription(ref reader);
}