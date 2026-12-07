using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vm_stk_slice#04 _:VmCellSlice = VmStackValue")]
[TLBSchema("_ " +
    "cell:^Cell " +
    "st_bits:(## 10) " +
    "end_bits:(## 10) { st_bits <= end_bits } " +
    "st_ref:(#<= 4) " +
    "end_ref:(#<= 4) { st_ref <= end_ref } " +
    "= VmCellSlice"
)]
public record VmValueCellSlice : TLBSchema, IVmStackValue
{
    internal const byte OpCode = 0x04;
    public Cell Cell { get; }
    public int StartBits { get; init; }
    public int EndBits { get; init; }
    public int StartRef { get; init; }
    public int EndRef { get; init; }
    public int BitsLength => EndBits - StartBits;
    public int RefsLength => EndRef - StartRef;
    public VmValueCellSlice(Cell cell)
    {
        Cell = cell;
        StartBits = 0;
        EndBits = cell.BitsCount;
        StartRef = 0;
        EndRef = cell.Refs.Count;
    }

    /// <inheritdoc/>
    internal VmValueCellSlice(ref CellSlice slice)
    {
        Cell = slice.LoadRef();
        StartBits = slice.LoadUInt16(10);
        EndBits = slice.LoadUInt16(10);
        StartRef = slice.LoadUInt8(3);
        EndRef = slice.LoadUInt8(3);
    }
    public override int GetPayloadSize() => 34;

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    /// <inheritdoc cref="CellSlice(ReadOnlySpan{byte}, ReadOnlySpan{Cell}, int?)" path="/exception"/>
    /// <inheritdoc cref="CellSlice.SkipBits(int)" path="/exception"/>
    public CellSlice GetSlice()
    {
        CellSlice slice = new(Cell.Payload.Span, Cell.Refs.Span.Slice(StartRef, RefsLength), EndBits);

        if (StartBits > 0)
            slice.SkipBits(StartBits);

        return slice;
    }
    public T LoadSchema<T>()
        where T : IDeserializableTLBSchema<T>
    {
        CellSlice slice = GetSlice();
        T instance = slice.Load<T>();

        slice.EndParse();

        return instance;
    }
    public Cell GetSliceAsCell() => GetSlice().LoadAsCell();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt16((ushort)StartBits, 10);
        builder.StoreUInt16((ushort)EndBits, 10);
        builder.StoreUInt8((byte)StartRef, 3);
        builder.StoreUInt8((byte)EndRef, 3);
        builder.StoreRef(Cell);
    }
}