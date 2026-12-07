using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ElectionsRecoverStakeAction</remarks>
public readonly record struct ElectionsRecoverStakeAction
{
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    [JsonPropertyName("staker")]
    public TonApiAccountAddress Staker { get; init; }
}