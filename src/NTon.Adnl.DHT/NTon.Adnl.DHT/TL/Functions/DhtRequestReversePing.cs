using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.TL;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

[TLSchema("dht.requestReversePing target:adnl.Node signature:bytes client:int256 k:int = dht.ReversePingResult")]
public record DhtRequestReversePing :
    TLSchema<DhtRequestReversePing>,
    IDeserializableTLSchema,
    IDhtTLSchema
{
    [JsonPropertyName("target")]
    public required AdnlNode Target { get; init; }

    [JsonPropertyName("signature")]
    public required Ed25519Signature Signature { get; init; }

    [JsonPropertyName("client")]
    public Hash Client { get; init; } = Hash.Zero;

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
    public DhtRequestReversePing() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtRequestReversePing(ref TLReader reader)
    {
        Target = new(ref reader);
        Signature = new(ref reader);
        Client = new(ref reader);
        K = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Target.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            Client.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Target, false);
        writer.WriteSchema(Signature, false);
        writer.WriteSchema(Client, false);
        writer.Write(K);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtRequestReversePing(ref reader);
}