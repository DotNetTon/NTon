using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Queries;
using NTon.TL.Lazy;

namespace NTon.Adnl.TL;

/// <summary>
/// The answer on an <see cref="AdnlQuery">ADNL query</see>.
/// </summary>
[TLSchema("adnl.message.answer query_id:int256 answer:bytes = adnl.Message")]
public record AdnlAnswer : TLSchema<AdnlAnswer>, IAdnlMessage, IQueryAnswer
{
    public Hash QueryId { get; init; } = Hash.Zero;
    public required LazyTLSchema Data { get; init; }

    /// <inheritdoc/>
    public AdnlAnswer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AdnlAnswer(ref TLReader reader)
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
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlAnswer(ref reader);
}