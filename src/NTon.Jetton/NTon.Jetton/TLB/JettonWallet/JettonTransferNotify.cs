using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A notification about the transfer of tokens to remote party.
/// </summary>
[TLBSchema(0x7362D09C, "transfer_notification#7362d09c " +
    "query_id:uint64 " +
    "amount:(VarUInteger 16) " +
    "sender:MsgAddress " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record JettonTransferNotify :
    OpCodeTLBSchema<JettonTransferNotify>,
    IDeserializableTLBSchema<JettonTransferNotify>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The amount of transferred Jettons.
    /// </summary>
    public Coins Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// The address of the previous owner of transferred Jettons.
    /// </summary>
    public MsgAddress Sender { get; init; } = MsgAddress.None;

    /// <summary>
    /// Optional custom data sent by <see cref="Sender"/>.
    /// </summary>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public JettonTransferNotify() { }

    /// <inheritdoc/>
    public JettonTransferNotify(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new(ref slice);
        Sender = slice.Load<MsgAddress>();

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
        builder.StoreSchema(Sender);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static JettonTransferNotify Deserialize(ref CellSlice slice) => new(ref slice);
}