using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("simplex_config#21 " +
    "flags:(## 7) " +
    "use_quic:Bool " +
    "target_rate_ms:uint32 " +
    "slots_per_leader_window:(## 32) { slots_per_leader_window >= 1 } " +
    "first_block_timeout_ms:uint32 " +
    "max_leader_window_desync:uint32 " +
    "= NewConsensusConfig"
)]
public record SimplexConfigV1 : TLBSchema, ISimplexConfig
{
    internal const byte OpCode = 0x21;

    [JsonPropertyName("flags")]
    public byte Flags { get; init; }

    [JsonPropertyName("use_quic")]
    public bool UseQuic { get; init; }

    /// <summary>
    /// Target slot or block interval; used for leader pacing, block production timing, and skip scheduling.
    /// </summary>
    [JsonPropertyName("target_rate_ms")]
    public uint TargetRateMs { get; init; }

    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("slots_per_leader_window")]
    public uint SlotsPerLeaderWindow
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(SlotsPerLeaderWindow));

            field = value;
        }
    }

    /// <summary>
    /// Base timeout before skip voting starts for the first missing block in a leader window.
    /// </summary>
    [JsonPropertyName("first_block_timeout_ms")]
    public uint FirstBlockTimeoutMs { get; init; }

    /// <summary>
    /// Maximum tolerated future leader-window distance for inbound Simplex traffic.
    /// </summary>
    [JsonPropertyName("max_leader_window_desync")]
    public uint MaxLeaderWindowDesync { get; init; }

    /// <inheritdoc/>
    public SimplexConfigV1() { }

    /// <inheritdoc/>
    internal SimplexConfigV1(ref CellSlice slice) : base(ref slice)
    {
        Flags = slice.LoadUInt8(7);
        UseQuic = slice.LoadBit();
        TargetRateMs = slice.LoadUInt32();
        SlotsPerLeaderWindow = slice.LoadUInt32();
        FirstBlockTimeoutMs = slice.LoadUInt32();
        MaxLeaderWindowDesync = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 144;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8(Flags, 7);
        builder.StoreBit(UseQuic);
        builder.StoreUInt32(TargetRateMs);
        builder.StoreUInt32(SlotsPerLeaderWindow);
        builder.StoreUInt32(FirstBlockTimeoutMs);
        builder.StoreUInt32(MaxLeaderWindowDesync);
    }
}