using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.NFT.TLB;

[TLBSchema(0xA8CB00AD, "report_royalty_params " +
    "query_id:uint64 " +
    "numerator:uint16 " +
    "denominator:uint16 " +
    "destination:MsgAddress " +
    "= InternalMsgBody"
)]
public record NftReportRoyaltyParams :
    OpCodeTLBSchema<NftReportRoyaltyParams>,
    IDeserializableTLBSchema<NftReportRoyaltyParams>,
    INftRoyaltyParams,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public ushort Numerator { get; init; }
    public ushort Denominator { get; init; }
    public MsgAddress Destination { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public NftReportRoyaltyParams() { }

    /// <inheritdoc/>
    public NftReportRoyaltyParams(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Numerator = slice.LoadUInt16();
        Denominator = slice.LoadUInt16();
        Destination = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreUInt16(Numerator);
        builder.StoreUInt16(Denominator);
        builder.StoreSchema(Destination);
    }
    public static NftReportRoyaltyParams Deserialize(ref CellSlice slice) => new(ref slice);
}