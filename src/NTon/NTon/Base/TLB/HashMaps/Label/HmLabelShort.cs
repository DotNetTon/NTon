using NTon.TLB;

namespace NTon.Base.TLB.HashMaps;

[TLBSchema("hml_short$0 {m:#} {n:#} len:(Unary ~n) {n <= m} s:(n * Bit) = HmLabel ~n m")]
public record HmLabelShort : HmLabel
{
    internal const bool OpCode = false;

    private readonly KeySlice _data;

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabelShort"/> class.
    /// </summary>
    /// <param name="data">The hashmap key data.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <inheritdoc cref="HmLabel.Length" path="/exception"/>
    public HmLabelShort(KeySlice data, ref HmKey keyInfo) : base(ref keyInfo)
    {
        _data = data;
        Length = data.BitsAvailable;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HmLabelShort"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The hashmap key slice.</param>
    /// <param name="keyBuilder">The cell builder of the key.</param>
    /// <param name="keyInfo">The hashmap key information.</param>
    /// <inheritdoc cref="CellSlice.LoadInt32" path="/exception"/>
    /// <inheritdoc cref="CellBuilder.StoreSlice(ref CellSlice, bool)" path="/exception"/>
    public HmLabelShort(ref CellSlice slice, ref CellBuilder keyBuilder, ref HmKey keyInfo) : base(ref keyInfo)
    {
        int length = Length = new Unary(ref slice).Count;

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
        builder.StoreBit(OpCode); // hml_short$0
        new Unary(Length).Serialize(ref builder);

        if (Length > 0)
            _data.Serialize(ref builder);
    }

    /// <summary>
    /// Calculates a size in bits of this label type.
    /// </summary>
    /// <param name="length">The length of the data in bits.</param>
    /// <returns>The size in bits of this label type.</returns>
    public static int CalculateSize(int length) =>
        2 + // hml_short$0
        length * 2; // len:(Unary ~n) + s:(n * Bit)
    public static int DeserializeSlim(ref CellSlice slice, ref CellBuilder keyBuilder)
    {
        int length = new Unary(ref slice).Count;
        CellSlice keySlice = slice.Slice(length, load: true);

        keyBuilder.StoreSlice(ref keySlice);

        return length;
    }
}