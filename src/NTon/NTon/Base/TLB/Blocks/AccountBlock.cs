using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("acc_trans#5 " +
    "account_addr:bits256 " +
    "transactions:(HashmapAug 64 ^Transaction CurrencyCollection) " +
    "state_update:^(HASH_UPDATE Account) " +
    "= AccountBlock"
)]
public record AccountBlock : TLBSchema, IDeserializableTLBSchema<AccountBlock>
{
    internal const byte OpCode = 0x5;

    [JsonPropertyName("account_addr")]
    public Hash AccountAddr { get; init; } = Hash.Zero;

    [JsonPropertyName("transactions")]
    public AccountBlockTransactions Transactions { get; init; } = AccountBlockTransactions.Empty;

    [JsonPropertyName("state_update")]
    public required HashUpdate StateUpdate { get; init; }

    /// <inheritdoc/>
    public AccountBlock() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AccountBlock(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        AccountAddr = new(ref slice);
        Transactions = new(ref slice);
        StateUpdate = slice.LoadRef<HashUpdate>();
    }
    public override int GetPayloadSize() => -1;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreSchema(AccountAddr);
        builder.StoreSchema(Transactions);
        builder.StoreRefSchema(StateUpdate);
    }
    public static AccountBlock Deserialize(ref CellSlice slice) => new(ref slice);
}