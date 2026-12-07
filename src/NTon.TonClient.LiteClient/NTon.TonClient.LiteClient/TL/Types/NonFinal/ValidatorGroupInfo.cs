using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.validatorGroupInfo " +
    "next_block_id:tonNode.blockId " +
    "cc_seqno:int " +
    "prev:(vector tonNode.blockIdExt) " +
    "candidates:(vector liteServer.nonfinal.candidateInfo) " +
    "= liteServer.nonfinal.ValidatorGroupInfo"
)]
public record ValidatorGroupInfo : TLSchema<ValidatorGroupInfo>, IDeserializableTLSchema
{
    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt NextBlockId { get; init; }
    public int CatchainSeqNo { get; init; }
    public required IReadOnlyList<TonNodeBlockIdExt> Prev { get; init; }
    public required IReadOnlyList<CandidateInfo> Candidates { get; init; }

    /// <inheritdoc/>
    public ValidatorGroupInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ValidatorGroupInfo(ref TLReader reader)
    {
        NextBlockId = new(ref reader);
        CatchainSeqNo = reader.ReadInt32();
        Prev = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();
        Candidates = reader.ReadSchemas<CandidateInfo>().AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            NextBlockId.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Prev, false) +
            ITLSchema.GetPayloadSize(Candidates, false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(NextBlockId, false);
        writer.Write(CatchainSeqNo);
        writer.WriteSchemas(Prev, false);
        writer.WriteSchemas(Candidates, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ValidatorGroupInfo(ref reader);
}