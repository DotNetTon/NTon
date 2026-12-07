using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Risk specifies assets that could be lost if a message would be sent to a malicious smart contract.
/// It makes sense to understand the risk BEFORE sending a message to the blockchain.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Risk</remarks>
public readonly record struct Risk
{
    [JsonPropertyName("jettons")]
    public IReadOnlyList<JettonQuantity> Jettons { get; init; }

    [JsonPropertyName("nfts")]
    public IReadOnlyList<TonApiNftItem> Nfts { get; init; }

    [JsonPropertyName("ton")]
    public Grams Ton { get; init; }

    [JsonPropertyName("transfer_all_remaining_balance")]
    public bool TransferAllRemainingBalance { get; init; }
}