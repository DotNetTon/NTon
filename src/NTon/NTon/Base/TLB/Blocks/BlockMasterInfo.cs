using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The master block info.
/// </summary>
[TLBSchema("master_info$_ master:ExtBlkRef = BlkMasterInfo")]
public record BlockMasterInfo : TLBSchema, IDeserializableTLBSchema<BlockMasterInfo>
{
    [JsonPropertyName("master")]
    public required ExtBlockRef Master { get; init; }

    /// <inheritdoc/>
    public BlockMasterInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockMasterInfo(ref CellSlice slice) : base(ref slice) => Master = new(ref slice);
    public override int GetPayloadSize() => Master.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder) => builder.StoreSchema(Master);
    public static BlockMasterInfo Deserialize(ref CellSlice slice) => new(ref slice);
}