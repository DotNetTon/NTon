using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An inscription op template.
/// </summary>
public readonly record struct InscriptionOpTemplate
{
    [JsonPropertyName("comment")]
    public string Comment { get; init; }

    [JsonPropertyName("destination")]
    public Address Destination { get; init; }
}