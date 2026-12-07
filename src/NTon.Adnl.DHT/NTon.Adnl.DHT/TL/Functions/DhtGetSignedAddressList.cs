using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.getSignedAddressList = dht.Node")]
public record DhtGetSignedAddressList :
    TLSchema<DhtGetSignedAddressList>,
    IDeserializableTLSchema,
    IDhtTLSchema
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static DhtGetSignedAddressList Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}