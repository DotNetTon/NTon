using System.Text.Json.Serialization;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Transactions;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonStream.V1;

/// <summary>
/// Represents a notification that contains an account update.
/// </summary>
public readonly struct AccountNotification
{
    /// <summary>
    /// The extended block identifier.
    /// TL schema 'tonNode.blockIdExt' in <see href="https://github.com/ton-blockchain/ton/blob/master/tl/generate/scheme/ton_api.tl">ton_api.tl</see>.
    /// </summary>
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    /// <summary>
    /// The list of accounts that have processed transactions in the block.
    /// Key - a hash of an account (a part of an account address),
    /// value - a data of an account.
    /// </summary>
    [JsonPropertyName("accounts")]
    public IReadOnlyDictionary<Hash, Data> Accounts { get; init; }

    /// <summary>
    /// The data of an account.
    /// </summary>
    public readonly struct Data
    {
        /// <summary>
        /// The modified account state in the block.
        /// TL-B schema 'ShardAccount' in <see href="https://github.com/ton-blockchain/ton/blob/master/crypto/block/block.tlb">block.tlb</see>.
        /// It's field isn't null if <see cref="AccountSubscriptionParams.IncludeAccountStates"/> set to <c>true</c>.
        /// </summary>
        [JsonPropertyName("state")]
        public ShardAccount? State { get; init; }

        /// <summary>
        /// The list of processed transaction on the account in the block ordered by <see cref="Transaction.Lt"/> in ascending order.
        /// Key - a hash of a transaction,
        /// value - TL-B schema 'Transaction' in <see href="https://github.com/ton-blockchain/ton/blob/master/crypto/block/block.tlb">block.tlb</see>.
        /// It's field isn't null if <see cref="AccountSubscriptionParams.IncludeTransactions"/> set to <c>true</c>.
        /// </summary>
        [JsonPropertyName("transactions")]
        public IReadOnlyDictionary<Hash, Transaction>? Transactions { get; init; }
    }
}