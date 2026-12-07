using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

[TLBSchema(0x693D3950, "get_royalty_params query_id:uint64 = InternalMsgBody")]
public record NftGetRoyaltyParams :
    OpCodeTLBSchema<NftGetRoyaltyParams>,
    IDeserializableTLBSchema<NftGetRoyaltyParams>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public NftGetRoyaltyParams() { }

    /// <inheritdoc/>
    public NftGetRoyaltyParams(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static NftGetRoyaltyParams Deserialize(ref CellSlice slice) => new(ref slice);
}