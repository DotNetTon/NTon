using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Currency;

/// <seealso href="https://docs.ton.org/develop/data-formats/msg-tlb#currencycollection"/>
[TLBSchema("currencies$_ " +
    "grams:Grams " +
    "other:ExtraCurrencyCollection " +
    "= CurrencyCollection"
)]
public record CurrencyCollection : TLBSchema, IDeserializableTLBSchema<CurrencyCollection>
{
    public static CurrencyCollection Zero { get; } = new();

    /// <summary>
    /// Message value in TONs.
    /// </summary>
    [JsonPropertyName("grams")]
    public Grams Grams { get; init; } = Grams.Zero;

    /// <inheritdoc cref="ExtraCurrencyCollection"/>
    [JsonPropertyName("other")]
    public ExtraCurrencyCollection Other { get; init; } = ExtraCurrencyCollection.Empty;

    /// <inheritdoc/>
    public CurrencyCollection() { }

    /// <inheritdoc/>
    public CurrencyCollection(ref CellSlice slice) : base(ref slice)
    {
        Grams = new(ref slice);
        Other = slice.Load<ExtraCurrencyCollection>();
    }
    public override int GetPayloadSize() => 1 + Grams.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Grams);
        builder.StoreSchema(Other);
    }
    public static CurrencyCollection Deserialize(ref CellSlice slice) => new(ref slice);
}