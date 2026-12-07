using System.Numerics;
using System.Text;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Stack;

public readonly ref struct VmStackWriter
{
    private readonly List<IVmStackValue> _values;
    public VmStackWriter() => _values = [];
    public VmStackWriter(int capacity) => _values = new(capacity);
    public void StoreStackValue(IVmStackValue value) => _values.Add(value);
    public void StoreCoins(Coins coins) => StoreInteger(coins.Value);
    public void StoreGrams(Grams grams) => StoreCoins(grams);
    public void StoreInteger<T>(T value)
        where T : IBinaryInteger<T>
        => StoreStackValue(IVmStackValueInteger.CreateStackValue(value));
    public void StoreHash(Hash value) => StoreStackValue(new VmValueInt(value));
    public void StoreMaybeHash(Hash? value)
    {
        if (value is not null)
            StoreHash(value);
        else
            StoreStackValue(VmValueTinyInt.MinusOne);
    }

    /// <param name="value">The boolean value.</param>
    /// <seealso href="https://docs.ton.org/v3/documentation/smart-contracts/func/docs/types#absence-of-boolean-type"/>
    public void StoreBool(bool value)
        => StoreStackValue(value ? VmValueTinyInt.MinusOne : VmValueTinyInt.Zero);
    public void StoreString(string value, Encoding encoding)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreString(value, encoding);

        StoreCell(builder.EndCell());
    }
    public void StoreCellSlice(ITLBSchema? schema) => StoreCellSlice(schema?.ToCell());
    public void StoreCellSlice(Cell? cell)
        => StoreStackValue(cell is not null ? new VmValueCellSlice(cell) : VmValueNull.Instance);
    public void StoreCell(ITLBSchema? schema) => StoreCell(schema?.ToCell());
    public void StoreCell(Cell? cell)
        => StoreStackValue(cell is not null ? new VmValueCell(cell) : VmValueNull.Instance);
    public void StoreCellBuilder(ITLBSchema? schema) => StoreCellBuilder(schema?.ToCell());
    public void StoreCellBuilder(Cell? cell)
        => StoreStackValue(cell is not null ? new VmValueCellBuilder(cell) : VmValueNull.Instance);
    public void StoreTuple(IVmStackSchema schema)
    {
        VmStackWriter writer = VmValueTuple.BeginTuple();
        schema.Serialize(ref writer);

        StoreStackValue(writer.EndTuple());
    }
    public VmStack EndStack() => new(_values);
    public VmValueTuple EndTuple() => new(_values);
}