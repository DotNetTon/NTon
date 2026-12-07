using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.persistentStateSize size:long = tonNode.PersistentStateSize")]
public record PersistentStateSize : TLSchema<PersistentStateSize>, IPersistentStateSize
{
    [JsonPropertyName("size")]
    public long Size { get; init; }

    /// <inheritdoc/>
    public PersistentStateSize() { }

    /// <inheritdoc/>
    public PersistentStateSize(ref TLReader reader) => Size = reader.ReadInt64();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Size);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PersistentStateSize(ref reader);
}