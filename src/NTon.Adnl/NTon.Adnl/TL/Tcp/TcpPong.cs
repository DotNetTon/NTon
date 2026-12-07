namespace NTon.Adnl.TL;

[TLSchema("tcp.pong random_id:long = tcp.Pong")]
public record TcpPong : PingPong<TcpPong>, IDeserializableTLSchema
{
    /// <inheritdoc/>
    public TcpPong() { }

    /// <inheritdoc/>
    public TcpPong(long id) : base(id) { }

    /// <inheritdoc/>
    public TcpPong(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TcpPong(ref reader);
    public static TcpPong CreateFromPing(TcpPing ping) => new(ping.Id);
}