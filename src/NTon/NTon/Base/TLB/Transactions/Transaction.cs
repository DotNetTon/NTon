using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// A transaction is an operation that processes inbound and outbound messages related to a specific account,
/// altering its state and potentially generating fees for validators.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout"/>
[TLBSchema("transaction$0111 " +
    "account_addr:bits256 " +
    "lt:uint64 " +
    "prev_trans_hash:bits256 " +
    "prev_trans_lt:uint64 " +
    "now:uint32 " +
    "outmsg_cnt:uint15 " +
    "orig_status:AccountStatus " +
    "end_status:AccountStatus " +
    "^[ in_msg:(Maybe ^(Message Any)) " +
    "out_msgs:(HashmapE 15 ^(Message Any)) ] " +
    "total_fees:CurrencyCollection " +
    "state_update:^(HASH_UPDATE Account) " +
    "description:^TransactionDescr " +
    "= Transaction"
)]
public record Transaction : TLBSchema, IDeserializableTLBSchema<Transaction>
{
    internal const byte OpCode = 0b0111;

    /// <summary>
    /// The transaction identifier.
    /// </summary>
    [JsonIgnore]
    public TransactionIdent Ident => new()
    {
        Hash = GetHash(),
        Lt = Lt
    };

    /// <summary>
    /// The hash part of the address on which the transaction was executed.
    /// </summary>
    /// <seealso href="https://docs.ton.org/learn/overviews/addresses#address-of-smart-contract"/>
    [JsonPropertyName("account_addr")]
    public Hash AccountAddress { get; init; } = Hash.Zero;

    /// <summary>
    /// Represents Logical time.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/smart-contracts/guidelines/message-delivery-guarantees#what-is-a-logical-time"/>
    [JsonPropertyName("lt")]
    public ulong Lt { get; init; }

    /// <summary>
    /// The previous transaction hash.
    /// </summary>
    [JsonPropertyName("prev_trans_hash")]
    public Hash PrevTransactionHash { get; init; } = Hash.Zero;

    /// <summary>
    /// The previous transaction logical time.
    /// </summary>
    [JsonPropertyName("prev_trans_lt")]
    public ulong PrevTransactionLt { get; init; }

    /// <summary>
    /// The previous transaction identifier.
    /// </summary>
    [JsonIgnore]
    public TransactionIdent PrevTransactionId => field ??= new()
    {
        Hash = PrevTransactionHash,
        Lt = PrevTransactionLt
    };

    /// <summary>
    /// The now value that was set when executing this transaction.
    /// It's a Unix timestamp in seconds.
    /// </summary>
    [JsonPropertyName("now")]
    public uint Now { get; init; }

    /// <summary>
    /// The number of outgoing messages created while executing this transaction.
    /// </summary>
    [JsonPropertyName("outmsg_cnt")]
    public ushort OutMessagesCount { get; init; }

    /// <summary>
    /// The status of this account before the transaction was executed.
    /// </summary>
    [JsonPropertyName("orig_status")]
    public AccountStatus OriginalStatus { get; init; }

    /// <summary>
    /// The status of this account after executing the transaction.
    /// </summary>
    [JsonPropertyName("end_status")]
    public AccountStatus EndStatus { get; init; }

    /// <summary>
    /// The incoming message that triggered the execution of the transaction.
    /// </summary>
    [JsonPropertyName("in_msg")]
    public Message? InMessage { get; init; }

    /// <summary>
    /// The dictionary that contains the list of outgoing messages that were created while executing this transaction.
    /// </summary>
    [JsonPropertyName("out_msgs")]
    public OutMessages OutMessages { get; init; } = OutMessages.Empty;

    /// <summary>
    /// The total amount of fees that were collected while executing this transaction.
    /// It consists of a Toncoin value and possibly some <see href="https://docs.ton.org/develop/dapps/defi/coins#extra-currencies"/>.
    /// </summary>
    [JsonPropertyName("total_fees")]
    public CurrencyCollection TotalFees { get; init; } = CurrencyCollection.Zero;

    /// <summary>
    /// The HASH_UPDATE structure.
    /// </summary>
    [JsonPropertyName("state_update")]
    public required HashUpdate StateUpdate { get; init; }

    /// <summary>
    /// A detailed description of the transaction execution process.
    /// </summary>
    [JsonPropertyName("description")]
    public required TransactionDescription Description { get; init; }

    /// <inheritdoc/>
    public Transaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Transaction(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        AccountAddress = new(ref slice);
        Lt = slice.LoadUInt64();
        PrevTransactionHash = new(ref slice);
        PrevTransactionLt = slice.LoadUInt64();
        Now = slice.LoadUInt32();
        OutMessagesCount = slice.LoadUInt16(15);
        OriginalStatus = (AccountStatus)slice.LoadUInt8(2);
        EndStatus = (AccountStatus)slice.LoadUInt8(2);
        TotalFees = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse(slice.Context);

        InMessage = innerSlice.LoadMaybeRef<Message>();
        OutMessages = innerSlice.Load<OutMessages>();

        innerSlice.EndParse();

        StateUpdate = slice.LoadRef<HashUpdate>();
        Description = slice.LoadRef<TransactionDescription>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4); // transaction$0111
        builder.StoreSchema(AccountAddress);
        builder.StoreUInt64(Lt);
        builder.StoreSchema(PrevTransactionHash);
        builder.StoreUInt64(PrevTransactionLt);
        builder.StoreUInt32(Now);
        builder.StoreUInt16(OutMessagesCount, 15);
        builder.StoreUInt8((byte)OriginalStatus, 2);
        builder.StoreUInt8((byte)EndStatus, 2);
        builder.StoreSchema(TotalFees);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreMaybeRef(InMessage);
        innerBuilder.StoreSchema(OutMessages);

        builder.StoreRef(innerBuilder.EndCell());
        builder.StoreRefSchema(StateUpdate);
        builder.StoreRefSchema(Description);
    }
    public static Transaction Deserialize(ref CellSlice slice) => new(ref slice);
}