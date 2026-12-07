using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The Lite Server service provides access to raw data from the blockchain,
/// offering a streamlined and efficient way to interact with the blockchain’s lower-level functionalities.
/// This service is ideal for developers and advanced users who need direct access to the blockchain’s state, blocks, and transactions.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/lite-server"/>
public class LiteServerApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "liteserver";

    /// <summary>
    /// Get masterchain info.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the masterchain info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawMasterchainInfo"/>
    public Task<TonApiMasterchainInfo> MasterchainInfo(CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiMasterchainInfo>("get_masterchain_info", cancellationToken: cancellationToken);

    /// <summary>
    /// Get masterchain info ext.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the masterchain info ext.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawMasterchainInfoExt"/>
    public Task<TonApiMasterchainInfoExt> MasterchainInfoExt(
        MasterchainInfoExtMode mode = MasterchainInfoExtMode.None,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiMasterchainInfoExt>(
            $"get_masterchain_info_ext?mode={(uint)mode}",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get LiteServer time.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the LiteServer time.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawTime"/>
    public async Task<uint> Time(CancellationToken cancellationToken = default)
    {
        LiteServerTime response = await GetJsonAsync<LiteServerTime>(
            "get_time",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Time;
    }

    /// <summary>
    /// Get blockchain block.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain block.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawBlockchainBlock"/>
    public async Task<Block> Block(IBlockIdExt blockId, CancellationToken cancellationToken = default)
    {
        LiteServerBlockData response = await GetJsonAsync<LiteServerBlockData>(
            $"get_block/{blockId.ToApiId(true)}",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Data.RootCells[0].Load<Block>();
    }

    /// <summary>
    /// Get blockchain block state.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain block state.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawBlockchainBlockState"/>
    public Task<BlockchainBlockState> BlockState(
        IBlockIdExt blockId,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<BlockchainBlockState>(
            $"get_state/{blockId.ToApiId(true)}",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get blockchain block header.
    /// </summary>
    /// <param name="request"><inheritdoc cref="BlockHeaderRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain block header.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawBlockchainBlockHeader"/>
    public Task<TonApiBlockHeader> BlockHeader(
        BlockHeaderRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiBlockHeader>(
            $"get_block_header/{request.BlockId.ToApiId(true)}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Send raw message to blockchain.
    /// </summary>
    /// <param name="boc">The <see cref="BoC">BoC</see> with raw <see cref="IMessage">message</see> to send.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the code of sending result.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-sendRawMessage"/>
    public async Task<int> SendMessage(BoC boc, CancellationToken cancellationToken = default)
    {
        LiteServerSendMessageResult response = await PostJsonAsync<LiteServerSendMessageResult>(
            "send_message",
            new LiteServerSendMessageRequest { Body = boc },
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Code;
    }

    /// <param name="message">The message to send.</param>
    /// <inheritdoc cref="SendMessage(BoC, CancellationToken)"/>
    public Task<int> SendMessage(Message message, CancellationToken cancellationToken = default)
        => SendMessage(message.ToCell().ToBoC(), cancellationToken);

    /// <summary>
    /// Get account state.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountStateRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account state.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawAccountState"/>
    public Task<RawAccountState> AccountState(
        AccountStateRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<RawAccountState>(
            $"get_account_state/{request.Address.ToFriendlyString()}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get shard info.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ShardInfoRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the shard info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawShardInfo"/>
    public Task<TonApiShardInfo> ShardInfo(
        ShardInfoRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiShardInfo>(
            $"get_shard_info/{request.BlockId.ToApiId(true)}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get all shards info.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the all shards info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getAllRawShardsInfo"/>
    public Task<TonApiShardsInfo> ShardsInfo(
        IBlockIdExt blockId,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiShardsInfo>(
            $"get_all_shards_info/{blockId.ToApiId(true)}",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get account transactions.
    /// </summary>
    /// <param name="request"><inheritdoc cref="TransactionsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account transactions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawTransactions"/>
    public Task<TonApiAccountTransactions> AccountTransactions(
        TransactionsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiAccountTransactions>(
            $"get_transactions/{request.Address.ToFriendlyString()}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get block transactions.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ListBlockTransactionsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the block transactions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawListBlockTransactions"/>
    public Task<TonApiBlockTransaction> ListBlockTransactions(
        ListBlockTransactionsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiBlockTransaction>(
            $"list_block_transactions/{request.BlockId.ToApiId(true)}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get block proof.
    /// </summary>
    /// <param name="request"><inheritdoc cref="BlockProofRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the block proof.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawBlockProof"/>
    public Task<TonApiBlockProof> BlockProof(
        BlockProofRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiBlockProof>(
            "get_block_proof",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get blockchain config.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ConfigAllRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain config.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawConfig"/>
    public Task<TonApiConfigAll> ConfigAll(
        ConfigAllRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiConfigAll>(
            $"get_config_all/{request.BlockId.ToApiId(true)}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get shard block proof.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the shard block proof.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getRawShardBlockProof"/>
    public Task<TonApiShardBlockProof> ShardBlockProof(
        IBlockIdExt blockId,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<TonApiShardBlockProof>(
            $"get_shard_block_proof/{blockId.ToApiId(true)}",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get out msg queue sizes.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the out msg queue sizes.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Lite%20Server-getOutMsgQueueSizes"/>
    public Task<TonApiOutMsgQueueSizes> OutMsgQueueSizes(CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiOutMsgQueueSizes>("get_out_msg_queue_sizes", cancellationToken: cancellationToken);
}