using NTon.TLB;

namespace NTon.Base.TLB.Query;

/// <summary>
/// Confirmation of a complete operation.
/// <para>
/// Also, a transaction with that message contains all excesses of sent coins.
/// </para>
/// </summary>
[TLBSchema(0xD53276DB, "excesses query_id:uint64 = InternalMsgBody")]
public record Excesses : OpCodeTLBSchema<Excesses>, IDeserializableTLBSchema<Excesses>, IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public Excesses() { }

    /// <inheritdoc/>
    public Excesses(ref CellSlice slice) : base(ref slice) => QueryId = slice.LoadUInt64();
    public override int GetPayloadSize() => base.GetPayloadSize() + 64;
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
    }
    public static Excesses Deserialize(ref CellSlice slice) => new(ref slice);
}