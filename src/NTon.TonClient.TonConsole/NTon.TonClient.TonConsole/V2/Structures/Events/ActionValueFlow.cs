using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ValueFlow</remarks>
public readonly record struct ActionValueFlow
{
    [JsonPropertyName("account")]
    public TonApiAccountAddress Account { get; init; }

    [JsonPropertyName("fees")]
    public Grams Fees { get; init; }

    [JsonPropertyName("jettons")]
    public IReadOnlyList<Jetton>? Jettons { get; init; }

    [JsonConverter(typeof(ValueFlowCoinsConverter<Grams>))]
    [JsonPropertyName("ton")]
    public ValueFlowAmount<Grams> Ton { get; init; }
    public readonly record struct Jetton
    {
        [JsonPropertyName("account")]
        public TonApiAccountAddress Account { get; init; }

        [JsonPropertyName("jetton")]
        public JettonPreview Preview { get; init; }

        [JsonConverter(typeof(ValueFlowCoinsConverter<Coins>))]
        [JsonPropertyName("qty")]
        public ValueFlowAmount<Coins> Quantity { get; init; }
    }
}