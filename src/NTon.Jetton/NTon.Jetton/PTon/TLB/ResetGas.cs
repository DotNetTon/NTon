using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.PTon.TLB;

[TLBSchema(0x29D22935, "reset_gas#29d22935 query_id:uint64 = InternalMsgBody")]
public record ResetGas : OpCodeTLBSchema<ResetGas>, IDeserializableTLBSchema<ResetGas>, IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public ResetGas() { }

    /// <inheritdoc/>
    public ResetGas(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static ResetGas Deserialize(ref CellSlice slice) => new(ref slice);
}