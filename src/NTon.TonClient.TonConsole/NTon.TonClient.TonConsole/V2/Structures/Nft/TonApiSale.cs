using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Sale</remarks>
public readonly record struct TonApiSale
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("market")]
    public TonApiAccountAddress Market { get; init; }

    [JsonPropertyName("owner")]
    public TonApiAccountAddress? Owner { get; init; }

    [JsonPropertyName("price")]
    public TonApiPrice Price { get; init; }
}