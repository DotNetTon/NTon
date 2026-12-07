using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// A hashmap of library descriptions in this shard.
/// <para>Currently, non-empty only in the masterchain.</para>
/// </summary>
[TLBSchema("_ (HashmapE 256 LibDescr) = ShardLibraries")] // not real schema
public class ShardLibraries :
    HashMapE<Hash, LibDescription>,
    IDeserializableTLBSchema<ShardLibraries>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="ShardLibraries"/> class.
    /// </summary>
    public static ShardLibraries Empty { get; } = new();

    /// <inheritdoc/>
    public ShardLibraries() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public ShardLibraries(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public ShardLibraries(ICollection<KeyValuePair<Hash, LibDescription>> values) : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public ShardLibraries(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static ShardLibraries Deserialize(ref CellSlice slice) => new(ref slice);
}