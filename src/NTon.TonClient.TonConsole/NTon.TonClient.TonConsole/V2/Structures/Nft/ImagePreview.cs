using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ImagePreview</remarks>
public readonly record struct ImagePreview
{
    [JsonPropertyName("resolution")]
    public string Resolution { get; init; }

    [JsonPropertyName("url")]
    public string Url { get; init; }
}