using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// This is the most common type of transaction, and it fulfills most developers' needs.
/// Transactions of this type have exactly one incoming message and can create several outgoing messages.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#ordinary"/>
[TLBSchema("trans_ord$0000 " +
    "credit_first:Bool " +
    "storage_ph:(Maybe TrStoragePhase) " +
    "credit_ph:(Maybe TrCreditPhase) " +
    "compute_ph:TrComputePhase " +
    "action:(Maybe ^TrActionPhase) " +
    "aborted:Bool " +
    "bounce:(Maybe TrBouncePhase) " +
    "destroyed:Bool " +
    "= TransactionDescr"
)]
public record OrdinaryTransaction : TransactionDescription
{
    /// <summary>
    /// A flag that correlates with bounce flag of an incoming message.
    /// <para>credit_first = !bounce</para>
    /// </summary>
    [JsonPropertyName("credit_first")]
    public bool CreditFirst { get; init; }

    /// <inheritdoc cref="TrStoragePhase"/>
    [JsonPropertyName("storage_ph")]
    public TrStoragePhase? StoragePhase { get; init; }

    /// <inheritdoc cref="TrCreditPhase"/>
    [JsonPropertyName("credit_ph")]
    public TrCreditPhase? CreditPhase { get; init; }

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

    /// <inheritdoc cref="TrBouncePhase"/>
    [JsonPropertyName("bounce")]
    public TrBouncePhase? Bounce { get; init; }

    /// <summary>
    /// Indicates whether the account was destroyed during the execution.
    /// </summary>
    [JsonPropertyName("destroyed")]
    public bool Destroyed { get; init; }

    /// <inheritdoc/>
    public OrdinaryTransaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal OrdinaryTransaction(ref CellSlice slice) : base(ref slice)
    {
        CreditFirst = slice.LoadBit();
        StoragePhase = slice.LoadMaybe<TrStoragePhase>();
        CreditPhase = slice.LoadMaybe<TrCreditPhase>();
        ComputePhase = slice.Load<TrComputePhase>();
        Action = slice.LoadMaybeRef<TrActionPhase>();
        Aborted = slice.LoadBit();
        Bounce = slice.LoadMaybe<TrBouncePhase>();
        Destroyed = slice.LoadBit();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0x00, 4); // trans_ord$0000
        builder.StoreBit(CreditFirst);
        builder.StoreMaybe(StoragePhase);
        builder.StoreMaybe(CreditPhase);
        builder.StoreSchema(ComputePhase);
        builder.StoreMaybeRef(Action);
        builder.StoreBit(Aborted);
        builder.StoreMaybe(Bounce);
        builder.StoreBit(Destroyed);
    }
}