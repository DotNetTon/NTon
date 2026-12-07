using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.externalMessageBroadcast message:tonNode.externalMessage = tonNode.Broadcast")]
public record ExternalMessageBroadcast : TLSchema<ExternalMessageBroadcast>, ITonNodeBroadcast
{
    [JsonPropertyName("message")]
    public required ExternalMessage Message { get; init; }

    /// <inheritdoc/>
    public ExternalMessageBroadcast() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ExternalMessageBroadcast(ref TLReader reader) => Message = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Message.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Message, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new ExternalMessageBroadcast(ref reader);
}