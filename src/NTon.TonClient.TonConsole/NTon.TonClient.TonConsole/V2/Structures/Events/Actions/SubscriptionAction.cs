using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/SubscriptionAction</remarks>
public readonly record struct SubscriptionAction
{
    [JsonPropertyName("amount")]
    public Grams Amount { get; init; }

    [JsonPropertyName("beneficiary")]
    public TonApiAccountAddress Beneficiary { get; init; }

    [JsonPropertyName("initial")]
    public bool Initial { get; init; }

    [JsonPropertyName("subscriber")]
    public TonApiAccountAddress Subscriber { get; init; }

    [JsonPropertyName("subscription")]
    public Address Subscription { get; init; }
}