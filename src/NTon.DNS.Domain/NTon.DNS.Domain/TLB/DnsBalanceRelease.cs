using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.DNS.Domain.TLB;

[TLBSchema(0x4ED14B65, "dns_balance_release#4ed14b65 query_id:uint64 = InternalMsgBody")]
public record DnsBalanceRelease :
    OpCodeTLBSchema<DnsBalanceRelease>,
    IDeserializableTLBSchema<DnsBalanceRelease>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public DnsBalanceRelease() { }

    /// <inheritdoc/>
    public DnsBalanceRelease(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override int GetPayloadSize() => base.GetPayloadSize() + 64;
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static DnsBalanceRelease Deserialize(ref CellSlice slice) => new(ref slice);
}