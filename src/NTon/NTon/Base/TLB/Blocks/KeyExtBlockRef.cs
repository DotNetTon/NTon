using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("_ key:Bool blk_ref:ExtBlkRef = KeyExtBlkRef")]
public record KeyExtBlockRef : TLBSchema, IDeserializableTLBSchema<KeyExtBlockRef>
{
    [JsonPropertyName("key")]
    public bool Key { get; init; }

    [JsonPropertyName("blk_ref")]
    public required ExtBlockRef BlockRef { get; init; }

    /// <inheritdoc/>
    public KeyExtBlockRef() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public KeyExtBlockRef(ref CellSlice slice) : base(ref slice)
    {
        Key = slice.LoadBit();
        BlockRef = new(ref slice);
    }
    public override int GetPayloadSize() => 1 + BlockRef.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(Key);
        builder.StoreSchema(BlockRef);
    }
    public static KeyExtBlockRef Deserialize(ref CellSlice slice) => new(ref slice);
}