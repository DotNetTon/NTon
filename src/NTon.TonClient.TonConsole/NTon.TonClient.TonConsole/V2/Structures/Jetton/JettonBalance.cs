using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A Jetton balance.
/// </summary>
/// <remarks>Schema name: #/components/schemas/JettonBalance</remarks>
public readonly record struct JettonBalance
{
    [JsonPropertyName("balance")]
    public Coins Balance { get; init; }

    [JsonPropertyName("price")]
    public TokenRates Price { get; init; }

    [JsonPropertyName("wallet_address")]
    public TonApiAccountAddress WalletAddress { get; init; }

    [JsonPropertyName("jetton")]
    public JettonPreview Jetton { get; init; }

    [JsonPropertyName("extensions")]
    public IReadOnlyList<string> Extensions { get; init; }

    [JsonPropertyName("lock")]
    public JettonLock Lock { get; init; }
}