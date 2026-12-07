using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("_ (HashmapAugE 32 KeyExtBlkRef KeyMaxLt) = OldMcBlocksInfo")]
public class OldMcBlocksInfo :
    HashMapAugE<TLBUInt32, KeyExtBlockRef, KeyMaxLt>,
    IDeserializableTLBSchema<OldMcBlocksInfo>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="OldMcBlocksInfo"/> class.
    /// </summary>
    public static OldMcBlocksInfo Empty { get; } = new();

    /// <inheritdoc/>
    public OldMcBlocksInfo() : base(TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public OldMcBlocksInfo(int capacity) : base(TLBUInt32.BitsCount, capacity) { }

    /// <inheritdoc/>
    public OldMcBlocksInfo(ICollection<KeyValuePair<TLBUInt32, KeyExtBlockRef>> values)
        : base(values, TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public OldMcBlocksInfo(ref CellSlice slice) : base(ref slice, TLBUInt32.BitsCount) { }
    public new static OldMcBlocksInfo Deserialize(ref CellSlice slice) => new(ref slice);
}