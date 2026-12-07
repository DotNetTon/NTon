using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Base.TL.Keys;

[TLSchema("pub.unenc data:bytes = PublicKey")]
public record PubUnenc : TLSchema<PubUnenc>, IPublicKey
{
    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public PubUnenc() { }

    /// <inheritdoc/>
    public PubUnenc(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Data.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PubUnenc(ref reader);
}