using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A markets rates.
/// </summary>
/// <remarks>Schema name: #/components/schemas/MarketTonRates</remarks>
public readonly record struct MarketTonRates
{
    [JsonPropertyName("last_date_update")]
    public uint LastDateUpdate { get; init; }

    [JsonPropertyName("market")]
    public string Market { get; init; }

    [JsonPropertyName("usd_price")]
    public decimal USDPrice { get; init; }
}