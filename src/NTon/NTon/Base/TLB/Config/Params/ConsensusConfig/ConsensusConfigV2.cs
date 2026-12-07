using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Base.TLB.Config;

[TLBSchema("consensus_config_new#d7 " +
    "flags:(## 7) { flags = 0 } " +
    "new_catchain_ids:Bool " +
    "round_candidates:(## 8) { round_candidates >= 1 } " +
    "next_candidate_delay_ms:uint32 " +
    "consensus_timeout_ms:uint32 " +
    "fast_attempts:uint32 " +
    "attempt_duration:uint32 " +
    "catchain_max_deps:uint32 " +
    "max_block_bytes:uint32 " +
    "max_collated_bytes:uint32 " +
    "= ConsensusConfig"
)]
public record ConsensusConfigV2 : ConsensusConfig
{
    internal const byte OpCode = 0xD7;

    /// <summary>
    /// A general field that can be used to set various binary parameters.
    /// </summary>
    [JsonPropertyName("flags")]
    public byte Flags
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0, nameof(Flags));

            field = value;
        }
    }

    /// <summary>
    /// Indicating whether to generate new Catchain identifiers.
    /// </summary>
    [JsonPropertyName("new_catchain_ids")]
    public bool NewCatchainIds { get; init; }

    /// <inheritdoc/>
    public ConsensusConfigV2() { }

    /// <inheritdoc/>
    internal ConsensusConfigV2(ref CellSlice slice) : base(ref slice)
    {
        Flags = slice.LoadUInt8(7);
        NewCatchainIds = slice.LoadBit();
        RoundCandidates = slice.LoadUInt8();
        NextCandidateDelayMs = slice.LoadUInt32();
        ConsensusTimeoutMs = slice.LoadUInt32();
        FastAttempts = slice.LoadUInt32();
        AttemptDuration = slice.LoadUInt32();
        CatchainMaxDeps = slice.LoadUInt32();
        MaxBlockBytes = slice.LoadUInt32();
        MaxCollatedBytes = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 272;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8((byte)((Flags << 1) | NewCatchainIds.ToInt()));
        builder.StoreBit(NewCatchainIds);
        builder.StoreUInt8((byte)RoundCandidates);
        builder.StoreUInt32(NextCandidateDelayMs);
        builder.StoreUInt32(ConsensusTimeoutMs);
        builder.StoreUInt32(FastAttempts);
        builder.StoreUInt32(AttemptDuration);
        builder.StoreUInt32(CatchainMaxDeps);
        builder.StoreUInt32(MaxBlockBytes);
        builder.StoreUInt32(MaxCollatedBytes);
    }
}