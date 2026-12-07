using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A Jettons transfer request.
/// </summary>
[TLBSchema(0x0F8A7EA5, "transfer " +
    "query_id:uint64 " +
    "amount:(VarUInteger 16) " +
    "destination:MsgAddress " +
    "response_destination:MsgAddress " +
    "custom_payload:(Maybe ^Cell) " +
    "forward_ton_amount:(VarUInteger 16) " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record JettonTransfer :
    OpCodeTLBSchema<JettonTransfer>,
    IDeserializableTLBSchema<JettonTransfer>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The amount of Jettons to transfer.
    /// </summary>
    public Coins Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// The destination address of the wallet smart contract (NOT the address of the Jetton wallet).
    /// </summary>
    public MsgAddress Destination { get; init; } = MsgAddress.None;

    /// <summary>
    /// The address where to send a response with <see cref="Excesses">confirmation</see> of a successful transfer and the rest of the incoming message TON's.
    /// </summary>
    public MsgAddress ResponseDestination { get; init; } = MsgAddress.None;

    /// <summary>
    /// Optional custom data (which is used by either sender or receiver Jetton wallet for inner logic).
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// The amount of TON's to be sent to the <see cref="Destination"/> address.
    /// If the value is equal to zero, <see cref="JettonTransferNotify">notification</see> message will not be sent.
    /// </summary>
    public Grams ForwardAmount { get; init; } = Grams.Zero;

    /// <summary>
    /// Optional custom data that should be sent to the <see cref="Destination"/> address.
    /// </summary>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public JettonTransfer() { }

    /// <inheritdoc/>
    public JettonTransfer(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new Coins(ref slice);
        Destination = slice.Load<MsgAddress>();
        ResponseDestination = slice.Load<MsgAddress>();
        CustomPayload = slice.LoadMaybeRef<Any>();
        ForwardAmount = new(ref slice);

        if (slice.BitsAvailable > 0)
            ForwardPayload = slice.LoadEitherRef<Any>(out _);
        else if (slice.RefsAvailable > 0)
            ForwardPayload = slice.LoadRef<Any>();
        else
            ForwardPayload = Any.Empty;
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Amount);
        builder.StoreSchema(Destination);
        builder.StoreSchema(ResponseDestination);
        builder.StoreMaybeRef(CustomPayload);
        builder.StoreSchema(ForwardAmount);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static JettonTransfer Deserialize(ref CellSlice slice) => new(ref slice);
}