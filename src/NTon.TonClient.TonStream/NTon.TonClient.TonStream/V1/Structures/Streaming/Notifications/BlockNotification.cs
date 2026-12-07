using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Transactions;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonStream.V1;

/// <summary>
/// Represents a notification that contains a new block in the network.
/// </summary>
public readonly struct BlockNotification
{
    /// <summary>
    /// The extended block identifier.
    /// TL schema 'tonNode.blockIdExt' in <see href="https://github.com/ton-blockchain/ton/blob/master/tl/generate/scheme/ton_api.tl">ton_api.tl</see>.
    /// </summary>
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    /// <summary>
    /// The block header.
    /// TL-B schema 'BlockInfo' in <see href="https://github.com/ton-blockchain/ton/blob/master/crypto/block/block.tlb">block.tlb</see>.
    /// It's field isn't null if <see cref="BlockSubscriptionParams.IncludeBlockHeader"/> set to <c>true</c>.
    /// </summary>
    [JsonPropertyName("header")]
    public BlockInfo? Header { get; init; }

    /// <summary>
    /// The list of processed transaction in the block ordered by <see cref="Transaction.Lt"/> in ascending order.
    /// Key - a hash of a transaction,
    /// value - TL-B schema 'Transaction' in <see href="https://github.com/ton-blockchain/ton/blob/master/crypto/block/block.tlb">block.tlb</see>.
    /// It's field isn't null if <see cref="BlockSubscriptionParams.IncludeTransactions"/> set to <c>true</c>.
    /// </summary>
    [JsonPropertyName("transactions")]
    public IReadOnlyDictionary<Hash, Transaction>? Transactions { get; init; }

    /// <summary>
    /// The list of modified account states in the block.
    /// Key - a hash of an account (a part of an account address),
    /// value - TL-B schema 'ShardAccount' in <see href="https://github.com/ton-blockchain/ton/blob/master/crypto/block/block.tlb">block.tlb</see>.
    /// It's field isn't null if <see cref="BlockSubscriptionParams.IncludeAccountStates"/> set to <c>true</c>.
    /// </summary>
    [JsonPropertyName("account_states")]
    public IReadOnlyDictionary<Hash, ShardAccount>? AccountStates { get; init; }
}