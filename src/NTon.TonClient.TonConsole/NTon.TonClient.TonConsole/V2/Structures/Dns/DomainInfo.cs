using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A domain info.
/// </summary>
/// <remarks>Schema name: #/components/schemas/DomainInfo</remarks>
public readonly record struct DomainInfo
{
    /// <summary>
    /// Date of expiring.
    /// Optional, not all domain in TON has expiration date.
    /// </summary>
    [JsonPropertyName("expiring_at")]
    public uint? ExpiringAt { get; init; }

    [JsonPropertyName("item")]
    public TonApiNftItem? Item { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }
}