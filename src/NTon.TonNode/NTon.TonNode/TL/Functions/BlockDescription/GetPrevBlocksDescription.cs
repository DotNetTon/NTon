using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getPrevBlocksDescription " +
    "next_block:tonNode.blockIdExt " +
    "limit:int " +
    "cutoff_seqno:int " +
    "= tonNode.BlocksDescription"
)]
public record GetPrevBlocksDescription :
    TLSchema<GetPrevBlocksDescription>,
    ITonNodeTLSchema,
    IDeserializableTLSchema
{
    [JsonPropertyName("next_block")]
    public required TonNodeBlockIdExt NextBlock { get; init; }

    [JsonPropertyName("limit")]
    public int Limit { get; init; }

    [JsonPropertyName("cutoff_seqno")]
    public int CutoffSeqno { get; init; }

    /// <inheritdoc/>
    public GetPrevBlocksDescription() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetPrevBlocksDescription(ref TLReader reader)
    {
        NextBlock = new(ref reader);
        Limit = reader.ReadInt32();
        CutoffSeqno = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + NextBlock.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(NextBlock, false);
        writer.Write(Limit);
        writer.Write(CutoffSeqno);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new GetPrevBlocksDescription(ref reader);
}