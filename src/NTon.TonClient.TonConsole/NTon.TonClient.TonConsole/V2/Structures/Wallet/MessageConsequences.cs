using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An emulated message.
/// </summary>
/// <remarks>Schema name: #/components/schemas/MessageConsequences</remarks>
public readonly record struct MessageConsequences
{
    [JsonPropertyName("event")]
    public AccountEvent Event { get; init; }

    [JsonPropertyName("risk")]
    public Risk Risk { get; init; }

    [JsonPropertyName("trace")]
    public Trace Trace { get; init; }
}