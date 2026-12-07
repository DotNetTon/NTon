using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

/// <summary>
/// The notification about the transfer of NFT item to remote party.
/// </summary
[TLBSchema(0x05138D91, "ownership_assigned#05138d91 " +
    "query_id:uint64 " +
    "prev_owner:MsgAddress " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record NftOwnershipAssigned :
    OpCodeTLBSchema<NftOwnershipAssigned>,
    IDeserializableTLBSchema<NftOwnershipAssigned>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The address of the previos owner of the NFT item.
    /// </summary>
    public MsgAddress PrevOwner { get; init; } = MsgAddress.None;

    /// <summary>
    /// Optional custom data sent by <see cref="PrevOwner"/>.
    /// </summary>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public NftOwnershipAssigned() { }

    /// <inheritdoc/>
    public NftOwnershipAssigned(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        PrevOwner = slice.Load<MsgAddress>();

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
        builder.StoreSchema(PrevOwner);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static NftOwnershipAssigned Deserialize(ref CellSlice slice) => new(ref slice);
}