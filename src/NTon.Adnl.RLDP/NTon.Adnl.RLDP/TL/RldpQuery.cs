using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Queries;
using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.Adnl.RLDP.TL;

/// <summary>
/// The RLDP query object.
/// </summary>
[TLSchema("rldp.query query_id:int256 max_answer_size:long timeout:int data:bytes = rldp.Message")]
public record RldpQuery : TLSchema<RldpQuery>, IRldpTLSchema, IQueryRequest, IDeserializableTLSchema
{
    public Hash QueryId { get; init; } = Hash.Zero;
    public long MaxAnswerSize { get; init; }
    public int Timeout { get; init; }
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public RldpQuery() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RldpQuery(ref TLReader reader)
    {
        QueryId = new(ref reader);
        MaxAnswerSize = reader.ReadInt64();
        Timeout = reader.ReadInt32();
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            QueryId.GetPayloadSize(false) +
            Data.PayloadSize +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(QueryId, false);
        writer.Write(MaxAnswerSize);
        writer.Write(Timeout);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpQuery(ref reader);
}