using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("_#cc " +
    "utime_since:uint32 " +
    "bit_price_ps:uint64 " +
    "cell_price_ps:uint64 " +
    "mc_bit_price_ps:uint64 " +
    "mc_cell_price_ps:uint64 " +
    "= StoragePrices"
)]
public record StoragePrices : TLBSchema, IDeserializableTLBSchema<StoragePrices>
{
    internal const byte OpCode = 0xCC;

    /// <summary>
    /// The initial Unix timestamp from which the specified prices apply.
    /// </summary>
    [JsonPropertyName("utime_since")]
    public uint UTimeSince { get; init; }

    /// <summary>
    /// The storage price for one bit of information in the main workchains of the TON Blockchain for 65536 seconds.
    /// </summary>
    [JsonPropertyName("bit_price_ps")]
    public ulong BitPricePs { get; init; }

    /// <summary>
    /// The storage price for one cell of information in the main workchains of the TON Blockchain for 65536 seconds.
    /// </summary>
    [JsonPropertyName("cell_price_ps")]
    public ulong CellPricePs { get; init; }

    /// <summary>
    /// The storage price per bit in the TON masterchain for 65536 seconds.
    /// </summary>
    [JsonPropertyName("mc_bit_price_ps")]
    public ulong McBitPricePs { get; init; }

    /// <summary>
    /// The storage price per cell in the TON masterchain for 65536 seconds.
    /// </summary>
    [JsonPropertyName("mc_cell_price_ps")]
    public ulong McCellPricePs { get; init; }

    /// <inheritdoc/>
    public StoragePrices() { }

    /// <inheritdoc/>
    public StoragePrices(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        UTimeSince = slice.LoadUInt32();
        BitPricePs = slice.LoadUInt64();
        CellPricePs = slice.LoadUInt64();
        McBitPricePs = slice.LoadUInt64();
        McCellPricePs = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 296;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(UTimeSince);
        builder.StoreUInt64(BitPricePs);
        builder.StoreUInt64(CellPricePs);
        builder.StoreUInt64(McBitPricePs);
        builder.StoreUInt64(McCellPricePs);
    }
    public static StoragePrices Deserialize(ref CellSlice slice) => new(ref slice);
}