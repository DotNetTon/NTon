using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonBurnAction</remarks>
public readonly record struct JettonBurnAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("jetton")]
    public JettonPreview Jetton { get; init; }

    [JsonPropertyName("sender")]
    public TonApiAccountAddress Sender { get; init; }

    [JsonPropertyName("senders_wallet")]
    public Address SendersWallet { get; init; }
}