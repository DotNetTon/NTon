using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// <para>msg_fwd_fees = (lump_price + ceil((bit_price * msg.bits + cell_price * msg.cells)/2^16)) nanograms</para>
/// <para>ihr_fwd_fees = ceil((msg_fwd_fees * ihr_price_factor)/2^16) nanograms</para>
/// <para>bits in the root cell of a message are not included in msg.bits (lump_price pays for them)</para>
/// </summary>
[TLBSchema("msg_forward_prices#ea " +
    "lump_price:uint64 " +
    "bit_price:uint64 " +
    "cell_price:uint64 " +
    "ihr_price_factor:uint32 " +
    "first_frac:uint16 " +
    "next_frac:uint16 " +
    "= MsgForwardPrices"
)]
public record MsgForwardPrices : TLBSchema, IDeserializableTLBSchema<MsgForwardPrices>
{
    internal const byte OpCode = 0xEA;

    /// <summary>
    /// The base price for forwarding a message, regardless of its size or complexity.
    /// </summary>
    [JsonPropertyName("lump_price")]
    public ulong LumpPrice { get; init; }

    /// <summary>
    /// The cost per bit of message forwarding.
    /// </summary>
    [JsonPropertyName("bit_price")]
    public ulong BitPrice { get; init; }

    /// <summary>
    /// The cost of forwarding a message per cell.
    /// A cell is the basic unit of data storage on the TON Blockchain.
    /// </summary>
    [JsonPropertyName("cell_price")]
    public ulong CellPrice { get; init; }

    /// <summary>
    /// This is a factor used to calculate the cost of immediate hypercube routing (IHR).
    /// </summary>
    [JsonPropertyName("ihr_price_factor")]
    public uint IhrPriceFactor { get; init; }

    /// <summary>
    /// The fraction of the remaining amount that will be used for the first transition along the message route.
    /// </summary>
    [JsonPropertyName("first_frac")]
    public ushort FirstFrac { get; init; }

    /// <summary>
    /// The fraction of the remaining amount that will be used for subsequent transitions along the message route.
    /// </summary>
    [JsonPropertyName("next_frac")]
    public ushort NextFrac { get; init; }

    /// <inheritdoc/>
    public MsgForwardPrices() { }

    /// <inheritdoc/>
    internal MsgForwardPrices(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        LumpPrice = slice.LoadUInt64();
        BitPrice = slice.LoadUInt64();
        CellPrice = slice.LoadUInt64();
        IhrPriceFactor = slice.LoadUInt32();
        FirstFrac = slice.LoadUInt16();
        NextFrac = slice.LoadUInt16();
    }
    public override int GetPayloadSize() => 264;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt64(LumpPrice);
        builder.StoreUInt64(BitPrice);
        builder.StoreUInt64(CellPrice);
        builder.StoreUInt32(IhrPriceFactor);
        builder.StoreUInt16(FirstFrac);
        builder.StoreUInt16(NextFrac);
    }
    public static MsgForwardPrices Deserialize(ref CellSlice slice) => new(ref slice);
}