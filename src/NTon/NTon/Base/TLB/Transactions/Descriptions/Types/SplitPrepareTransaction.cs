using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Split transactions are initiated on large smart contracts that need to be divided under high load.
/// The contract should support this transaction type and manage the splitting process to balance the load.
/// <para>
/// Split Prepare transactions are initiated when a smart contract needs to be split.
/// The smart contract should generate the state for a new instance of itself to be deployed.
/// </para>
/// <remarks>This type of transaction is currently not in use. Information about this process is limited.</remarks>
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#split-prepare"/>
[TLBSchema("trans_split_prepare$0100 " +
    "split_info:SplitMergeInfo " +
    "storage_ph:(Maybe TrStoragePhase) " +
    "compute_ph:TrComputePhase " +
    "action:(Maybe ^TrActionPhase) " +
    "aborted:Bool " +
    "destroyed:Bool " +
    "= TransactionDescr"
)]
public record SplitPrepareTransaction : TransactionDescription
{
    /// <inheritdoc cref="SplitMergeInfo"/>
    [JsonPropertyName("split_info")]
    public required SplitMergeInfo SplitInfo { get; init; }

    /// <inheritdoc cref="TrStoragePhase"/>
    [JsonPropertyName("storage_ph")]
    public required TrStoragePhase? StoragePhase { get; init; }

    /// <inheritdoc cref="TrComputePhase"/>
    [JsonPropertyName("compute_ph")]
    public required TrComputePhase ComputePhase { get; init; }

    /// <inheritdoc cref="TrActionPhase"/>
    [JsonPropertyName("action")]
    public TrActionPhase? Action { get; init; }

    [JsonPropertyName("aborted")]
    public bool Aborted { get; init; }

    [JsonPropertyName("destroyed")]
    public bool Destroyed { get; init; }

    /// <inheritdoc/>
    public SplitPrepareTransaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal SplitPrepareTransaction(ref CellSlice slice) : base(ref slice)
    {
        SplitInfo = slice.Load<SplitMergeInfo>();
        StoragePhase = slice.LoadMaybe<TrStoragePhase>();
        ComputePhase = slice.Load<TrComputePhase>();
        Action = slice.LoadMaybeRef<TrActionPhase>();
        Aborted = slice.LoadBit();
        Destroyed = slice.LoadBit();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b0100, 4); // trans_split_prepare$0100
        builder.StoreSchema(SplitInfo);
        builder.StoreMaybe(StoragePhase);
        builder.StoreSchema(ComputePhase);
        builder.StoreMaybeRef(Action);
        builder.StoreBit(Aborted);
        builder.StoreBit(Destroyed);
    }
}