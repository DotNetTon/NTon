using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Tick and Tock transactions are reserved for special system smart contracts that are required to be automatically invoked in each block.
/// Tick transactions are invoked at the beginning of each masterchain block, and Tock transactions are invoked at the end.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#tick-tock"/>
[TLBSchema("trans_tick_tock$001 " +
    "is_tock:Bool " +
    "storage_ph:TrStoragePhase " +
    "compute_ph:TrComputePhase " +
    "action:(Maybe ^TrActionPhase) " +
    "aborted:Bool " +
    "destroyed:Bool " +
    "= TransactionDescr"
)]
public record TickTockTransaction : TransactionDescription
{
    /// <summary>
    /// A flag indicating the type of transaction.
    /// Used to separate Tick and Tock transactions.
    /// </summary>
    [JsonPropertyName("is_tock")]
    public bool IsTock { get; init; }

    /// <inheritdoc cref="TrStoragePhase"/>
    [JsonPropertyName("storage_ph")]
    public required TrStoragePhase StoragePhase { get; init; }

    /// <inheritdoc cref="TrComputePhase"/>
    [JsonPropertyName("compute_ph")]
    public required TrComputePhase ComputePhase { get; init; }

    /// <inheritdoc cref="TrActionPhase"/>
    [JsonPropertyName("action")]
    public TrActionPhase? Action { get; init; }

    /// <summary>
    /// Indicates whether the transaction execution was aborted.
    /// </summary>
    [JsonPropertyName("aborted")]
    public bool Aborted { get; init; }

    /// <summary>
    /// Indicates whether the account was destroyed during the execution.
    /// </summary>
    [JsonPropertyName("destroyed")]
    public bool Destroyed { get; init; }

    /// <inheritdoc/>
    public TickTockTransaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal TickTockTransaction(ref CellSlice slice) : base(ref slice)
    {
        IsTock = slice.LoadBit();
        StoragePhase = new(ref slice);
        ComputePhase = slice.Load<TrComputePhase>();
        Action = slice.LoadMaybeRef<TrActionPhase>();
        Aborted = slice.LoadBit();
        Destroyed = slice.LoadBit();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b001, 3); // trans_tick_tock$001
        builder.StoreBit(IsTock);
        builder.StoreSchema(StoragePhase);
        builder.StoreSchema(ComputePhase);
        builder.StoreMaybeRef(Action);
        builder.StoreBit(Aborted);
        builder.StoreBit(Destroyed);
    }
}