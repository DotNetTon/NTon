using NTon.TLB;

namespace NTon.Wallets.HighloadV3.TLB;

[TLBSchema("_ shift:uint13 bit_number:(## 10) { bit_number >= 0 } { bit_number < 1023 } = QueryId")]
public record QueryId : TLBSchema, IDeserializableTLBSchema<QueryId>
{
    public ushort Shift { get; init; }
    public ushort BitNumber
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(BitNumber));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(value, 1023, nameof(BitNumber));

            field = value;
        }
    }

    /// <inheritdoc/>
    public QueryId() { }

    /// <inheritdoc/>
    public QueryId(ref CellSlice slice) : base(ref slice)
    {
        Shift = slice.LoadUInt16(13);
        BitNumber = slice.LoadUInt16(10);
    }
    public override int GetPayloadSize() => 23;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(Shift, 13);
        builder.StoreUInt16(BitNumber, 10);
    }
    public static QueryId Deserialize(ref CellSlice slice) => new(ref slice);
}