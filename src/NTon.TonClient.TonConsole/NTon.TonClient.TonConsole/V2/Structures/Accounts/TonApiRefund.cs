using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Refund</remarks>
public readonly record struct TonApiRefund
{
    [JsonPropertyName("type")]
    public TonApiRefundType Type { get; init; }

    [JsonPropertyName("origin")]
    public Address Origin { get; init; }
}