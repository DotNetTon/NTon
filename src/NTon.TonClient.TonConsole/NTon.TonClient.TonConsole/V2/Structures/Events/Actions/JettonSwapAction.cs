using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonSwapAction</remarks>
public readonly record struct JettonSwapAction
{
    [JsonPropertyName("amount_in")]
    public Coins AmountIn { get; init; }

    [JsonPropertyName("amount_out")]
    public Coins AmountOut { get; init; }

    [JsonPropertyName("dex")]
    public TonApiDexType Dex { get; init; }

    [JsonPropertyName("jetton_master_in")]
    public JettonPreview? JettonMasterIn { get; init; }

    [JsonPropertyName("jetton_master_out")]
    public JettonPreview? JettonMasterOut { get; init; }

    [JsonPropertyName("router")]
    public TonApiAccountAddress Router { get; init; }

    [JsonPropertyName("ton_in")]
    public Grams? TonIn { get; init; }

    [JsonPropertyName("ton_out")]
    public Grams? TonOut { get; init; }

    [JsonPropertyName("user_wallet")]
    public TonApiAccountAddress UserWallet { get; init; }
}