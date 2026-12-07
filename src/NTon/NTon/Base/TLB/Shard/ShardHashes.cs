using NTon.Base.TLB.BinaryTree;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBInt32 = NTon.Base.TLB.Integers.Int32;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The hashes of the latest blocks of the corresponding shardchains.
/// </summary>
/// <remarks>The key of the dictionary is workchain ID.</remarks>
[TLBSchema("_ (HashmapE 32 ^(BinTree ShardDescr)) = ShardHashes")]
public class ShardHashes : HashMapE<TLBInt32, Ref<BinTree<ShardDescription>>>, IDeserializableTLBSchema<ShardHashes>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="ShardHashes"/> class.
    /// </summary>
    public static ShardHashes Empty { get; } = new();

    /// <inheritdoc/>
    public ShardHashes() : base(TLBInt32.BitsCount) { }

    /// <inheritdoc/>
    public ShardHashes(int capacity) : base(TLBInt32.BitsCount, capacity) { }

    /// <inheritdoc/>
    public ShardHashes(ICollection<KeyValuePair<TLBInt32, Ref<BinTree<ShardDescription>>>> values)
        : base(values, TLBInt32.BitsCount) { }

    /// <inheritdoc/>
    public ShardHashes(ref CellSlice slice) : base(ref slice, TLBInt32.BitsCount) { }
    public new static ShardHashes Deserialize(ref CellSlice slice) => new(ref slice);
}