using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter is responsible for minting fees for new currencies.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-6-extra-currency-fee"/>
[TLBSchema("_ mint_new_price:Grams mint_add_price:Grams = ConfigParam 6")]
public record MintPrice : TLBSchema, IConfigParam, IDeserializableTLBSchema<MintPrice>
{
    public static int Key => 6;

    [JsonPropertyName("mint_new_price")]
    public Grams MintNewPrice { get; init; } = Grams.Zero;

    [JsonPropertyName("mint_add_price")]
    public Grams MintAddPrice { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public MintPrice() { }

    /// <inheritdoc/>
    public MintPrice(ref CellSlice slice) : base(ref slice)
    {
        MintNewPrice = new(ref slice);
        MintAddPrice = new(ref slice);
    }
    public override int GetPayloadSize() => MintNewPrice.GetPayloadSize() + MintAddPrice.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(MintNewPrice);
        builder.StoreSchema(MintAddPrice);
    }
    public static MintPrice Deserialize(ref CellSlice slice) => new(ref slice);
}