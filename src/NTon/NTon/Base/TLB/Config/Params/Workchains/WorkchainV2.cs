using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("workchain_v2#a7 " +
    "enabled_since:uint32 " +
    "monitor_min_split:(## 8) " +
    "min_split:(## 8) " +
    "max_split:(## 8) { monitor_min_split <= min_split } { min_split <= max_split } { max_split <= 60 } " +
    "basic:(## 1) " +
    "active:Bool " +
    "accept_msgs:Bool " +
    "flags:(## 13) { flags = 0 } " +
    "zerostate_root_hash:bits256 " +
    "zerostate_file_hash:bits256 " +
    "version:uint32 " +
    "format:(WorkchainFormat basic) " +
    "split_merge_timings:WcSplitMergeTimings " +
    "persistent_state_split_depth:(## 8) { persistent_state_split_depth <= 63 } " +
    "= WorkchainDescr"
)]
public record WorkchainV2 : WorkchainDescription
{
    internal const byte OpCode = 0xA7;

    [JsonPropertyName("split_merge_timings")]
    public required WcSplitMergeTimings SplitMergeTimings { get; init; }

    [JsonPropertyName("persistent_state_split_depth")]
    public byte PersistentStateSplitDepth
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 63, nameof(PersistentStateSplitDepth));

            field = value;
        }
    }

    /// <inheritdoc/>
    public WorkchainV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal WorkchainV2(ref CellSlice slice) : base(ref slice)
    {
        SplitMergeTimings = slice.Load<WcSplitMergeTimings>();
        PersistentStateSplitDepth = slice.LoadUInt8();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreSchema(SplitMergeTimings);
        builder.StoreUInt8(PersistentStateSplitDepth);
    }
}