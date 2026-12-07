using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A token rates.
/// </summary>
/// <remarks>Schema name: #/components/schemas/TokenRates</remarks>
public readonly record struct TokenRates
{
    [JsonPropertyName("prices")]
    public IReadOnlyDictionary<string, decimal> Prices { get; init; }

    [JsonPropertyName("diff_24h")]
    public IReadOnlyDictionary<string, string> Diff_24h { get; init; }

    [JsonPropertyName("diff_7d")]
    public IReadOnlyDictionary<string, string> Diff_7d { get; init; }

    [JsonPropertyName("diff_30d")]
    public IReadOnlyDictionary<string, string> Diff_30d { get; init; }
}