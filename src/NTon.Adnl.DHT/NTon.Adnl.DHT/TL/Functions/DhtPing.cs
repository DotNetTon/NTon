using NTon.Adnl.TL;
using NTon.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.ping random_id:long = dht.Pong")]
public record DhtPing : PingPong<DhtPing>, IDeserializableTLSchema, IDhtTLSchema
{
    /// <inheritdoc/>
    public DhtPing() { }

    /// <inheritdoc/>
    public DhtPing(long id) : base(id) { }

    /// <inheritdoc/>
    public DhtPing(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtPing(ref reader);
    public static DhtPing CreateRandom() => new(QueryIdGenerator.GetInt64());
}