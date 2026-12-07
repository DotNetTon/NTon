using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// An internal message between Jetton wallets about Jettons transfer.
/// </summary>
[TLBSchema(0x178D4519, "internal_transfer " +
    "query_id:uint64 " +
    "amount:(VarUInteger 16) " +
    "from:MsgAddress " +
    "response_address:MsgAddress " +
    "forward_ton_amount:(VarUInteger 16) " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record JettonInternalTransfer :
    OpCodeTLBSchema<JettonInternalTransfer>,
    IDeserializableTLBSchema<JettonInternalTransfer>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc cref="JettonTransfer.Amount"/>
    public Coins Amount { get; init; } = Coins.Zero;

    /// <inheritdoc cref="JettonWalletData.OwnerAddress"/>
    public MsgAddress From { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="JettonTransfer.ResponseDestination"/>
    public MsgAddress ResponseAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="JettonTransfer.ForwardAmount"/>
    public Coins ForwardAmount { get; init; } = Coins.Zero;

    /// <inheritdoc cref="JettonTransfer.ForwardPayload"/>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public JettonInternalTransfer() { }

    /// <inheritdoc/>
    public JettonInternalTransfer(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new(ref slice);
        From = slice.Load<MsgAddress>();
        ResponseAddress = slice.Load<MsgAddress>();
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
        builder.StoreSchema(From);
        builder.StoreSchema(ResponseAddress);
        builder.StoreSchema(ForwardAmount);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static JettonInternalTransfer Deserialize(ref CellSlice slice) => new(ref slice);
}