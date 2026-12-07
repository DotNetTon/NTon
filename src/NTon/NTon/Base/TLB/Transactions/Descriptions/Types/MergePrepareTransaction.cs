using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Merge transactions are initiated on large smart contracts that need to recombine after being split due to high load.
/// The contract should support this transaction type and manage the merging process to balance the load.
/// <para>
/// Merge Prepare transactions are initiated when two smart contracts need to be merged.
/// The smart contract should generate a message for another instance of itself to facilitate the merge.
/// </para>
/// <remarks>This type of transaction is currently not in use. Information about this process is limited.</remarks>
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#merge-prepare"/>
[TLBSchema("trans_merge_prepare$0110 " +
    "split_info:SplitMergeInfo " +
    "storage_ph:TrStoragePhase " +
    "aborted:Bool " +
    "= TransactionDescr"
)]
public record MergePrepareTransaction : TransactionDescription
{
    /// <inheritdoc cref="SplitMergeInfo"/>
    [JsonPropertyName("split_info")]
    public required SplitMergeInfo SplitInfo { get; init; }

    /// <inheritdoc cref="TrStoragePhase"/>
    [JsonPropertyName("storage_ph")]
    public TrStoragePhase? StoragePhase { get; init; }

    /// <summary>
    /// Indicates whether the transaction execution was aborted.
    /// </summary>
    [JsonPropertyName("aborted")]
    public bool Aborted { get; init; }

    /// <inheritdoc/>
    public MergePrepareTransaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MergePrepareTransaction(ref CellSlice slice) : base(ref slice)
    {
        SplitInfo = new(ref slice);
        StoragePhase = slice.LoadMaybe<TrStoragePhase>();
        Aborted = slice.LoadBit();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b0110, 4); // trans_merge_prepare$0110
        builder.StoreSchema(SplitInfo);
        builder.StoreMaybe(StoragePhase);
        builder.StoreBit(Aborted);
    }
}