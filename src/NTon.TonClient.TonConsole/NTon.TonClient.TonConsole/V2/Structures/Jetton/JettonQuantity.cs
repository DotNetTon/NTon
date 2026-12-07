using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonQuantity</remarks>
public readonly record struct JettonQuantity
{
    [JsonPropertyName("jetton")]
    public JettonPreview Jetton { get; init; }

    [JsonPropertyName("quantity")]
    public Coins Quantity { get; init; }

    [JsonPropertyName("wallet_address")]
    public TonApiAccountAddress WalletAddress { get; init; }
}