using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.query = Object")]
public record TonNodeQuery : TLSchema<TonNodeQuery>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("data")]
    public required ITLSchema Data { get; init; }

    /// <inheritdoc/>
    public TonNodeQuery() { }

    [SetsRequiredMembers]
    public TonNodeQuery(ref TLReader reader) => Data = TLSchemaMap.Deserialize(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Data.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonNodeQuery(ref reader);
}