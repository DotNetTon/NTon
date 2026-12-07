using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account subscription.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Subscription</remarks>
public readonly record struct Subscription
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("amount")]
    public Grams Amount { get; init; }

    [JsonPropertyName("beneficiary_address")]
    public Address BeneficiaryAddress { get; init; }

    [JsonPropertyName("failed_attempts")]
    public uint FailedAttempts { get; init; }

    [JsonPropertyName("last_payment_time")]
    public uint LastPaymentTime { get; init; }

    [JsonPropertyName("last_request_time")]
    public uint LastRequestTime { get; init; }

    [JsonPropertyName("period")]
    public uint Period { get; init; }

    [JsonPropertyName("start_time")]
    public uint StartTime { get; init; }

    [JsonPropertyName("subscription_id")]
    public ulong SubscriptionId { get; init; }

    [JsonPropertyName("timeout")]
    public uint Timeout { get; init; }

    [JsonPropertyName("wallet_address")]
    public Address WalletAddress { get; init; }
}