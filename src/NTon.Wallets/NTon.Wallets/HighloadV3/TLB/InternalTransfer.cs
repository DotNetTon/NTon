using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.OutActions;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Wallets.HighloadV3.TLB;

[TLBSchema(0xAE42E5A4, "internal_transfer#ae42e5a4 " +
    "{n:#} " +
    "query_id:uint64 " +
    "actions:^(OutList n) " +
    "= InternalMsgBody n"
)]
public record InternalTransfer :
    OpCodeTLBSchema<InternalTransfer>,
    IDeserializableTLBSchema<InternalTransfer>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public required OutList Actions { get; init; }

    /// <inheritdoc/>
    public InternalTransfer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public InternalTransfer(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Actions = slice.LoadRef<OutList>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreRefSchema(Actions);
    }
    public static InternalTransfer Deserialize(ref CellSlice slice) => new(ref slice);
}