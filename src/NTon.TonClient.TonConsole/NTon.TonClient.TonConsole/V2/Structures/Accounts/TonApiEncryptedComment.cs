using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/EncryptedComment</remarks>
public readonly record struct TonApiEncryptedComment
{
    [JsonPropertyName("encryption_type")]
    public string EncryptionType { get; init; }

    [JsonPropertyName("cipher_text")]
    public string CipherText { get; init; }
}