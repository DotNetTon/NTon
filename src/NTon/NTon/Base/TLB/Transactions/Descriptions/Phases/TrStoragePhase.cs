using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Contains information about storage phase of a transaction execution.
/// <para>In this phase, storage fees accumulated by the contract due to the occupation of some space in the chain state are calculated.</para>
/// </summary>
/// <seealso href="https://docs.ton.org/learn/tvm-instructions/tvm-overview#transactions-and-phases"/>
[TLBSchema("tr_phase_storage$_ " +
    "storage_fees_collected:Grams " +
    "storage_fees_due:(Maybe Grams) " +
    "status_change:AccStatusChange " +
    "= TrStoragePhase"
)]
public record TrStoragePhase : TLBSchema, IDeserializableTLBSchema<TrStoragePhase>
{
    [JsonPropertyName("storage_fees_collected")]
    public Grams StorageFeesCollected { get; init; } = Grams.Zero;

    [JsonPropertyName("storage_fees_due")]
    public Grams? StorageFeesDue { get; init; }

    [JsonPropertyName("status_change")]
    public AccStatusChange StatusChange { get; init; }

    /// <inheritdoc/>
    public TrStoragePhase() { }

    /// <inheritdoc/>
    public TrStoragePhase(ref CellSlice slice) : base(ref slice)
    {
        StorageFeesCollected = new(ref slice);
        StorageFeesDue = slice.LoadMaybe<Grams>();
        StatusChange = slice.LoadAccStatusChange();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(StorageFeesCollected);
        builder.StoreMaybe(StorageFeesDue);
        builder.StoreAccStatusChange(StatusChange);
    }
    public static TrStoragePhase Deserialize(ref CellSlice slice) => new(ref slice);
}