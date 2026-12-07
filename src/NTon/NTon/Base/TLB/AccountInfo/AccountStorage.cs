using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.AccountInfo;

[TLBSchema("account_storage$_ " +
    "last_trans_lt:uint64 " +
    "balance:CurrencyCollection " +
    "state:AccountState " +
    "= AccountStorage"
)]
public record AccountStorage : TLBSchema, IDeserializableTLBSchema<AccountStorage>
{
    [JsonPropertyName("last_trans_lt")]
    public ulong LastTransactionLt { get; init; }

    [JsonPropertyName("balance")]
    public CurrencyCollection Balance { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("state")]
    public required AccountState State { get; init; }

    /// <inheritdoc/>
    public AccountStorage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AccountStorage(ref CellSlice slice) : base(ref slice)
    {
        LastTransactionLt = slice.LoadUInt64();
        Balance = new(ref slice);
        State = slice.Load<AccountState>();
    }
    public override int GetPayloadSize() => 64 + Balance.GetPayloadSize() + State.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt64(LastTransactionLt);
        builder.StoreSchema(Balance);
        builder.StoreSchema(State);
    }
    public static AccountStorage Deserialize(ref CellSlice slice) => new(ref slice);
}