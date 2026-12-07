using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

internal readonly struct AccountDiff
{
    [JsonPropertyName("balance_change")]
    public Grams BalanceChange { get; init; }
}