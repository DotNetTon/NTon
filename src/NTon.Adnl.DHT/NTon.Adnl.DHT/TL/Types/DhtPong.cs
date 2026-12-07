using NTon.Adnl.TL;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.pong random_id:long = dht.Pong")]
public record DhtPong : PingPong<DhtPong>, IDeserializableTLSchema
{
    /// <inheritdoc/>
    public DhtPong() { }

    /// <inheritdoc/>
    public DhtPong(long id) : base(id) { }

    /// <inheritdoc/>
    public DhtPong(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtPong(ref reader);
    public static DhtPong CreateFromPing(DhtPing ping) => new(ping.Id);
}