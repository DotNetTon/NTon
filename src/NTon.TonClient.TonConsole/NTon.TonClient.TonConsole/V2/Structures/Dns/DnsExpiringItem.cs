using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Account's expiring .ton DNS.
/// </summary>
public readonly record struct DnsExpiringItem
{
    [JsonPropertyName("dns_item")]
    public TonApiNftItem? DnsItem { get; init; }

    [JsonPropertyName("expiring_at")]
    public uint ExpiringAt { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }
}