using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="TrCreditPhase"/>
/// <remarks>Schema name: #/components/schemas/CreditPhase</remarks>
public readonly record struct CreditPhase
{
    /// <inheritdoc cref="TrCreditPhase.Credit"/>
    [JsonPropertyName("credit")]
    public Grams Credit { get; init; }

    /// <inheritdoc cref="TrCreditPhase.DueFeesCollected"/>
    [JsonPropertyName("fees_collected")]
    public Grams FeesCollected { get; init; }
}