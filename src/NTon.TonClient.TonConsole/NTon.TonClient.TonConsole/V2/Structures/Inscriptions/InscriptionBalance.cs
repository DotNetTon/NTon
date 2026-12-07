using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account inscription.
/// </summary>
/// <remarks>Schema name: #/components/schemas/InscriptionBalance</remarks>
public readonly record struct InscriptionBalance
{
    [JsonPropertyName("balance")]
    public Coins Balance { get; init; }

    [JsonPropertyName("decimals")]
    public int Decimals { get; init; }

    [JsonPropertyName("ticker")]
    public string Ticker { get; init; }

    [JsonPropertyName("type")]
    public InscriptionType Type { get; init; }
}