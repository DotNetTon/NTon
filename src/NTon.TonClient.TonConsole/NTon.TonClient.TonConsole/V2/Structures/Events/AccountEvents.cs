using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account events.
/// </summary>
/// <remarks>Schema name: #/components/schemas/AccountEvents</remarks>
public readonly record struct AccountEvents
{
    [JsonPropertyName("events")]
    public IReadOnlyList<AccountEvent> List { get; init; }

    [JsonPropertyName("next_from")]
    public ulong NextFrom { get; init; }
}