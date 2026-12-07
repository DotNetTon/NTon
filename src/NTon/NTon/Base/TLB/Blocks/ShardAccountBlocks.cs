using NTon.Base.TLB.Currency;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The collection of all transactions processed in the block along with all updates of the states of the accounts assigned to the shard.
/// </summary>
/// <remarks>
/// Key - <see cref="IAddress.Address"/>
/// </remarks>
[TLBSchema("_ (HashmapAugE 256 AccountBlock CurrencyCollection) = ShardAccountBlocks")]
public class ShardAccountBlocks :
    HashMapAugE<Hash, AccountBlock, CurrencyCollection>,
    IDeserializableTLBSchema<ShardAccountBlocks>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="ShardAccountBlocks"/> class.
    /// </summary>
    public static ShardAccountBlocks Empty { get; } = new();

    /// <inheritdoc/>
    public ShardAccountBlocks() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public ShardAccountBlocks(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public ShardAccountBlocks(ICollection<KeyValuePair<Hash, AccountBlock>> values) : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public ShardAccountBlocks(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static ShardAccountBlocks Deserialize(ref CellSlice slice) => new(ref slice);
}