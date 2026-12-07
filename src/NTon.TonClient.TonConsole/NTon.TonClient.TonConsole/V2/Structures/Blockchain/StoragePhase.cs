using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Transactions;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="TrStoragePhase"/>
/// <remarks>Schema name: #/components/schemas/StoragePhase</remarks>
public readonly record struct StoragePhase
{
    /// <inheritdoc cref="TrStoragePhase.StorageFeesCollected"/>
    [JsonPropertyName("fees_collected")]
    public Grams FeesCollected { get; init; }

    /// <inheritdoc cref="TrStoragePhase.StorageFeesDue"/>
    [JsonPropertyName("fees_due")]
    public Grams? FeesDue { get; init; }

    /// <inheritdoc cref="TrStoragePhase.StatusChange"/>
    [JsonPropertyName("status_change")]
    public AccStatusChange StatusChange { get; init; }
}