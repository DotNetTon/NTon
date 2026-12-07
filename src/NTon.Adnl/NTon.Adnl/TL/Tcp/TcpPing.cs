using NTon.Utils;

namespace NTon.Adnl.TL;

[TLSchema("tcp.ping random_id:long = tcp.Pong")]
public record TcpPing : PingPong<TcpPing>, IDeserializableTLSchema
{
    /// <inheritdoc/>
    public TcpPing() { }

    /// <inheritdoc/>
    public TcpPing(long id) : base(id) { }

    /// <inheritdoc/>
    public TcpPing(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TcpPing(ref reader);
    public static TcpPing CreateRandom() => new(QueryIdGenerator.GetInt64());
}