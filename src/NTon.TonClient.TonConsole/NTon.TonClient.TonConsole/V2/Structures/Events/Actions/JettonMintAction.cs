using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonMintAction</remarks>
public readonly record struct JettonMintAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("jetton")]
    public JettonPreview Jetton { get; init; }

    [JsonPropertyName("recipient")]
    public TonApiAccountAddress Recipient { get; init; }

    [JsonPropertyName("recipients_wallet")]
    public Address RecipientsWallet { get; init; }
}