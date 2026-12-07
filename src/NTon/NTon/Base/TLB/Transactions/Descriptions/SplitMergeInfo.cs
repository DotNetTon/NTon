using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Information about split process.
/// </summary>
[TLBSchema("split_merge_info$_ " +
    "cur_shard_pfx_len:(## 6) " +
    "acc_split_depth:(## 6) " +
    "this_addr:bits256 " +
    "sibling_addr:bits256 " +
    "= SplitMergeInfo"
)]
public record SplitMergeInfo : TLBSchema, IDeserializableTLBSchema<SplitMergeInfo>
{
    [JsonPropertyName("cur_shard_pfx_len")]
    public byte CurShardPfxLen { get; init; }

    [JsonPropertyName("acc_split_depth")]
    public byte AccSplitDepth { get; init; }

    [JsonPropertyName("this_addr")]
    public Hash ThisAddress { get; init; } = Hash.Zero;

    [JsonPropertyName("sibling_addr")]
    public Hash SiblingAddress { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public SplitMergeInfo() { }

    /// <inheritdoc/>
    public SplitMergeInfo(ref CellSlice slice) : base(ref slice)
    {
        CurShardPfxLen = slice.LoadUInt8(6);
        AccSplitDepth = slice.LoadUInt8(6);
        ThisAddress = new(ref slice);
        SiblingAddress = new(ref slice);
    }
    public override int GetPayloadSize() => 524;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(CurShardPfxLen, 6);
        builder.StoreUInt8(AccSplitDepth, 6);
        builder.StoreSchema(ThisAddress);
        builder.StoreSchema(SiblingAddress);
    }
    public static SplitMergeInfo Deserialize(ref CellSlice slice) => new(ref slice);
}