using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("_ (HashmapAugE 256 AccountDispatchQueue DispatchQueueAugData) = DispatchQueue")]
public class DispatchQueue :
    HashMapAugE<Hash, AccountDispatchQueue, DispatchQueueData>,
    IDeserializableTLBSchema<DispatchQueue>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="DispatchQueue"/> class.
    /// </summary>
    public static DispatchQueue Empty { get; } = new();

    /// <inheritdoc/>
    public DispatchQueue() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public DispatchQueue(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public DispatchQueue(ICollection<KeyValuePair<Hash, AccountDispatchQueue>> values)
        : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public DispatchQueue(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static DispatchQueue Deserialize(ref CellSlice slice) => new(ref slice);
}