using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Base.TL.Keys;

[TLSchema("pk.unenc data:bytes = PrivateKey")]
public record PkUnenc : TLSchema<PkUnenc>, IPrivateKey
{
    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public PkUnenc() { }

    /// <inheritdoc/>
    public PkUnenc(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Data.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PkUnenc(ref reader);
}