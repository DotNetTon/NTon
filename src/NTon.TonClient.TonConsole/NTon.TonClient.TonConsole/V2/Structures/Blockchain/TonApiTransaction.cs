using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Transactions;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <inheritdoc cref="Transaction"/>
/// <remarks>Schema name: #/components/schemas/Transaction</remarks>
public readonly record struct TonApiTransaction
{
    [JsonPropertyName("aborted")]
    public bool Aborted { get; init; }

    [JsonPropertyName("account")]
    public TonApiAccountAddress Account { get; init; }

    /// <inheritdoc cref="V2.ActionPhase"/>
    [JsonPropertyName("action_phase")]
    public ActionPhase? ActionPhase { get; init; }

    [JsonConverter(typeof(BlockIdConverter))]
    [JsonPropertyName("block")]
    public TonNodeBlockId Block { get; init; }

    /// <inheritdoc cref="BouncePhaseType"/>
    [JsonPropertyName("bounce_phase")]
    public BouncePhaseType? BouncePhase { get; init; }

    /// <inheritdoc cref="V2.ComputePhase"/>
    [JsonPropertyName("compute_phase")]
    public ComputePhase? ComputePhase { get; init; }

    /// <inheritdoc cref="V2.CreditPhase"/>
    [JsonPropertyName("credit_phase")]
    public CreditPhase? CreditPhase { get; init; }

    [JsonPropertyName("destroyed")]
    public bool Destroyed { get; init; }

    [JsonPropertyName("end_balance")]
    public Grams EndBalance { get; init; }

    /// <inheritdoc cref="Transaction.EndStatus"/>
    [JsonPropertyName("end_status")]
    public TonApiAccountStatus EndStatus { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("hash")]
    public Hash Hash { get; init; }

    [JsonPropertyName("in_msg")]
    public TonApiMessage? InMsg { get; init; }

    /// <inheritdoc cref="Transaction.Lt"/>
    [JsonPropertyName("lt")]
    public ulong Lt { get; init; }

    /// <inheritdoc cref="Transaction.OriginalStatus"/>
    [JsonPropertyName("orig_status")]
    public TonApiAccountStatus OrigStatus { get; init; }

    /// <inheritdoc cref="Base.TLB.Transactions.OutMessages"/>
    [JsonPropertyName("out_msgs")]
    public IReadOnlyList<TonApiMessage> OutMessages { get; init; }

    /// <inheritdoc cref="Transaction.PrevTransactionHash"/>
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("prev_trans_hash")]
    public Hash? PrevTransHash { get; init; }

    /// <inheritdoc cref="Transaction.PrevTransactionLt"/>
    [JsonPropertyName("prev_trans_lt")]
    public ulong? PrevTransLt { get; init; }

    /// <summary>
    /// The <see cref="TLB.Cells.Bag.BoC">BoC</see> with raw transaction.
    /// </summary>
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("raw")]
    public ByteArray Raw { get; init; }

    /// <inheritdoc cref="Transaction.StateUpdate"/>
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("state_update_new")]
    public Hash StateUpdateNew { get; init; }

    /// <inheritdoc cref="Transaction.StateUpdate"/>
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("state_update_old")]
    public Hash StateUpdateOld { get; init; }

    /// <inheritdoc cref="V2.StoragePhase"/>
    [JsonPropertyName("storage_phase")]
    public StoragePhase? StoragePhase { get; init; }

    [JsonPropertyName("success")]
    public bool Success { get; init; }

    /// <inheritdoc cref="Transaction.TotalFees"/>
    [JsonPropertyName("total_fees")]
    public Grams TotalFees { get; init; }

    /// <inheritdoc cref="Transaction.Description"/>
    [JsonPropertyName("transaction_type")]
    public TonApiTransactionType TransactionType { get; init; }

    /// <inheritdoc cref="Transaction.Now"/>
    [JsonPropertyName("utime")]
    public uint UTime { get; init; }
}