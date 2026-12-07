using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The state of accounts in the shard.
/// </summary>
[TLBSchema("_ (HashmapAugE 256 ShardAccount DepthBalanceInfo) = ShardAccounts")]
public class ShardAccounts :
    HashMapAugE<Hash, ShardAccount, DepthBalanceInfo>,
    IDeserializableTLBSchema<ShardAccounts>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="ShardAccounts"/> class.
    /// </summary>
    public static ShardAccounts Empty { get; } = new();

    /// <inheritdoc/>
    public ShardAccounts() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public ShardAccounts(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public ShardAccounts(ICollection<KeyValuePair<Hash, ShardAccount>> values)
        : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public ShardAccounts(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static ShardAccounts Deserialize(ref CellSlice slice) => new(ref slice);
}