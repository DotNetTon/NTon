using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Account's domains.
/// </summary>
/// <remarks>Schema name: #/components/schemas/DomainNames</remarks>
internal readonly struct Domains
{
    [JsonPropertyName("domains")]
    public IReadOnlyList<string> List { get; init; }
}