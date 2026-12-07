using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.slave.sendExtMessage message:tonNode.externalMessage = tonNode.Success")]
public record SendExtMessage : TLSchema<SendExtMessage>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("message")]
    public required ExternalMessage Message { get; set; }

    /// <inheritdoc/>
    public SendExtMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SendExtMessage(ref TLReader reader) => Message = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Message.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Message, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SendExtMessage(ref reader);
}