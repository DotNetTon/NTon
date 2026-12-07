using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("consensus_config#d6 " +
    "round_candidates:# { round_candidates >= 1 } " +
    "next_candidate_delay_ms:uint32 " +
    "consensus_timeout_ms:uint32 " +
    "fast_attempts:uint32 " +
    "attempt_duration:uint32 " +
    "catchain_max_deps:uint32 " +
    "max_block_bytes:uint32 " +
    "max_collated_bytes:uint32 " +
    "= ConsensusConfig"
)]
public record ConsensusConfigV1 : ConsensusConfig
{
    internal const byte OpCode = 0xD6;

    /// <inheritdoc/>
    public ConsensusConfigV1() { }

    /// <inheritdoc/>
    internal ConsensusConfigV1(ref CellSlice slice) : base(ref slice)
    {
        RoundCandidates = slice.LoadUInt32();
        NextCandidateDelayMs = slice.LoadUInt32();
        ConsensusTimeoutMs = slice.LoadUInt32();
        FastAttempts = slice.LoadUInt32();
        AttemptDuration = slice.LoadUInt32();
        CatchainMaxDeps = slice.LoadUInt32();
        MaxBlockBytes = slice.LoadUInt32();
        MaxCollatedBytes = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 264;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(RoundCandidates);
        builder.StoreUInt32(NextCandidateDelayMs);
        builder.StoreUInt32(ConsensusTimeoutMs);
        builder.StoreUInt32(FastAttempts);
        builder.StoreUInt32(AttemptDuration);
        builder.StoreUInt32(CatchainMaxDeps);
        builder.StoreUInt32(MaxBlockBytes);
        builder.StoreUInt32(MaxCollatedBytes);
    }
}