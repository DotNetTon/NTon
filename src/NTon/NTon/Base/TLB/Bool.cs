using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB;

/// <summary>
/// Represents a TL-B boolean that stored a bool value or bit.
/// </summary>
[TLBSchema("bool_false$0 = Bool")]
[TLBSchema("bool_true$1 = Bool")]
[TLBSchema("bool_false$0 = BoolFalse")]
[TLBSchema("bool_true$1 = BoolTrue")]
[TLBSchema("bit$_ (## 1) = Bit")]
public readonly struct Bool : IDeserializableTLBSchema<Bool>
{
    /// <summary>
    /// The value of this schema.
    /// </summary>
    public bool Value { get; }

    /// <summary>
    /// Initializes a new instance of the TL-B boolean from a value.
    /// </summary>
    public Bool(bool value) => Value = value;

    /// <summary>
    /// Initializes a new instance of the TL-B boolean from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <inheritdoc cref="CellSlice.LoadBit" path="/exception"/>
    public Bool(ref CellSlice slice) => Value = slice.LoadBit();
    public int GetPayloadSize() => 1;
    public void Serialize(ref CellBuilder builder) => builder.StoreBit(Value);
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public static Bool Deserialize(ref CellSlice slice) => new(ref slice);
}