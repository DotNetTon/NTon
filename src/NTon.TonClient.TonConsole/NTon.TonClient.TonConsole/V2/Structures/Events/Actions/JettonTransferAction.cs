using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonTransferAction</remarks>
public readonly record struct JettonTransferAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("encrypted_comment")]
    public TonApiEncryptedComment? EncryptedComment { get; init; }

    [JsonPropertyName("jetton")]
    public JettonPreview Jetton { get; init; }

    [JsonPropertyName("recipient")]
    public TonApiAccountAddress? Recipient { get; init; }

    [JsonPropertyName("recipients_wallet")]
    public Address RecipientsWallet { get; init; }

    [JsonPropertyName("refund")]
    public TonApiRefund? Refund { get; init; }

    [JsonPropertyName("sender")]
    public TonApiAccountAddress? Sender { get; init; }

    [JsonPropertyName("senders_wallet")]
    public Address SendersWallet { get; init; }
}