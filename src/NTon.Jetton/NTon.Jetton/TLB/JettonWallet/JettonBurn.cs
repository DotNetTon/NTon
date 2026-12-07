using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A Jettons burn request.
/// </summary>
[TLBSchema(0x595F07BC, "burn " +
    "query_id:uint64 " +
    "amount:VarUInteger 16 " +
    "response_destination:MsgAddress " +
    "custom_payload:Maybe ^Cell " +
    "= InternalMsgBody"
)]
public record JettonBurn :
    OpCodeTLBSchema<JettonBurn>,
    IDeserializableTLBSchema<JettonBurn>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The amount of Jettons to burn.
    /// </summary>
    public Coins Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// The address where to send a response with <see cref="Excesses">confirmation</see> of a successful transfer and the rest of the incoming message TON's.
    /// </summary>
    public MsgAddress ResponseDestination { get; init; } = MsgAddress.None;

    /// <summary>
    /// Optional custom data (which is used by either sender or receiver Jetton wallet for inner logic).
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <inheritdoc/>
    public JettonBurn() { }

    /// <inheritdoc/>
    public JettonBurn(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Amount = new(ref slice);
        ResponseDestination = slice.Load<MsgAddress>();

        if (slice.BitsAvailable > 0)
            CustomPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Amount);
        builder.StoreSchema(ResponseDestination);
        builder.StoreMaybeRef(CustomPayload);
    }
    public static JettonBurn Deserialize(ref CellSlice slice) => new(ref slice);
}