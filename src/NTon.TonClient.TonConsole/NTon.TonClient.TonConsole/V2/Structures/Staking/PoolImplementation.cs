using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/PoolImplementation</remarks>
public readonly record struct PoolImplementation
{
    [JsonPropertyName("description")]
    public string Description { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    [JsonPropertyName("socials")]
    public IReadOnlyList<string> Socials { get; init; }

    [JsonPropertyName("url")]
    public string Url { get; init; }
}