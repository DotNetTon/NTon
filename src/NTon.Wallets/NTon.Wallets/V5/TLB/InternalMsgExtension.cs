using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema(0x6578746E, "internal_extension#6578746e query_id:(## 64) inner:InnerRequest = InternalMsgBody")]
public record InternalMsgExtension :
    OpCodeTLBSchema<InternalMsgExtension>,
    IDeserializableTLBSchema<InternalMsgExtension>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public required InnerRequest Request { get; init; }

    /// <inheritdoc/>
    public InternalMsgExtension() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public InternalMsgExtension(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Request = new(ref slice);
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + 64 + Request.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Request);
    }
    public static InternalMsgExtension Deserialize(ref CellSlice slice) => new(ref slice);
}