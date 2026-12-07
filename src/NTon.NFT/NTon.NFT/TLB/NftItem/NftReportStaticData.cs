using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.NFT.TLB;

[TLBSchema(0x8B771735, "report_static_data#8b771735 " +
    "query_id:uint64 " +
    "index:uint256 " +
    "collection:MsgAddress " +
    "= InternalMsgBody"
)]
public record NftReportStaticData :
    OpCodeTLBSchema<NftReportStaticData>,
    IDeserializableTLBSchema<NftReportStaticData>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc cref="NftItemData.Index"/>
    public NativeUInt256 Index { get; init; }

    /// <inheritdoc cref="NftItemData.CollectionAddress"/>
    public required MsgAddressInt CollectionAddress { get; init; }

    /// <inheritdoc/>
    public NftReportStaticData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NftReportStaticData(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Index = slice.LoadUInt256();
        CollectionAddress = slice.Load<MsgAddressInt>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreUInt256(Index);
        builder.StoreSchema(CollectionAddress);
    }
    public static NftReportStaticData Deserialize(ref CellSlice slice) => new(ref slice);
}