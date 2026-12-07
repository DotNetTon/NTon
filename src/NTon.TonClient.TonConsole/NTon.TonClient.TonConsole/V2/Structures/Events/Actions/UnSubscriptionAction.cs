using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/UnSubscriptionAction</remarks>
public readonly record struct UnSubscriptionAction
{
    [JsonPropertyName("beneficiary")]
    public TonApiAccountAddress Beneficiary { get; init; }

    [JsonPropertyName("subscriber")]
    public TonApiAccountAddress Subscriber { get; init; }

    [JsonPropertyName("subscription")]
    public Address Subscription { get; init; }
}