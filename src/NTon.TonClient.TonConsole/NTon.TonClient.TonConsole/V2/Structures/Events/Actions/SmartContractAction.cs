using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/SmartContractAction</remarks>
public readonly record struct SmartContractAction
{
    [JsonPropertyName("contract")]
    public TonApiAccountAddress Contract { get; init; }

    [JsonPropertyName("executor")]
    public TonApiAccountAddress Executor { get; init; }

    [JsonPropertyName("operation")]
    public string Operation { get; init; }

    [JsonPropertyName("payload")]
    public string? Payload { get; init; }

    [JsonPropertyName("refund")]
    public TonApiRefund? Refund { get; init; }

    [JsonPropertyName("ton_attached")]
    public Grams TonAttached { get; init; }
}