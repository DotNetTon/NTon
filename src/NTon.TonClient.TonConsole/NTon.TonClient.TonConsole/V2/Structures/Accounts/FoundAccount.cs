using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A found account.
/// </summary>
public readonly record struct FoundAccount
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    [JsonPropertyName("preview")]
    public string Preview { get; init; }

    [JsonPropertyName("trust")]
    public TrustType Trust { get; init; }
}