using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("_ (HashmapAugE 256 CreatorStats uint32) = CreatorStatsCountersExt")] // not real schema
public class CreatorStatsCountersExt :
    HashMapAugE<Hash, CreatorStats, TLBUInt32>,
    IDeserializableTLBSchema<CreatorStatsCountersExt>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="CreatorStatsCountersExt"/> class.
    /// </summary>
    public static CreatorStatsCountersExt Empty { get; } = new();

    /// <inheritdoc/>
    public CreatorStatsCountersExt() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public CreatorStatsCountersExt(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public CreatorStatsCountersExt(ICollection<KeyValuePair<Hash, CreatorStats>> values)
        : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public CreatorStatsCountersExt(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static CreatorStatsCountersExt Deserialize(ref CellSlice slice) => new(ref slice);
}