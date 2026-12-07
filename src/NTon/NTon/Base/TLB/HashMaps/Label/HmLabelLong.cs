using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hml_long$10 {m:#} n:(#<= m) s:(n * Bit) = HmLabel ~n m")]
public record HmLabelLong : HmLabel
{
    internal const byte OpCode = 0b10;

    private readonly KeySlice _data;

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabelLong"/> class.
    /// </summary>
    /// <param name="data">The hashmap key data.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <inheritdoc cref="HmLabel.Length" path="/exception"/>
    public HmLabelLong(KeySlice data, ref HmKey keyInfo) : base(ref keyInfo)
    {
        _data = data;
        Length = data.BitsAvailable;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabelLong"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The hashmap key slice.</param>
    /// <param name="keyBuilder">The cell builder of the key.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <inheritdoc cref="CellSlice.LoadInt32" path="/exception"/>
    /// <inheritdoc cref="CellBuilder.StoreSlice(ref CellSlice, bool)" path="/exception"/>
    public HmLabelLong(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo) : base(ref keyInfo)
    {
        int length = Length = (int)slice.LoadUInt32(BitsCount);

        if (length > 0)
        {
            _data = new(ref slice, length);
            _data.Serialize(ref keyBuilder);
        }
        else
        {
            _data = KeySlice.Empty;
        }
    }
    public override int GetPayloadSize() => -1;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // hml_long$10
        builder.StoreInt32(Length, BitsCount);

        if (Length > 0)
            _data.Serialize(ref builder);
    }

    /// <summary>
    /// Calculates a size in bits of this label type.
    /// </summary>
    /// <param name="length">The length of the data in bits.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <returns>The size in bits of this label type.</returns>
    public static int CalculateSize(int length, ref HmKey keyInfo) =>
        2 + // hml_long$10
        keyInfo.BitsCount + // n:(#<= m)
        length; // s:(n * Bit)
    public static int DeserializeSlim(ref CellSlice slice, ref CellBuilder keyBuilder, int bitsCount)
    {
        int length = (int)slice.LoadUInt32(bitsCount);
        CellSlice keySlice = slice.Slice(length, load: true);

        keyBuilder.StoreSlice(ref keySlice);

        return length;
    }
}