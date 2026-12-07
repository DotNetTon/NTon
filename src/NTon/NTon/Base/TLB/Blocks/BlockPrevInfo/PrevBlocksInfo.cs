using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("prev_blks_info$_ prev1:^ExtBlkRef prev2:^ExtBlkRef = BlkPrevInfo 1")]
public record PrevBlocksInfo : TLBSchema, IBlockPrevInfo, IDeserializableTLBSchema<PrevBlocksInfo>
{
    [JsonPropertyName("prev1")]
    public required ExtBlockRef Prev1 { get; init; }

    [JsonPropertyName("prev2")]
    public required ExtBlockRef Prev2 { get; init; }

    /// <inheritdoc/>
    public PrevBlocksInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrevBlocksInfo(ref CellSlice slice) : base(ref slice)
    {
        Prev1 = slice.LoadRef<ExtBlockRef>();
        Prev2 = slice.LoadRef<ExtBlockRef>();
    }
    public override int GetPayloadSize() => 0;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreRefSchema(Prev1);
        builder.StoreRefSchema(Prev2);
    }
    public static PrevBlocksInfo Deserialize(ref CellSlice slice) => new(ref slice);
}