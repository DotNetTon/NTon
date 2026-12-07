using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.stored = dht.Stored")]
public record DhtStored : TLSchema<DhtStored>, IDeserializableTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static DhtStored Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}