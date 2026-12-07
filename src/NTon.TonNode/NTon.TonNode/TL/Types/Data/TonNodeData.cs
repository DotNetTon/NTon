using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.data data:bytes = tonNode.Data")]
public record TonNodeData : TLSchema<TonNodeData>, IDeserializableTLSchema
{
    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public TonNodeData() { }

    /// <inheritdoc/>
    public TonNodeData(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Data.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonNodeData(ref reader);
}