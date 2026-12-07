using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

/// <summary>
/// A NFT item transfer request.
/// </summary>
[TLBSchema(0x5FCC3D14, "transfer#5fcc3d14 " +
    "query_id:uint64 " +
    "new_owner:MsgAddress " +
    "response_destination:MsgAddress " +
    "custom_payload:(Maybe ^Cell) " +
    "forward_amount:(VarUInteger 16) " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record NftTransfer :
    OpCodeTLBSchema<NftTransfer>,
    IDeserializableTLBSchema<NftTransfer>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The address of the new owner of the NFT item.
    /// </summary>
    public MsgAddress NewOwner { get; init; } = MsgAddress.None;

    /// <summary>
    /// The address where to send a response with <see cref="Excesses">confirmation</see> of a successful transfer and the rest of the incoming message TON's.
    /// </summary>
    public MsgAddress ResponseDestination { get; init; } = MsgAddress.None;

    /// <summary>
    /// Optional custom data (which is used by either sender or receiver Jetton wallet for inner logic).
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// The amount of TON's to be sent to the <see cref="NewOwner"/> address.
    /// If the value is equal to zero, <see cref="NftOwnershipAssigned">notification</see> message will not be sent.
    /// </summary>
    public Grams ForwardAmount { get; init; } = Grams.Zero;

    /// <summary>
    /// Optional custom data that should be sent to the <see cref="NewOwner"/> address.
    /// </summary>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public NftTransfer() { }

    /// <inheritdoc/>
    public NftTransfer(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        NewOwner = slice.Load<MsgAddress>();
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
        builder.StoreSchema(NewOwner);
        builder.StoreSchema(ResponseDestination);
        builder.StoreMaybeRef(CustomPayload);
        builder.StoreSchema(ForwardAmount);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static NftTransfer Deserialize(ref CellSlice slice) => new(ref slice);
}