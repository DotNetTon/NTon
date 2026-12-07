using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Stack;

/// <summary>
/// Represents the TON Virtual Machine (TVM) stack.
/// </summary>
[TLBSchema("vm_stack#_ depth:(## 24) stack:(VmStackList depth) = VmStack")]
[TLBSchema("vm_stk_nil#_ = VmStackList 0")]
[TLBSchema("vm_stk_cons#_ {n:#} rest:^(VmStackList n) tos:VmStackValue = VmStackList (n + 1)")]
public class VmStack : VmStackValueCollection, IDeserializableTLBSchema<VmStack>
{
    private const int DepthBitsCount = 24;

    /// <inheritdoc/>
    public VmStack() { }

    /// <inheritdoc/>
    public VmStack(int capacity) : base(capacity) { }

    /// <inheritdoc/>
    public VmStack(IEnumerable<IVmStackValue> values) : base(values) { }

    /// <inheritdoc cref="VmStackValueCollection(IEnumerable{IVmStackValue})"/>
    public VmStack(params IVmStackValue[] values) : base(values) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="VmStack"/> that contains elements readed from a <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <exception cref="CellSliceException"/>
    public VmStack(ref CellSlice slice)
    {
        uint length = slice.LoadUInt32(DepthBitsCount);

        while (length-- > 0)
        {
            Cell nextCell = slice.LoadRef();
            Push(slice.Load<IVmStackValue>());

            slice.EndParse();
            slice = nextCell.BeginParse();
        }

        slice.EndParse();
    }
    public int GetPayloadSize() => -1;
    public void Serialize(ref CellBuilder builder)
    {
        builder.StoreInt32(Count, DepthBitsCount);

        if (Count == 0)
            return;

        CellBuilder next = Cell.BeginCell();
        int i = 0;

        foreach (IVmStackValue value in this.Reverse())
        {
            if (++i != Count)
            {
                Cell nextCell = next.EndCell();

                next = Cell.BeginCell();
                next.StoreRef(nextCell);
                next.StoreSchema(value);
            }
            else
            {
                builder.StoreRef(next.EndCell());
                builder.StoreSchema(value);
            }
        }
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();

    /// <inheritdoc cref="IVmStackValueCollection.CloneReverse"/>
    public new VmStack CloneReverse() => new(this);
    public static VmStack Deserialize(ref CellSlice slice) => new(ref slice);
    public static VmStackWriter BeginStack() => new();
}