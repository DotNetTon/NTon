using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.AccountInfo;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("account_descr$_ " +
    "account:^Account " +
    "last_trans_hash:bits256 " +
    "last_trans_lt:uint64 " +
    "= ShardAccount"
)]
public record ShardAccount : TLBSchema, IDeserializableTLBSchema<ShardAccount>
{
    [JsonPropertyName("account")]
    public required Account Account { get; init; }

    [JsonPropertyName("last_trans_hash")]
    public Hash LastTransactionHash { get; init; } = Hash.Zero;

    [JsonPropertyName("last_trans_lt")]
    public ulong LastTransactionLt { get; init; }

    [JsonIgnore]
    public TransactionIdent LastTransactionId => field ??= new()
    {
        Hash = LastTransactionHash,
        Lt = LastTransactionLt
    };

    /// <inheritdoc/>
    public ShardAccount() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ShardAccount(ref CellSlice slice) : base(ref slice)
    {
        Account = slice.LoadRef<Account>();
        LastTransactionHash = new(ref slice);
        LastTransactionLt = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 320;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreRefSchema(Account);
        builder.StoreSchema(LastTransactionHash);
        builder.StoreUInt64(LastTransactionLt);
    }
    public static ShardAccount Deserialize(ref CellSlice slice) => new(ref slice);
}