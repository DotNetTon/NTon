using NTon.Base.TLB.Query;
using NTon.DNS.TLB;
using NTon.TLB;

namespace NTon.DNS.Domain.TLB;

[TLBSchema(0x4EB1F0F9, "change_dns_record#4eb1f0f9 query_id:uint64 key:bits256 value:^Cell = InternalMsgBody")]
public record ChangeDnsRecord :
    OpCodeTLBSchema<ChangeDnsRecord>,
    IDeserializableTLBSchema<ChangeDnsRecord>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public Hash Key { get; init; } = Hash.Zero;
    public IDnsRecord? Value { get; init; }

    /// <inheritdoc/>
    public ChangeDnsRecord() { }

    /// <inheritdoc/>
    public ChangeDnsRecord(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Key = new(ref slice);

        if (slice.RefsAvailable > 0)
            Value = slice.LoadRef<IDnsRecord>();
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + 64;
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Key);

        if (Value is not null)
            builder.StoreRefSchema(Value);
    }
    public static ChangeDnsRecord Deserialize(ref CellSlice slice) => new(ref slice);
}