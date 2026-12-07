using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.findValue key:int256 k:int = dht.ValueResult")]
public record DhtFindValue : TLSchema<DhtFindValue>, IDeserializableTLSchema, IDhtTLSchema
{
    /// <summary>
    /// The hash of a <see cref="TL.DhtKey">DHT value's key</see>.
    /// </summary>
    [JsonPropertyName("key")]
    public Hash Key { get; init; } = Hash.Zero;

    /// <summary>
    /// <para>The width of search.</para>
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("k")]
    public int K
    {
        get;
        init
        {
            DhtConfigGlobal.ThrowIfKIsInvalid(value, nameof(K));

            field = value;
        }
    }

    /// <inheritdoc/>
    public DhtFindValue() { }

    /// <inheritdoc/>
    public DhtFindValue(ref TLReader reader)
    {
        Key = new(ref reader);
        K = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Key.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
        writer.Write(K);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtFindValue(ref reader);
}