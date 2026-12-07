using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonMetadata</remarks>
public readonly record struct JettonMetadata
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("catalogs")]
    public IReadOnlyList<string>? Catalogs { get; init; }

    [JsonPropertyName("custom_payload_api_uri")]
    public string? CustomPayloadApiUri { get; init; }

    [JsonPropertyName("decimals")]
    public int Decimals { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// This field currently returns a cached image URL (e.g., "https://cache.tonapi.io/images/jetton.jpg").
    /// In the future, this will be replaced with the original URL from the metadata.
    /// The cached image is already available in the `preview` field of `JettonInfo` and will remain there.
    /// </summary>
    [JsonPropertyName("image")]
    public string? Image { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    [JsonPropertyName("social")]
    public IReadOnlyList<string>? Social { get; init; }

    [JsonPropertyName("symbol")]
    public string Symbol { get; init; }

    [JsonPropertyName("websites")]
    public IReadOnlyList<string>? Websites { get; init; }
}