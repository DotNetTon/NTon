using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

internal readonly struct TokenRatesWrapper
{
    [JsonPropertyName("rates")]
    public IReadOnlyDictionary<string, TokenRates> List { get; init; }
}