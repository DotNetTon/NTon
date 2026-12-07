using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/NftItemTransferAction</remarks>
public readonly record struct NftItemTransferAction
{
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonPropertyName("encrypted_comment")]
    public TonApiEncryptedComment? EncryptedComment { get; init; }

    [JsonPropertyName("nft")]
    public string Nft { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("payload")]
    public ByteArray Payload { get; init; }

    [JsonPropertyName("recipient")]
    public TonApiAccountAddress? Recipient { get; init; }

    [JsonPropertyName("refund")]
    public TonApiRefund? Refund { get; init; }

    [JsonPropertyName("sender")]
    public TonApiAccountAddress? Sender { get; init; }
}