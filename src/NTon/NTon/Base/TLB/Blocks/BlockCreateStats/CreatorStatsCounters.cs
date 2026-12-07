using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("_ (HashmapE 256 CreatorStats) = CreatorStatsCounters")] // not real schema
public class CreatorStatsCounters :
    HashMapE<Hash, CreatorStats>,
    IDeserializableTLBSchema<CreatorStatsCounters>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="CreatorStatsCounters"/> class.
    /// </summary>
    public static CreatorStatsCounters Empty { get; } = new();

    /// <inheritdoc/>
    public CreatorStatsCounters() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public CreatorStatsCounters(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public CreatorStatsCounters(ICollection<KeyValuePair<Hash, CreatorStats>> values)
        : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public CreatorStatsCounters(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static CreatorStatsCounters Deserialize(ref CellSlice slice) => new(ref slice);
}