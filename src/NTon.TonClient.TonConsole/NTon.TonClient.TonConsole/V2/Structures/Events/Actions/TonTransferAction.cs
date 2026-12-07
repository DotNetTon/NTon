using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/TonTransferAction</remarks>
public readonly record struct TonTransferAction
{
    [JsonPropertyName("amount")]
    public Grams Amount { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("encrypted_comment")]
    public TonApiEncryptedComment? EncryptedComment { get; init; }

    [JsonPropertyName("recipient")]
    public TonApiAccountAddress Recipient { get; init; }

    [JsonPropertyName("refund")]
    public TonApiRefund? Refund { get; init; }

    [JsonPropertyName("sender")]
    public TonApiAccountAddress Sender { get; init; }
}