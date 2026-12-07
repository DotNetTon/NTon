using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vm_tupref_nil$_ = VmTupleRef 0")]
[TLBSchema("vm_tupref_single$_ entry:^VmStackValue = VmTupleRef 1")]
[TLBSchema("vm_tupref_any$_ {n:#} ref:^(VmTuple (n + 2)) = VmTupleRef (n + 2)")]
[TLBSchema("vm_tuple_nil$_ = VmTuple 0")]
[TLBSchema("vm_tuple_tcons$_ {n:#} head:(VmTupleRef n) tail:^VmStackValue = VmTuple (n + 1)")]
[TLBSchema("vm_stk_tuple#07 len:(## 16) data:(VmTuple len) = VmStackValue")]
public class VmValueTuple : VmStackValueCollection, IVmStackValue
{
    public const byte OpCode = 0x07;
    public VmValueTuple() { }
    public VmValueTuple(int capacity) : base(capacity) { }
    public VmValueTuple(IEnumerable<IVmStackValue> values) : base(values) { }
    internal VmValueTuple(ref CellSlice slice)
    {
        int length = slice.LoadUInt16();

        if (length > 0)
        {
            if (length > 1)
            {
                for (int i = length - 1; i >= 1; i--)
                {
                    Cell head = slice.LoadRef();

                    Push(slice.LoadRef<IVmStackValue>());
                    slice.EndParse();
                    slice = head.BeginParse();
                }

                Push(slice.Load<IVmStackValue>());
            }
            else
            {
                Push(slice.LoadRef<IVmStackValue>());
            }
        }
    }
    public int GetPayloadSize() => -1;
    public void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt16((ushort)Count);

        if (Count == 0)
            return;

        using IEnumerator<IVmStackValue> enumerator = this.Reverse().GetEnumerator();
        enumerator.MoveNext();

        if (Count > 1)
        {
            int i = 1;
            int end = Count;
            CellBuilder innerBuilder = Cell.BeginCell();
            innerBuilder.StoreSchema(enumerator.Current);

            while (++i < end)
            {
                enumerator.MoveNext();

                Cell innerCell = innerBuilder.EndCell();

                innerBuilder = Cell.BeginCell();
                innerBuilder.StoreRef(innerCell);
                innerBuilder.StoreRefSchema(enumerator.Current);
            }

            builder.StoreRef(innerBuilder.EndCell());
            enumerator.MoveNext();
        }

        builder.StoreRefSchema(enumerator.Current);
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public new VmStackReader BeginParse() => new(this);
    public static VmStackWriter BeginTuple() => new();

    /// <inheritdoc cref="IVmStackValueCollection.CloneReverse"/>
    public new VmValueTuple CloneReverse() => new(this);
}