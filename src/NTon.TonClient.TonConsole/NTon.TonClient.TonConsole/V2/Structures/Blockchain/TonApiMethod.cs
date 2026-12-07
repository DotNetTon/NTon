using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A blockchain account inspect.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Method</remarks>
public readonly record struct TonApiMethod
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("method")]
    public string Method { get; init; }
}