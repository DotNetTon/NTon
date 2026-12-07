using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.externalMessage data:bytes = tonNode.ExternalMessage")]
public record ExternalMessage : TLSchema<ExternalMessage>, IDeserializableTLSchema
{
    [JsonPropertyName("data")]
    public required LazyTLBSchema<Message> Data { get; init; }

    /// <inheritdoc/>
    public ExternalMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ExternalMessage(ref TLReader reader) => Data = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Data.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ExternalMessage(ref reader);
}