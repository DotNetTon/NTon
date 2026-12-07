using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/DnsExpiring</remarks>
internal readonly struct DnsExpiring
{
    [JsonPropertyName("items")]
    public IReadOnlyList<DnsExpiringItem> List { get; init; }
}