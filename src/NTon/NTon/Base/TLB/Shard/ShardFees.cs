using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The total fees collected from all shards.
/// </summary>
[TLBSchema("_ (HashmapAugE 96 ShardFeeCreated ShardFeeCreated) = ShardFees")]
public class ShardFees :
    HashMapAugE<ShardIdentFull, ShardFeeCreated, ShardFeeCreated>,
    IDeserializableTLBSchema<ShardFees>
{
    private const int KeySize = 96;

    /// <summary>
    /// Represents an empty instance of the <see cref="ShardFees"/> class.
    /// </summary>
    public static ShardFees Empty { get; } = new();

    /// <inheritdoc/>
    public ShardFees() : base(KeySize) { }

    /// <inheritdoc/>
    public ShardFees(int capacity) : base(KeySize, capacity) { }

    /// <inheritdoc/>
    public ShardFees(ICollection<KeyValuePair<ShardIdentFull, ShardFeeCreated>> values)
        : base(values, KeySize) { }

    /// <inheritdoc/>
    public ShardFees(ref CellSlice slice) : base(ref slice, KeySize) { }
    public new static ShardFees Deserialize(ref CellSlice slice) => new(ref slice);
}