using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A Jetton holder.
/// </summary>
public readonly record struct JettonHolder
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("balance")]
    public Coins Balance { get; init; }

    [JsonPropertyName("owner")]
    public TonApiAccountAddress Owner { get; init; }
}