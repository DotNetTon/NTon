using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vm_stk_cell#03 cell:^Cell = VmStackValue")]
public record VmValueCell : TLBSchema, IVmStackValue
{
    internal const byte OpCode = 0x03;
    public Cell Cell { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public VmValueCell() { }

    public VmValueCell(Cell cell) => Cell = cell;

    /// <inheritdoc/>
    internal VmValueCell(ref CellSlice slice) => Cell = slice.LoadRef();
    public override int GetPayloadSize() => 8;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreRef(Cell);
    }
}