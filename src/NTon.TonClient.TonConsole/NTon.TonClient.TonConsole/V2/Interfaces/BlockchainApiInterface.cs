using NTon.Base.TLB.Config;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// <para>The Blockchain service provides low-level access to the TON blockchain,
/// enabling retrieval of detailed information about blocks, transactions, accounts, and more.
/// These endpoints are essential for building tools that require deep blockchain data
/// and are critical for applications that interact closely with the TON blockchain.</para>
/// <para>TONAPI ensures that data retrieved from the blockchain is accurate and up-to-date by continuously
/// indexing the blockchain and maintaining a low-latency connection to the TON network.</para>
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/blockchain"/>
public class BlockchainApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "blockchain";

    /// <summary>
    /// Get reduced blockchain blocks data.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ReducedBlocksRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain reduced blocks.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getReducedBlockchainBlocks"/>
    public async Task<IReadOnlyList<ReducedBlock>> ReducedBlocks(
        ReducedBlocksRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ReducedBlocks response = await GetJsonAsync<ReducedBlocks>(
            "reduced/blocks",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get blockchain block data.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain block data.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainBlock"/>
    public Task<BlockchainBlock> Block(IBlockId blockId, CancellationToken cancellationToken = default)
        => GetJsonAsync<BlockchainBlock>($"blocks/{blockId.ToApiId(true)}", cancellationToken: cancellationToken);

    /// <summary>
    /// Get blockchain block shards.
    /// </summary>
    /// <param name="seqNo">The masterchain block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain block shards.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainMasterchainShards"/>
    public async Task<IReadOnlyList<BlockShard>> MasterchainShards(
        uint seqNo,
        CancellationToken cancellationToken = default
    )
    {
        BlockchainBlockShards response = await GetJsonAsync<BlockchainBlockShards>(
            $"masterchain/{seqNo}/shards",
            cancellationToken: cancellationToken
        );

        return response.List;
    }

    /// <summary>
    /// <para>Get all blocks in all shards and workchains between target and previous masterchain block according to shards last blocks snapshot in masterchain.</para>
    /// <para>We don't recommend to build your app around this method because it has problem with scalability and will work very slow in the future.</para>
    /// </summary>
    /// <param name="seqNo">The masterchain block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blocks.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainBlockTransactions"/>
    public async Task<IReadOnlyList<BlockchainBlock>> MasterchainBlocks(uint seqNo, CancellationToken cancellationToken = default)
    {
        BlockchainBlocks response = await GetJsonAsync<BlockchainBlocks>(
            $"masterchain/{seqNo}/blocks",
            cancellationToken: cancellationToken
        );

        return response.List;
    }

    /// <summary>
    /// <para>Get all transactions in all shards and workchains between target and previous masterchain block according to shards last blocks snapshot in masterchain.</para>
    /// <para>We don't recommend to build your app around this method because it has problem with scalability and will work very slow in the future.</para>
    /// </summary>
    /// <param name="seqNo">The masterchain block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the transactions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainMasterchainTransactions"/>
    public async Task<IReadOnlyList<TonApiTransaction>> MasterchainTransactions(uint seqNo, CancellationToken cancellationToken = default)
    {
        Transactions response = await GetJsonAsync<Transactions>(
            $"masterchain/{seqNo}/transactions",
            cancellationToken: cancellationToken
        );

        return response.List;
    }

    /// <summary>
    /// Get blockchain config from a specific block, if present.
    /// </summary>
    /// <param name="masterchainSeqNo">The masterchain key block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain config.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainConfigFromBlock"/>
    public async Task<ConfigParams> ConfigFromBlock(
        uint masterchainSeqNo,
        CancellationToken cancellationToken = default
    )
    {
        TonApiBlockchainConfig response = await GetJsonAsync<TonApiBlockchainConfig>(
            $"masterchain/{masterchainSeqNo}/config",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Params;
    }

    /// <summary>
    /// Get raw blockchain config from a specific block, if present.
    /// </summary>
    /// <param name="masterchainSeqNo">The masterchain key block seqno.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain config, represented as a JSON string.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getRawBlockchainConfigFromBlock"/>
    public Task<Stream> RawConfigFromBlock(uint masterchainSeqNo, CancellationToken cancellationToken = default)
        => GetStreamAsync($"masterchain/{masterchainSeqNo}/config/raw", cancellationToken: cancellationToken);

    /// <summary>
    /// Get transactions from block.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain block transactions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainBlockTransactions"/>
    public async Task<IReadOnlyList<TonApiTransaction>> BlockTransactions(
        IBlockId blockId,
        CancellationToken cancellationToken = default
    )
    {
        Transactions response = await GetJsonAsync<Transactions>(
            $"blocks/{blockId.ToApiId(true)}/transactions",
            cancellationToken: cancellationToken
        );

        return response.List;
    }

    /// <summary>
    /// Get transaction data.
    /// </summary>
    /// <param name="hash">The transaction hash.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain transaction.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainTransaction"/>
    public Task<TonApiTransaction> Transaction(Hash hash, CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiTransaction>($"transactions/{hash}", cancellationToken: cancellationToken);

    /// <summary>
    /// Get transaction data by message hash.
    /// </summary>
    /// <param name="hash">The message hash.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain transaction.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainTransactionByMessageHash"/>
    public Task<TonApiTransaction> TransactionByMessageHash(
        Hash hash,
        CancellationToken cancellationToken = default
    ) => GetJsonAsync<TonApiTransaction>($"messages/{hash}/transaction", cancellationToken: cancellationToken);

    /// <summary>
    /// Get blockchain validators.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of blockchain validators.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainValidators"/>
    public Task<TonApiValidators> Validators(CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiValidators>("validators", cancellationToken: cancellationToken);

    /// <summary>
    /// Get last known masterchain block.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the last known masterchain block.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainMasterchainHead"/>
    public Task<BlockchainBlock> MasterchainHead(CancellationToken cancellationToken = default)
        => GetJsonAsync<BlockchainBlock>("masterchain-head", cancellationToken: cancellationToken);

    /// <summary>
    /// Get low-level information about an account taken directly from the blockchain.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the low-level information about the account.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainRawAccount"/>
    public Task<BlockchainRawAccount> RawAccount(IAddress address, CancellationToken cancellationToken = default)
    {
        return GetJsonAsync<BlockchainRawAccount>(
            $"accounts/{address.ToFriendlyString()}",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get account transactions.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountTransactionsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account transactions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainAccountTransactions"/>
    public async Task<IReadOnlyList<TonApiTransaction>> AccountTransactions(
        AccountTransactionsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        Transactions response = await GetJsonAsync<Transactions>(
            request.GetData().ToUrlParams($"accounts/{request.Address.ToFriendlyString()}/transactions"),
            cancellationToken: cancellationToken
        );

        return response.List;
    }

    /// <summary>
    /// Execute GET method for account.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ExecGetMethodRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the method execution result.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-execGetMethodForBlockchainAccount"/>
    public Task<MethodExecutionResult> ExecGetMethod(
        ExecGetMethodRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<MethodExecutionResult>(
            $"accounts/{request.Address.ToFriendlyString()}/methods/{request.MethodName.HttpEscape()}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Send message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="BatchBoc" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-sendBlockchainMessage"/>
    public Task SendMessage(BatchBoc request, CancellationToken cancellationToken = default)
        => PostAsync("message", request, cancellationToken: cancellationToken);

    /// <summary>
    /// Get blockchain config.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain config.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getBlockchainConfig"/>
    public async Task<ConfigParams> Config(CancellationToken cancellationToken = default)
    {
        TonApiBlockchainConfig response = await GetJsonAsync<TonApiBlockchainConfig>(
            "config",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Params;
    }

    /// <summary>
    /// Get raw blockchain config.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain config, represented as a JSON string.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-getRawBlockchainConfig"/>
    public Task<Stream> RawConfig(CancellationToken cancellationToken = default)
        => GetStreamAsync("config/raw", cancellationToken: cancellationToken);

    /// <summary>
    /// Blockchain account inspect.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the blockchain account inspect.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Blockchain-blockchainAccountInspect"/>
    public Task<BlockchainAccountInspect> AccountInspect(
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<BlockchainAccountInspect>(
            $"accounts/{address.ToFriendlyString()}/inspect",
            cancellationToken: cancellationToken
        );
    }
}