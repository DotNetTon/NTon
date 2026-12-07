using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Subscriptions</remarks>
internal readonly struct Subscriptions
{
    [JsonPropertyName("subscriptions")]
    public IReadOnlyList<Subscription> List { get; init; }
}