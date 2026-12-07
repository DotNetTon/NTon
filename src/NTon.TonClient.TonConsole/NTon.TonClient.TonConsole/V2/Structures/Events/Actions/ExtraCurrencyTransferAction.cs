using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ExtraCurrencyTransferAction</remarks>
public readonly record struct ExtraCurrencyTransferAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("currency")]
    public EcPreview Currency { get; init; }

    [JsonPropertyName("encrypted_comment")]
    public TonApiEncryptedComment? EncryptedComment { get; init; }

    [JsonPropertyName("recipient")]
    public TonApiAccountAddress Recipient { get; init; }

    [JsonPropertyName("sender")]
    public TonApiAccountAddress Sender { get; init; }
}