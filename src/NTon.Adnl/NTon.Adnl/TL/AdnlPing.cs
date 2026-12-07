using NTon.Utils;

namespace NTon.Adnl.TL;

[TLSchema("adnl.ping value:long = adnl.Pong")]
public record AdnlPing : PingPong<AdnlPing>, IDeserializableTLSchema
{
    /// <inheritdoc/>
    public AdnlPing() { }

    /// <inheritdoc/>
    public AdnlPing(long id) : base(id) { }

    /// <inheritdoc/>
    public AdnlPing(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlPing(ref reader);
    public static AdnlPing CreateRandom() => new(QueryIdGenerator.GetInt64());
}