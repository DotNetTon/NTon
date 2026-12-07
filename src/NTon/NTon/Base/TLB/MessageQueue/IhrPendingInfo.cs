using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("_ (HashmapE 320 IhrPendingSince) = IhrPendingInfo")]
public class IhrPendingInfo : HashMapE<Any, IhrPendingSince>, IDeserializableTLBSchema<IhrPendingInfo>
{
    private const int KeySize = 320;

    /// <inheritdoc/>
    public IhrPendingInfo() : base(KeySize) { }

    /// <inheritdoc/>
    public IhrPendingInfo(int capacity) : base(KeySize, capacity) { }

    /// <inheritdoc/>
    public IhrPendingInfo(ICollection<KeyValuePair<Any, IhrPendingSince>> values) : base(values, KeySize) { }

    /// <inheritdoc/>
    public IhrPendingInfo(ref CellSlice slice) : base(ref slice, KeySize) { }
    public new static IhrPendingInfo Deserialize(ref CellSlice slice) => new(ref slice);
}