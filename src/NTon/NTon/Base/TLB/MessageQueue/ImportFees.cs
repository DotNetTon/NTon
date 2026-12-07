using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("import_fees$_ fees_collected:Grams value_imported:CurrencyCollection = ImportFees")]
public record ImportFees : TLBSchema, IDeserializableTLBSchema<ImportFees>
{
    [JsonPropertyName("fees_collected")]
    public Grams FeesCollected { get; init; } = Grams.Zero;

    [JsonPropertyName("value_imported")]
    public CurrencyCollection ValueImported { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public ImportFees() { }

    /// <inheritdoc/>
    public ImportFees(ref CellSlice slice) : base(ref slice)
    {
        FeesCollected = new(ref slice);
        ValueImported = new(ref slice);
    }
    public override int GetPayloadSize() => FeesCollected.GetPayloadSize() + ValueImported.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(FeesCollected);
        builder.StoreSchema(ValueImported);
    }
    public static ImportFees Deserialize(ref CellSlice slice) => new(ref slice);
}