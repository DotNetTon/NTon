using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.VarInteger;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.V2;

public readonly record struct RawFullAccountState
{
    [JsonPropertyName("balance")]
    public Grams Balance { get; init; }

    /// <inheritdoc cref="ExtraCurrencyCollection"/>
    [JsonPropertyName("extra_currencies")]
    public List<KeyValuePair<uint, VarUInt32>> ExtraCurrencies { get; init; }

    [JsonPropertyName("last_transaction_id")]
    public TransactionIdent LastTransactionId { get; init; }

    [JsonPropertyName("block_id")]
    public TonNodeBlockIdExt BlockId { get; init; }

    /// <summary>
    /// The <see cref="StateInit.Code"/> of account.
    /// </summary>
    [JsonPropertyName("code")]
    public ByteArray Code { get; init; }

    /// <summary>
    /// The <see cref="StateInit.Data"/> of account.
    /// </summary>
    [JsonPropertyName("data")]
    public ByteArray Data { get; init; }

    [JsonPropertyName("frozen_hash")]
    public Hash? FrozenHash { get; init; }

    [JsonPropertyName("sync_utime")]
    public uint SyncUTime { get; init; }

    [JsonPropertyName("state")]
    public TonCenterAccountState State { get; init; }

    [JsonPropertyName("suspended")]
    public bool Suspended { get; init; }
}