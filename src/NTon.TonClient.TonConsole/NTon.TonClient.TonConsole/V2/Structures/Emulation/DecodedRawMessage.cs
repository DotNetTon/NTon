using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/DecodedRawMessage</remarks>
public readonly record struct DecodedRawMessage
{
    [JsonPropertyName("message")]
    public RawMessage Message { get; init; }

    /// <inheritdoc cref="MessageMode"/>
    [JsonPropertyName("mode")]
    public MessageMode Mode { get; init; }
}