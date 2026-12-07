using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <seealso href="https://docs.dedust.io/reference/tlb-schemes#message-create_volatile_pool"/>
[TLBSchema(0x97D51F2F, "create_volatile_pool#97d51f2f " +
    "query_id:uint64 " +
    "asset0:Asset " +
    "asset1:Asset " +
    "= InMsgBody"
)]
public record CreateVolatilePool :
    OpCodeTLBSchema<CreateVolatilePool>,
    IDeserializableTLBSchema<CreateVolatilePool>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The asset for which a Pool will be created.
    /// </summary>
    public required Asset Asset0 { get; init; }

    /// <summary>
    /// The asset for which a Pool will be created.
    /// </summary>
    public required Asset Asset1 { get; init; }

    /// <inheritdoc/>
    public CreateVolatilePool() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CreateVolatilePool(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Asset0 = slice.Load<Asset>();
        Asset1 = slice.Load<Asset>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Asset0);
        builder.StoreSchema(Asset1);
    }
    public static CreateVolatilePool Deserialize(ref CellSlice slice) => new(ref slice);
}