using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An extra currency info.
/// </summary>
/// <remarks>Schema name: #/components/schemas/EcPreview</remarks>
public readonly record struct EcPreview
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("symbol")]
    public string Symbol { get; init; }

    [JsonPropertyName("decimals")]
    public int Decimals { get; init; }

    [JsonPropertyName("image")]
    public string Image { get; init; }
}