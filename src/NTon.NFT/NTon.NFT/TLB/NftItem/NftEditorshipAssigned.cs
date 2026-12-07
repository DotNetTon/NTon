using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

/// <summary>
/// A notification about the NFT item editorship assigned.
/// </summary>
[TLBSchema(0x511A4463, "editorship_assigned " +
    "query_id:uint64 " +
    "prev_editor:MsgAddress " +
    "forward_payload:(Either Cell ^Cell) " +
    "= InternalMsgBody"
)]
public record NftEditorshipAssigned :
    OpCodeTLBSchema<NftEditorshipAssigned>,
    IDeserializableTLBSchema<NftEditorshipAssigned>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The address of the previous editor of this NFT item.
    /// </summary>
    public MsgAddress PrevEditor { get; init; } = MsgAddress.None;

    /// <summary>
    /// Optional custom data sent by <see cref="PrevEditor"/>.
    /// </summary>
    public ITLBSchema ForwardPayload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public NftEditorshipAssigned() { }

    /// <inheritdoc/>
    public NftEditorshipAssigned(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        PrevEditor = slice.Load<MsgAddress>();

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
        builder.StoreSchema(PrevEditor);
        builder.StoreEitherRefSchema(ForwardPayload);
    }
    public static NftEditorshipAssigned Deserialize(ref CellSlice slice) => new(ref slice);
}