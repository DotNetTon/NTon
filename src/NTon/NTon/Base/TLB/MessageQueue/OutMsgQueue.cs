using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt64 = NTon.Base.TLB.Integers.UInt64;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("_ (HashmapAugE 352 EnqueuedMsg uint64) = OutMsgQueue")]
public class OutMsgQueue : HashMapAugE<OutMsgQueueKey, EnqueuedMessage, TLBUInt64>, IDeserializableTLBSchema<OutMsgQueue>
{
    private const int KeySize = 352;

    /// <summary>
    /// Represents an empty instance of the <see cref="OutMsgQueue"/> class.
    /// </summary>
    public static OutMsgQueue Empty { get; } = new();

    /// <inheritdoc/>
    public OutMsgQueue() : base(KeySize) { }

    /// <inheritdoc/>
    public OutMsgQueue(int capacity) : base(KeySize, capacity) { }

    /// <inheritdoc/>
    public OutMsgQueue(ICollection<KeyValuePair<OutMsgQueueKey, EnqueuedMessage>> values) : base(values, KeySize) { }

    /// <inheritdoc/>
    public OutMsgQueue(ref CellSlice slice) : base(ref slice, KeySize) { }
    public new static OutMsgQueue Deserialize(ref CellSlice slice) => new(ref slice);
}