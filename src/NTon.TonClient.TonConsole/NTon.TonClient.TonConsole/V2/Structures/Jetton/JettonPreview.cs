using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonPreview</remarks>
public readonly record struct JettonPreview
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("custom_payload_api_uri")]
    public string? CustomPayloadApiUri { get; init; }

    [JsonPropertyName("decimals")]
    public int Decimals { get; init; }

    [JsonPropertyName("image")]
    public string Image { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    [JsonPropertyName("score")]
    public int Score { get; init; }

    [JsonPropertyName("symbol")]
    public string Symbol { get; init; }

    [JsonPropertyName("verification")]
    public JettonVerificationType Verification { get; init; }
}