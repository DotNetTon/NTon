using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("block_limits_v2#5e " +
    "bytes:ParamLimits " +
    "gas:ParamLimits " +
    "lt_delta:ParamLimits " +
    "collated_data:ParamLimits " +
    "imported_msg_queue:ImportedMsgQueueLimits " +
    "= BlockLimits"
)]
public record BlockLimitsV2 : BlockLimits
{
    internal const byte OpCode = 0x5E;

    [JsonPropertyName("collated_data")]
    public required ParamLimits CollatedData { get; init; }

    [JsonPropertyName("imported_msg_queue")]
    public required ImportedMsgQueueLimits ImportedMsgQueue { get; init; }

    /// <inheritdoc/>
    public BlockLimitsV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal BlockLimitsV2(ref CellSlice slice) : base(ref slice)
    {
        CollatedData = new(ref slice);
        ImportedMsgQueue = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreSchema(CollatedData);
        builder.StoreSchema(ImportedMsgQueue);
    }
}