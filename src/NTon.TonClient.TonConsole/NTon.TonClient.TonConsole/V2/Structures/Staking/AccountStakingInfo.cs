using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/AccountStakingInfo</remarks>
public readonly record struct AccountStakingInfo
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("pending_deposit")]
    public Coins PendingDeposit { get; init; }

    [JsonPropertyName("pending_withdraw")]
    public Coins PendingWithdraw { get; init; }

    [JsonPropertyName("pool")]
    public Address Pool { get; init; }

    [JsonPropertyName("ready_withdraw")]
    public Coins ReadyWithdraw { get; init; }
}