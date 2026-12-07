using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getNextBlocksDescription prev_block:tonNode.blockIdExt limit:int = tonNode.BlocksDescription")]
public record GetNextBlocksDescription :
    TLSchema<GetNextBlocksDescription>,
    ITonNodeTLSchema,
    IDeserializableTLSchema
{
    [JsonPropertyName("prev_block")]
    public required TonNodeBlockIdExt PrevBlock { get; init; }

    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    /// <inheritdoc/>
    public GetNextBlocksDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetNextBlocksDescription(ref TLReader reader)
    {
        PrevBlock = new(ref reader);
        Limit = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + PrevBlock.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(PrevBlock, false);
        writer.Write(Limit);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new GetNextBlocksDescription(ref reader);
}