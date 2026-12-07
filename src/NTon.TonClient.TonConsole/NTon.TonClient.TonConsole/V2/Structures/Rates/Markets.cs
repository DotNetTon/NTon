using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A markets list.
/// </summary>
internal readonly struct Markets
{
    [JsonPropertyName("markets")]
    public IReadOnlyList<MarketTonRates> List { get; init; }
}