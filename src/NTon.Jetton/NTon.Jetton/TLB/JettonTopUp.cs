using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A Jetton wallet/master smart contract top up request.
/// </summary>
[TLBSchema(0xD372158C, "top_up query_id:uint64 = InternalMsgBody")]
public record JettonTopUp :
    OpCodeTLBSchema<JettonTopUp>,
    IDeserializableTLBSchema<JettonTopUp>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public JettonTopUp() { }

    /// <inheritdoc/>
    public JettonTopUp(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static JettonTopUp Deserialize(ref CellSlice slice) => new(ref slice);
}