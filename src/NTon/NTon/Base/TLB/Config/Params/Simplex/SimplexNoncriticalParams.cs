using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt8 = NTon.Base.TLB.Integers.UInt8;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Contains adjustable timing and DoS-protection parameters that can be changed via a config update without altering the block.tlb layout.
/// </summary>
/// <remarks>
/// <list type="bullet">
///     <item>The key is an 8-bit parameter ID.</item>
///     <item>The value is always a raw 32-bit word.</item>
///     <item>Unknown IDs are ignored by the current implementation.</item>
///     <item>Missing IDs use default values.</item>
///     <item>Duration-like parameters store milliseconds directly.</item>
///     <item>
///         Floating-point parameters store float32 bits according to the IEEE-754 standard in a uint32 value.
///         The loader then reinterprets these bits as a floating-point numeric value.
///     </item>
/// </list>
/// </remarks>
public record SimplexNoncriticalParams : TLBSchema, IDeserializableTLBSchema<SimplexNoncriticalParams>
{
    /// <summary>
    /// Target slot or block interval;
    /// used for leader pacing, block production timing, and skip scheduling.
    /// </summary>
    [JsonPropertyName("target_rate")]
    public uint TargetRate { get; init; } = 2_400;

    /// <summary>
    /// Base timeout before skip voting starts for the first missing block in a leader window.
    /// </summary>
    [JsonPropertyName("first_block_timeout")]
    public uint FirstBlockTimeout { get; init; } = 1_000;

    /// <summary>
    /// Multiplier applied to <see cref="FirstBlockTimeout"/> after a window that had skips.
    /// </summary>
    [JsonPropertyName("first_block_timeout_multiplier")]
    public float FirstBlockTimeoutMultiplier { get; init; } = 1.2f;

    /// <summary>
    /// Cap for the adaptive <see cref="FirstBlockTimeout"/> growth.
    /// </summary>
    [JsonPropertyName("first_block_timeout_cap")]
    public uint FirstBlockTimeoutCap { get; init; } = 100_000;

    /// <summary>
    /// Initial timeout for candidate or notarization resolution requests.
    /// </summary>
    [JsonPropertyName("candidate_resolve_timeout")]
    public uint CandidateResolveTimeout { get; init; } = 1_000;

    /// <summary>
    /// Backoff multiplier for candidate resolution retries.
    /// </summary>
    [JsonPropertyName("candidate_resolve_timeout_multiplier")]
    public float CandidateResolveTimeoutMultiplier { get; init; } = 1.2f;

    /// <summary>
    /// Cap for candidate resolution timeout growth.
    /// </summary>
    [JsonPropertyName("candidate_resolve_timeout_cap")]
    public uint CandidateResolveTimeoutCap { get; init; } = 10_000;

    /// <summary>
    /// Cooldown between candidate resolution attempts.
    /// </summary>
    [JsonPropertyName("candidate_resolve_cooldown")]
    public uint CandidateResolveCooldown { get; init; } = 10;

    /// <summary>
    /// No-progress timeout before standstill recovery or rebroadcast logic triggers.
    /// </summary>
    [JsonPropertyName("standstill_timeout")]
    public uint StandstillTimeout { get; init; } = 10_000;

    /// <summary>
    /// Egress rate cap used during standstill rebroadcast.
    /// </summary>
    [JsonPropertyName("standstill_max_egress_bytes_per_s")]
    public uint StandstillMaxEgressBytesRerS { get; init; } = 6_553_600; // 50 << 17

    /// <summary>
    /// Maximum tolerated future leader-window distance for inbound Simplex traffic.
    /// </summary>
    [JsonPropertyName("max_leader_window_desync")]
    public uint MaxLeaderWindowDesync { get; init; } = 250;

    /// <summary>
    /// Temporary ban duration after receiving bad signatures from a peer.
    /// </summary>
    [JsonPropertyName("bad_signature_ban_duration")]
    public uint BadSignatureBanDuration { get; init; } = 5_000;

    /// <summary>
    /// Per-peer rate limit for candidate resolution requests.
    /// </summary>
    [JsonPropertyName("candidate_resolve_rate_limit")]
    public uint CandidateResolveRateLimit { get; init; } = 10;

    /// <summary>
    /// Minimum interval between parent block time and the next locally generated block.
    /// </summary>
    [JsonPropertyName("min_block_interval")]
    public uint MinBlockInterval { get; init; } = 0;

    /// <summary>
    /// How long empty-block fallback is allowed after the last finalized block when collation fails or times out.
    /// </summary>
    [JsonPropertyName("no_empty_blocks_on_error_timeout")]
    public uint NoEmptyBlocksOnErrorTimeout { get; init; } = 15_000;

    private readonly HashMapE<TLBUInt8, TLBUInt32> _params = new(TLBUInt8.BitsCount);

    /// <inheritdoc/>
    public SimplexNoncriticalParams() { }

    /// <inheritdoc/>
    public SimplexNoncriticalParams(ref CellSlice slice) : base(ref slice)
    {
        _params.Deserialize(ref slice);

        if (_params.TryGetValue(0, out TLBUInt32? value))
            TargetRate = value;

        if (_params.TryGetValue(1, out value))
            FirstBlockTimeout = value;

        if (_params.TryGetValue(2, out value))
            FirstBlockTimeoutMultiplier = BitConverter.UInt32BitsToSingle(value.Value);

        if (_params.TryGetValue(3, out value))
            FirstBlockTimeoutCap = value;

        if (_params.TryGetValue(4, out value))
            CandidateResolveTimeout = value;

        if (_params.TryGetValue(5, out value))
            CandidateResolveTimeoutMultiplier = BitConverter.UInt32BitsToSingle(value.Value);

        if (_params.TryGetValue(6, out value))
            CandidateResolveTimeoutCap = value;

        if (_params.TryGetValue(7, out value))
            CandidateResolveCooldown = value;

        if (_params.TryGetValue(8, out value))
            StandstillTimeout = value;

        if (_params.TryGetValue(9, out value))
            StandstillMaxEgressBytesRerS = value;

        if (_params.TryGetValue(10, out value))
            MaxLeaderWindowDesync = value;

        if (_params.TryGetValue(11, out value))
            BadSignatureBanDuration = value;

        if (_params.TryGetValue(12, out value))
            CandidateResolveRateLimit = value;

        if (_params.TryGetValue(13, out value))
            MinBlockInterval = value;

        if (_params.TryGetValue(14, out value))
            NoEmptyBlocksOnErrorTimeout = value;
    }
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(_params);
    public static SimplexNoncriticalParams Deserialize(ref CellSlice slice) => new(ref slice);
}