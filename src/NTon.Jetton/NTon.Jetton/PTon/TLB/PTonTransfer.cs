using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.PTon.TLB;

[TLBSchema(0x01F3835D, "ton_transfer#1f3835d " +
    "query_id:uint64 " +
    "ton_amount:Coins " +
    "refund_address:MsgAddress " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record PTonTransfer : OpCodeTLBSchema<PTonTransfer>, IDeserializableTLBSchema<PTonTransfer>, IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The amount of transferred TON in elementary units.
    /// </summary>
    public Grams TonAmount { get; init; } = Grams.Zero;

    /// <summary>
    /// The address of the the refund tx, if execution fails.
    /// </summary>
    public MsgAddress RefundAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// The optional custom data that should be sent to the wallet owner address.
    /// </summary>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public PTonTransfer() { }

    /// <inheritdoc/>
    public PTonTransfer(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        TonAmount = new(ref slice);
        RefundAddress = slice.Load<MsgAddress>();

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
        builder.StoreSchema(TonAmount);
        builder.StoreSchema(RefundAddress);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static PTonTransfer Deserialize(ref CellSlice slice) => new(ref slice);
}