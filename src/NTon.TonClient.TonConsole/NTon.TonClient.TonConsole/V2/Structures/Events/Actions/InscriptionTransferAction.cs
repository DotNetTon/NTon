using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/InscriptionTransferAction</remarks>
public readonly record struct InscriptionTransferAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("decimals")]
    public int Decimals { get; init; }

    [JsonPropertyName("recipient")]
    public TonApiAccountAddress Recipient { get; init; }

    [JsonPropertyName("sender")]
    public TonApiAccountAddress Sender { get; init; }

    [JsonPropertyName("ticker")]
    public string Ticker { get; init; }

    [JsonPropertyName("type")]
    public InscriptionType Type { get; init; }
}