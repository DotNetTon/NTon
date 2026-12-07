using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.candidateId " +
    "block_id:tonNode.blockIdExt " +
    "creator:int256 " +
    "collated_data_hash:int256 " +
    "= liteServer.nonfinal.CandidateId"
)]
public record CandidateId : TLSchema<CandidateId>, IDeserializableTLSchema
{
    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt BlockId { get; init; }
    public Hash Creator { get; init; } = Hash.Zero;
    public Hash CollatedDataHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public CandidateId() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CandidateId(ref TLReader reader)
    {
        BlockId = new(ref reader);
        Creator = new(ref reader);
        CollatedDataHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            BlockId.GetPayloadSize(false) +
            Creator.GetPayloadSize(false) +
            CollatedDataHash.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(BlockId, false);
        writer.WriteSchema(Creator, false);
        writer.WriteSchema(CollatedDataHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new CandidateId(ref reader);
}