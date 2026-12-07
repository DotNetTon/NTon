using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blocksDescription ids:(vector tonNode.blockIdExt) incomplete:Bool = tonNode.BlocksDescription")]
public record TonNodeBlocksDescription : TLSchema<TonNodeBlocksDescription>, IDeserializableTLSchema
{
    [JsonPropertyName("ids")]
    public required IReadOnlyList<TonNodeBlockIdExt> Ids { get; init; }

    [JsonPropertyName("incomplete")]
    public bool Incomplete { get; init; }

    /// <inheritdoc/>
    public TonNodeBlocksDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TonNodeBlocksDescription(ref TLReader reader)
    {
        Ids = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();
        Incomplete = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Ids, false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Ids, false);
        writer.Write(Incomplete);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new TonNodeBlocksDescription(ref reader);
}