using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

/// <summary>
/// Descriptor of the incoming messages in a block.
/// </summary>
[TLBSchema("_ (HashmapAugE 256 InMsg ImportFees) = InMsgDescr")]
public class InMsgDescriptor : HashMapAugE<Hash, InMsg, ImportFees>, IDeserializableTLBSchema<InMsgDescriptor>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="InMsgDescriptor"/> class.
    /// </summary>
    public static InMsgDescriptor Empty { get; } = new();

    /// <inheritdoc/>
    public InMsgDescriptor() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public InMsgDescriptor(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public InMsgDescriptor(ICollection<KeyValuePair<Hash, InMsg>> values) : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public InMsgDescriptor(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public new static InMsgDescriptor Deserialize(ref CellSlice slice) => new(ref slice);
}