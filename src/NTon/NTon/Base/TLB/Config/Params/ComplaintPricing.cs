using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter defines the cost of filing complaints about incorrect operation of validators in the Elector contract.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-13-complaint-cost"/>
[TLBSchema("_ ComplaintPricing = ConfigParam 13")]
[TLBSchema("complaint_prices#1a deposit:Grams bit_price:Grams cell_price:Grams = ComplaintPricing")]
public record ComplaintPricing : TLBSchema, IConfigParam, IDeserializableTLBSchema<ComplaintPricing>
{
    internal const byte OpCode = 0x1A;
    public static int Key => 13;

    [JsonPropertyName("deposit")]
    public Grams Deposit { get; init; } = Grams.Zero;

    [JsonPropertyName("bit_price")]
    public Grams BitPrice { get; init; } = Grams.Zero;

    [JsonPropertyName("cell_price")]
    public Grams CellPrice { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public ComplaintPricing() { }

    /// <inheritdoc/>
    public ComplaintPricing(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        Deposit = new(ref slice);
        BitPrice = new(ref slice);
        CellPrice = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Deposit);
        builder.StoreSchema(BitPrice);
        builder.StoreSchema(CellPrice);
    }
    public static ComplaintPricing Deserialize(ref CellSlice slice) => new(ref slice);
}