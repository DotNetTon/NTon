using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// The notification about the burn of tokens to remote party.
/// </summary>
[TLBSchema(0x7BDD97DE, "burn_notification " +
    "query_id:uint64 " +
    "amount:VarUInteger 16 " +
    "sender:MsgAddress " +
    "response_destination:MsgAddress " +
    "= InternalMsgBody"
)]
public record JettonBurnNotify :
    OpCodeTLBSchema<JettonBurnNotify>,
    IDeserializableTLBSchema<JettonBurnNotify>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The amount of burned Jettons.
    /// </summary>
    public Coins Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// The address of the owner of burned Jettons.
    /// </summary>
    public MsgAddress Sender { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="JettonBurn.ResponseDestination"/>
    public MsgAddress ResponseDestination { get; init; } = MsgAddress.None;

    /// <inheritdoc cref="JettonBurn.CustomPayload"/>
    public ITLBSchema? CustomPayload { get; init; }

    /// <inheritdoc/>
    public JettonBurnNotify() { }

    /// <inheritdoc/>
    public JettonBurnNotify(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new(ref slice);
        Sender = slice.Load<MsgAddress>();
        ResponseDestination = slice.Load<MsgAddress>();

        if (slice.BitsAvailable > 0)
            CustomPayload = slice.LoadMaybeRef<Any>();
        else if (slice.RefsAvailable > 0)
            CustomPayload = slice.LoadRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Amount);
        builder.StoreSchema(Sender);
        builder.StoreSchema(ResponseDestination);
        builder.StoreMaybeRef(CustomPayload);
    }
    public static JettonBurnNotify Deserialize(ref CellSlice slice) => new(ref slice);
}