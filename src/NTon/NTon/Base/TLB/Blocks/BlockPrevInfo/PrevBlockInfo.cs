using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("prev_blk_info$_ prev:ExtBlkRef = BlkPrevInfo 0")]
public record PrevBlockInfo : TLBSchema, IBlockPrevInfo, IDeserializableTLBSchema<PrevBlockInfo>
{
    [JsonPropertyName("prev")]
    public required ExtBlockRef Prev { get; init; }

    /// <inheritdoc/>
    public PrevBlockInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrevBlockInfo(ref CellSlice slice) : base(ref slice) => Prev = new(ref slice);
    public override int GetPayloadSize() => Prev.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Prev);
    public static PrevBlockInfo Deserialize(ref CellSlice slice) => new(ref slice);
}