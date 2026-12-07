using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a DHT value.
/// </summary>
[TLSchema("dht.value " +
    "key:dht.keyDescription " +
    "value:bytes " +
    "ttl:int " +
    "signature:bytes " +
    "= dht.Value"
)]
public record DhtValue : SignableTLSchema<DhtValue>, IDeserializableTLSchema
{
    /// <summary>
    /// The maximum size of <see cref="Data"/>.
    /// </summary>
    public const int MaxDataSize = 768;

    /// <summary>
    /// The maximum TTL.
    /// </summary>
    public const int MaxTTL = 3600; // 1 hour

    /// <summary>
    /// The <see cref="MaxTTL">maximum TTL</see> with the allowed window.
    /// </summary>
    public const int MaxTTLWithWindow = MaxTTL + 60; // 1 hour + 1 minute

    /// <summary>
    /// The DHT value's key description.
    /// </summary>
    [JsonPropertyName("key")]
    public required DhtKeyDescription KeyDescription { get; init; }

    /// <summary>
    /// The DHT value's data.
    /// </summary>
    [JsonPropertyName("value")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <summary>
    /// The DHT value's TTL (Unix timestamp).
    /// </summary>
    [JsonPropertyName("ttl")]
    public int TTL { get; init; }

    /// <summary>
    /// Indicates that the DHT value is expired.
    /// </summary>
    [JsonIgnore]
    public bool IsExpired => TTL < (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    private ITLSchema? _data;

    /// <inheritdoc/>
    public DhtValue() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    protected DhtValue(DhtValue original) : base(original)
    {
        KeyDescription = original.KeyDescription;
        Data = original.Data;
        TTL = original.TTL;
    }

    /// <param name="keyDescription"><inheritdoc cref="KeyDescription" path="/summary"/></param>
    /// <param name="data"><inheritdoc cref="Data" path="/summary"/></param>
    /// <param name="ttl"><inheritdoc cref="TTL" path="/summary"/></param>
    /// <inheritdoc cref="DhtValue()"/>
    [SetsRequiredMembers]
    public DhtValue(DhtKeyDescription keyDescription, ITLSchema data, int ttl)
    {
        Id = keyDescription.Id;
        KeyDescription = keyDescription;
        Data = data.ToBytes(true);
        TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + ttl;
        _data = data;
    }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtValue(ref TLReader reader)
    {
        KeyDescription = new(ref reader);
        Data = new(ref reader);
        TTL = reader.ReadInt32();
        Signature = new(ref reader);
        Id = KeyDescription.Id;
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            KeyDescription.GetPayloadSize(false) +
            Data.GetPayloadSize(true) +
            Signature.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(KeyDescription, false);
        writer.WriteSchema(Data, true);
        writer.Write(TTL);
        writer.WriteSchema(Signature, false);
    }

    /// <summary>
    /// Checks the DHT value for correct parameters.
    /// </summary>
    /// <returns><see cref="bool">true</see>, if the parameters are correct; otherwise <see cref="bool">false</see>.</returns>
    public bool Check()
    {
        int now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        return
            TTL <= now + MaxTTLWithWindow && // too big TTL
            TTL >= now && // expired
            Data.Length <= MaxDataSize && // to big data size
            KeyDescription.IsValid; // check key description
    }

    /// <summary>
    /// Gets specified TL schema that deserialized from the <see cref="Data"/>.
    /// </summary>
    /// <exception cref="InvalidCastException"/>
    /// <inheritdoc cref="TLSchemaMap.DeserializeSchema{T}(ReadOnlySpan{byte})"/>
    public T GetDataAsSchema<T>()
        where T : IDeserializableTLSchema
    {
        T? instance = (T?)_data;

        if (instance is null)
        {
            instance = TLSchemaMap.DeserializeSchema<T>(Data.Span);
            _data = instance;
        }

        return instance;
    }
    public virtual bool Equals(DhtValue? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return
            KeyDescription.Equals(other.KeyDescription) &&
            Data.Equals(other.Data) &&
            TTL == other.TTL &&
            base.Equals(other);
    }
    public override int GetHashCode() => HashCode.Combine(KeyDescription, Data, TTL, base.GetHashCode());
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtValue(ref reader);
    public static DhtValue CreateSigned(
        AdnlEd25519KeyPair keyPair,
        ITLSchema data,
        int ttl,
        string keyName,
        int keyIndex = 0
    )
    {
        DhtKeyDescription keyDescription = new()
        {
            Id = keyPair.PublicKey,
            Key = new()
            {
                Id = keyPair.PublicKey.GetHash(),
                Name = keyName,
                Index = keyIndex
            },
            UpdateRule = DhtUpdateRuleSignature.Instance
        };
        DhtValue value = new(keyDescription, data, ttl);

        value.KeyDescription.Sign(keyPair);
        value.Sign(keyPair);

        return value;
    }
}