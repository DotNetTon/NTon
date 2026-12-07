using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(ConsensusConfigV1), "consensus_config")]
[JsonDerivedType(typeof(ConsensusConfigV2), "consensus_config_new")]
[JsonDerivedType(typeof(ConsensusConfigV3), "consensus_config_v3")]
[JsonDerivedType(typeof(ConsensusConfigV4), "consensus_config_v4")]
public abstract record ConsensusConfig : TLBSchema, IDeserializableTLBSchema<ConsensusConfig>
{
    /// <summary>
    /// The number of candidates to be considered in each round of the consensus protocol.
    /// </summary>
    [JsonPropertyName("round_candidates")]
    public uint RoundCandidates
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(RoundCandidates));

            field = value;
        }
    }

    /// <summary>
    /// The delay in milliseconds before the right to generate a block candidate passes to the next validator.
    /// </summary>
    [JsonPropertyName("next_candidate_delay_ms")]
    public uint NextCandidateDelayMs { get; init; }

    /// <summary>
    /// The timeout for block consensus in milliseconds.
    /// </summary>
    [JsonPropertyName("consensus_timeout_ms")]
    public uint ConsensusTimeoutMs { get; init; }

    /// <summary>
    /// The number of “fast” attempts to reach consensus.
    /// </summary>
    [JsonPropertyName("fast_attempts")]
    public uint FastAttempts { get; init; }

    /// <summary>
    /// The duration of each attempt at agreement, in seconds.
    /// </summary>
    [JsonPropertyName("attempt_duration")]
    public uint AttemptDuration { get; init; }

    /// <summary>
    /// The maximum number of dependencies of a Catchain block.
    /// </summary>
    [JsonPropertyName("catchain_max_deps")]
    public uint CatchainMaxDeps { get; init; }

    /// <summary>
    /// The maximum size of a block in bytes.
    /// </summary>
    [JsonPropertyName("max_block_bytes")]
    public uint MaxBlockBytes { get; init; }

    /// <summary>
    /// The maximum size of serialized block correctness proofs in bytes.
    /// </summary>
    [JsonPropertyName("max_collated_bytes")]
    public uint MaxCollatedBytes { get; init; }

    /// <inheritdoc/>
    internal ConsensusConfig() { }

    /// <inheritdoc/>
    internal ConsensusConfig(ref CellSlice slice) : base(ref slice) { }
    public static ConsensusConfig Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            ConsensusConfigV1.OpCode => new ConsensusConfigV1(ref slice),
            ConsensusConfigV2.OpCode => new ConsensusConfigV2(ref slice),
            ConsensusConfigV3.OpCode => new ConsensusConfigV3(ref slice),
            ConsensusConfigV4.OpCode => new ConsensusConfigV4(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    ConsensusConfigV1.OpCode,
                    ConsensusConfigV2.OpCode,
                    ConsensusConfigV3.OpCode,
                    ConsensusConfigV4.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}