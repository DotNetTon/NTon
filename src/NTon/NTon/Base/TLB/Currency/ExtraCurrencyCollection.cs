using NTon.Base.TLB.HashMaps;
using NTon.Base.TLB.VarInteger;
using NTon.TLB;
using NTon.TLB.Cells;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Currency;

/// <summary>
/// Represents a dictionary with additional currencies.
/// </summary>
[TLBSchema("extra_currencies$_ dict:(HashmapE 32 (VarUInteger 32)) = ExtraCurrencyCollection")]
public class ExtraCurrencyCollection :
    HashMapE<TLBUInt32, VarUInt32>,
    IDeserializableTLBSchema<ExtraCurrencyCollection>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="ExtraCurrencyCollection"/> class.
    /// </summary>
    public static ExtraCurrencyCollection Empty { get; } = new();

    /// <inheritdoc/>
    public ExtraCurrencyCollection() : base(TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public ExtraCurrencyCollection(int capacity) : base(TLBUInt32.BitsCount, capacity) { }

    /// <inheritdoc/>
    public ExtraCurrencyCollection(ICollection<KeyValuePair<TLBUInt32, VarUInt32>> values)
        : base(values, TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public ExtraCurrencyCollection(ref CellSlice slice) : base(ref slice, TLBUInt32.BitsCount) { }
    public new static ExtraCurrencyCollection Deserialize(ref CellSlice slice)
    {
        if (slice.LoadBit())
        {
            Cell cell = slice.LoadRef();

            if (!cell.IsExotic)
            {
                ExtraCurrencyCollection hashMap = new();
                CellSlice innerSlice = cell.BeginParse(slice.Context);

                hashMap.DeserializeRoot(ref innerSlice);
                innerSlice.EndParse();

                return hashMap;
            }
        }

        return Empty;
    }
}