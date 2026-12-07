using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("consensus_config_v4#d9 " +
    "flags:(## 6) { flags = 0 } " +
    "use_quic:Bool " +
    "new_catchain_ids:Bool " +
    "round_candidates:(## 8) { round_candidates >= 1 } " +
    "next_candidate_delay_ms:uint32 " +
    "consensus_timeout_ms:uint32 " +
    "fast_attempts:uint32 " +
    "attempt_duration:uint32 " +
    "catchain_max_deps:uint32 " +
    "max_block_bytes:uint32 " +
    "max_collated_bytes:uint32 " +
    "proto_version:uint16 " +
    "catchain_max_blocks_coeff:uint32 " +
    "= ConsensusConfig"
)]
public record ConsensusConfigV4 : ConsensusConfig
{
    internal const byte OpCode = 0xD9;

    /// <inheritdoc cref="ConsensusConfigV3.Flags"/>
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

    [JsonPropertyName("use_quic")]
    public bool UseQuic { get; init; }

    /// <inheritdoc cref="ConsensusConfigV3.NewCatchainIds"/>
    [JsonPropertyName("new_catchain_ids")]
    public bool NewCatchainIds { get; init; }

    /// <inheritdoc cref="ConsensusConfigV3.ProtoVersion"/>
    [JsonPropertyName("proto_version")]
    public ushort ProtoVersion { get; init; }

    /// <summary>
    /// The coefficient limiting the rate of block generation in Catchain.
    /// </summary>
    /// <seealso href="https://github.com/ton-blockchain/ton/blob/master/doc/catchain-dos.md"/>
    [JsonPropertyName("catchain_max_blocks_coeff")]
    public uint CatchainMaxBlocksCoeff { get; init; }

    /// <inheritdoc/>
    public ConsensusConfigV4() { }

    /// <inheritdoc/>
    internal ConsensusConfigV4(ref CellSlice slice) : base(ref slice)
    {
        Flags = slice.LoadUInt8(6);
        UseQuic = slice.LoadBit();
        NewCatchainIds = slice.LoadBit();
        RoundCandidates = slice.LoadUInt8();
        NextCandidateDelayMs = slice.LoadUInt32();
        ConsensusTimeoutMs = slice.LoadUInt32();
        FastAttempts = slice.LoadUInt32();
        AttemptDuration = slice.LoadUInt32();
        CatchainMaxDeps = slice.LoadUInt32();
        MaxBlockBytes = slice.LoadUInt32();
        MaxCollatedBytes = slice.LoadUInt32();
        ProtoVersion = slice.LoadUInt16();
        CatchainMaxBlocksCoeff = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 320;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8(Flags, 6);
        builder.StoreBit(UseQuic);
        builder.StoreBit(NewCatchainIds);
        builder.StoreUInt8((byte)RoundCandidates);
        builder.StoreUInt32(NextCandidateDelayMs);
        builder.StoreUInt32(ConsensusTimeoutMs);
        builder.StoreUInt32(FastAttempts);
        builder.StoreUInt32(AttemptDuration);
        builder.StoreUInt32(CatchainMaxDeps);
        builder.StoreUInt32(MaxBlockBytes);
        builder.StoreUInt32(MaxCollatedBytes);
        builder.StoreUInt16(ProtoVersion);
        builder.StoreUInt32(CatchainMaxBlocksCoeff);
    }
}