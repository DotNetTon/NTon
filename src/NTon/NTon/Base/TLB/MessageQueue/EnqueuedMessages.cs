using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt64 = NTon.Base.TLB.Integers.UInt64;

namespace NTon.Base.TLB.MessageQueue;

/// <summary>
/// key - created_lt
/// </summary>
[TLBSchema("_ (Hashmap 64 EnqueuedMsg) = EnqueuedMessages")] // not real schema
public class EnqueuedMessages : HashMap<TLBUInt64, EnqueuedMessage>, IDeserializableTLBSchema<EnqueuedMessages>
{
    /// <inheritdoc/>
    public EnqueuedMessages() : base(TLBUInt64.BitsCount) { }

    /// <inheritdoc/>
    public EnqueuedMessages(int capacity) : base(TLBUInt64.BitsCount, capacity) { }

    /// <inheritdoc/>
    public EnqueuedMessages(ICollection<KeyValuePair<TLBUInt64, EnqueuedMessage>> values)
        : base(values, TLBUInt64.BitsCount) { }

    /// <inheritdoc/>
    public EnqueuedMessages(ref CellSlice slice) : base(ref slice, TLBUInt64.BitsCount) { }
    public new static EnqueuedMessages Deserialize(ref CellSlice slice) => new(ref slice);
}