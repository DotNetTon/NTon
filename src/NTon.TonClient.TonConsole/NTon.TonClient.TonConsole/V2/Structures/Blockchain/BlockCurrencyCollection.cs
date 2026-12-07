using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.VarInteger;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="CurrencyCollection"/>
/// <remarks>Schema name: #/components/schemas/BlockCurrencyCollection</remarks>
public readonly record struct BlockCurrencyCollection
{
    /// <inheritdoc cref="CurrencyCollection.Grams"/>
    [JsonPropertyName("grams")]
    public Grams Grams { get; init; }

    /// <inheritdoc cref="CurrencyCollection.Other"/>
    [JsonPropertyName("other")]
    public IReadOnlyList<OtherValue> Other { get; init; }
    public readonly record struct OtherValue
    {
        [JsonPropertyName("id")]
        public uint Id { get; init; }

        [JsonPropertyName("value")]
        public VarUInt32 Value { get; init; }
    }
}