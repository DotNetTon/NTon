using NTon.Base.TLB;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

/// <summary>
/// A change NFT item content request.
/// </summary>
[TLBSchema(0x1A0B9D51, "edit_content query_id:uint64 payload:Cell = InternalMsgBody")]
public record NftEditContent :
    OpCodeTLBSchema<NftEditContent>,
    IDeserializableTLBSchema<NftEditContent>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The new content of the NFT item.
    /// </summary>
    public ITLBSchema Payload { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public NftEditContent() { }

    /// <inheritdoc/>
    public NftEditContent(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Payload = slice.Load<Any>();
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + 64 + Payload.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Payload);
    }
    public static NftEditContent Deserialize(ref CellSlice slice) => new(ref slice);
}