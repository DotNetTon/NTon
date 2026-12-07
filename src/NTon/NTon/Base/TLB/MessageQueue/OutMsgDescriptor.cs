using NTon.Base.TLB.Currency;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

/// <summary>
/// Descriptor of the outgoing messages in a block.
/// </summary>
[TLBSchema("_ (HashmapAugE 256 OutMsg CurrencyCollection) = OutMsgDescr")]
public class OutMsgDescriptor : HashMapAugE<Hash, OutMsg, CurrencyCollection>, IDeserializableTLBSchema<OutMsgDescriptor>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="OutMsgDescriptor"/> class.
    /// </summary>
    public static OutMsgDescriptor Empty { get; } = new();

    /// <inheritdoc/>
    public OutMsgDescriptor() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public OutMsgDescriptor(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public OutMsgDescriptor(ICollection<KeyValuePair<Hash, OutMsg>> values) : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public OutMsgDescriptor(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static OutMsgDescriptor Deserialize(ref CellSlice slice) => new(ref slice);
}