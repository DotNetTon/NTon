using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("_ fees:CurrencyCollection create:CurrencyCollection = ShardFeeCreated")]
public record ShardFeeCreated : TLBSchema, IDeserializableTLBSchema<ShardFeeCreated>
{
    [JsonPropertyName("fees")]
    public CurrencyCollection Fees { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("create")]
    public CurrencyCollection Create { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public ShardFeeCreated() { }

    /// <inheritdoc/>
    public ShardFeeCreated(ref CellSlice slice) : base(ref slice)
    {
        Fees = new(ref slice);
        Create = new(ref slice);
    }
    public override int GetPayloadSize() => Fees.GetPayloadSize() + Create.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Fees);
        builder.StoreSchema(Create);
    }
    public static ShardFeeCreated Deserialize(ref CellSlice slice) => new(ref slice);
}