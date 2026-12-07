using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Price</remarks>
public readonly record struct TonApiPrice
{
    [JsonPropertyName("token_name")]
    public string TokenName { get; init; }

    [JsonPropertyName("value")]
    public Coins Value { get; init; }
}