using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Queries;
using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.Adnl.RLDP.TL;

[TLSchema("rldp.answer query_id:int256 data:bytes = rldp.Message")]
public record RldpAnswer : TLSchema<RldpAnswer>, IRldpTLSchema, IQueryAnswer, IDeserializableTLSchema
{
    public Hash QueryId { get; init; } = Hash.Zero;
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public RldpAnswer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RldpAnswer(ref TLReader reader)
    {
        QueryId = new(ref reader);
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + QueryId.GetPayloadSize(false) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(QueryId, false);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpAnswer(ref reader);
}