using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Validator's participation in elections.
/// </summary>
/// <remarks>Schema name: #/components/schemas/WithdrawStakeAction</remarks>
public readonly record struct WithdrawStakeAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("implementation")]
    public PoolImplementationType Implementation { get; init; }

    [JsonPropertyName("pool")]
    public TonApiAccountAddress Pool { get; init; }

    [JsonPropertyName("staker")]
    public TonApiAccountAddress Staker { get; init; }
}