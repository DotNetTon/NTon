using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

[TLBSchema(0x2FCB26A2, "get_static_data#2fcb26a2 query_id:uint64 = InternalMsgBody")]
public record NftGetStaticData :
    OpCodeTLBSchema<NftGetStaticData>,
    IDeserializableTLBSchema<NftGetStaticData>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public NftGetStaticData() { }

    /// <inheritdoc/>
    public NftGetStaticData(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static NftGetStaticData Deserialize(ref CellSlice slice) => new(ref slice);
}