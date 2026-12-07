using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

[TLBSchema("_ value:CurrencyCollection created_lt:uint64 created_at:uint32 = NewBounceOriginalInfo")]
public record NewBounceOriginalInfo : TLBSchema, IDeserializableTLBSchema<NewBounceOriginalInfo>
{
    [JsonPropertyName("value")]
    public CurrencyCollection Value { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("created_lt")]
    public ulong CreatedLt { get; init; }

    [JsonPropertyName("created_at")]
    public uint CreatedAt { get; init; }

    /// <inheritdoc/>
    public NewBounceOriginalInfo() { }

    /// <inheritdoc/>
    public NewBounceOriginalInfo(ref CellSlice slice) : base(ref slice)
    {
        Value = new(ref slice);
        CreatedLt = slice.LoadUInt64();
        CreatedAt = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 96 + Value.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Value);
        builder.StoreUInt64(CreatedLt);
        builder.StoreUInt32(CreatedAt);
    }
    public static NewBounceOriginalInfo Deserialize(ref CellSlice slice) => new(ref slice);
}