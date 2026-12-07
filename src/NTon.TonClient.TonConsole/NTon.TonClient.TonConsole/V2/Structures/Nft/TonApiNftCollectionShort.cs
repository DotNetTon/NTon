using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiNftCollectionShort
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("description")]
    public string Description { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }
}