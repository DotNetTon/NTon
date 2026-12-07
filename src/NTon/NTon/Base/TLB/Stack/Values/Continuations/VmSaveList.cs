using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt8 = NTon.Base.TLB.Integers.UInt8;

namespace NTon.Base.TLB.Stack;

[TLBSchema("_ cregs:(HashmapE 4 VmStackValue) = VmSaveList")]
public class VmSaveList : HashMapE<TLBUInt8, IVmStackValue>, IDeserializableTLBSchema<VmSaveList>
{
    internal const int KeySize = 4;

    /// <inheritdoc/>
    public VmSaveList() : base(KeySize) { }

    /// <inheritdoc/>
    public VmSaveList(int capacity) : base(KeySize, capacity) { }

    /// <inheritdoc/>
    public VmSaveList(ICollection<KeyValuePair<TLBUInt8, IVmStackValue>> values) : base(values, KeySize) { }

    /// <inheritdoc/>
    public VmSaveList(ref CellSlice slice) : base(ref slice, KeySize) { }
    static VmSaveList IDeserializableTLBSchema<VmSaveList>.Deserialize(ref CellSlice slice) => new(ref slice);
}