using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vm_stk_builder#05 cell:^Cell = VmStackValue")]
public record VmValueCellBuilder : TLBSchema, IVmStackValue
{
    internal const byte OpCode = 0x05;
    public Cell Cell { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public VmValueCellBuilder() { }

    public VmValueCellBuilder(Cell cell) => Cell = cell;

    /// <inheritdoc/>
    internal VmValueCellBuilder(ref CellSlice slice) => Cell = slice.LoadRef();
    public override int GetPayloadSize() => 8;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreRef(Cell);
    }
}