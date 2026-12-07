using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hml_same$11 {m:#} v:Bit n:(#<= m) = HmLabel ~n m")]
public record HmLabelSame : HmLabel
{
    internal const byte OpCode = 0b11;

    /// <summary>
    /// Value to fill.
    /// </summary>
    public bool Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabelSame"/> class.
    /// </summary>
    /// <param name="value">The bit value to fill</param>
    /// <param name="length">The length of the data in bits.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <inheritdoc cref="HmLabel.Length" path="/exception"/>
    public HmLabelSame(bool value, int length, ref HmKey keyInfo) : base(ref keyInfo)
    {
        Value = value;
        Length = length;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabelSame"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <param name="keyBuilder">The cell builder of the key.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <inheritdoc cref="CellSlice.LoadInt32" path="/exception"/>
    /// <inheritdoc cref="CellBuilder.StoreBits(bool, int)" path="/exception"/>
    public HmLabelSame(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo) : base(ref keyInfo)
    {
        Value = slice.LoadBit();
        Length = (int)slice.LoadUInt32(BitsCount);

        keyBuilder.StoreBits(Value, Length);
    }
    public override int GetPayloadSize() => -1;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // hml_same$11
        builder.StoreBit(Value);
        builder.StoreInt32(Length, BitsCount);
    }

    /// <summary>
    /// Calculates a size in bits of this label type.
    /// </summary>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <returns>The size in bits of this label type.</returns>
    public static int CalculateSize(ref HmKey keyInfo) =>
        3 + // hml_same$11 + v:Bit
        keyInfo.BitsCount; // n:(#<= m)
    public static int DeserializeSlim(ref CellSlice slice, ref CellBuilder keyBuilder, int bitsCount)
    {
        bool value = slice.LoadBit();
        int length = (int)slice.LoadUInt32(bitsCount);

        keyBuilder.StoreBits(value, length);

        return length;
    }
}