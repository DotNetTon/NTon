using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Queries;
using NTon.TL.Lazy;

namespace NTon.Adnl.TL;

/// <summary>
/// The ADNL query object.
/// </summary>
[TLSchema("adnl.message.query query_id:int256 query:bytes = adnl.Message")]
public record AdnlQuery : TLSchema<AdnlQuery>, IAdnlMessage, IQueryRequest
{
    public Hash QueryId { get; init; } = Hash.Zero;
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public AdnlQuery() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AdnlQuery(ref TLReader reader)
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
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlQuery(ref reader);
}