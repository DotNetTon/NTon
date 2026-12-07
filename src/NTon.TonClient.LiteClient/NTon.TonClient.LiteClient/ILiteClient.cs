using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Connections.Tcp;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient;

/// <summary>
/// Exposes a client to interact with lite servers.
/// </summary>
public interface ILiteClient : ITonClient
{
    /// <inheritdoc cref="IAdnlTcpClient"/>
    IAdnlTcpClient Client { get; }

    /// <summary>
    /// The timeout for a query execution.
    /// </summary>
    TimeSpan QueryTimeout { get; set; }

    /// <summary>
    /// Adds a Lite client <see cref="ILiteClientHook">hook</see> to this client.
    /// <para>Only one hook of a certain type can be added to the Lite client.</para>
    /// </summary>
    /// <param name="hook">The Lite client <see cref="ILiteClientHook">hook</see>.</param>
    /// <exception cref="ArgumentException"/>
    void AddHook(ILiteClientHook hook);

    /// <summary>
    /// Finds by type a Lite client <see cref="ILiteClientHook">hook</see> that was added to this client and then returns it.
    /// </summary>
    /// <typeparam name="T">The type of the Lite client <see cref="ILiteClientHook">hook</see> to find.</typeparam>
    /// <returns>The Lite client <see cref="ILiteClientHook">hook</see>.</returns>
    /// <exception cref="ArgumentException"/>
    T GetHook<T>() where T : ILiteClientHook;

    /// <summary>
    /// Tries to find by type a Lite client <see cref="ILiteClientHook">hook</see> that was added to this client and then returns it.
    /// </summary>
    /// <returns><see cref="bool">true</see> if the <see cref="ILiteClientHook">hook</see> exists in the Lite client; otherwise, <see cref="bool">false</see>.</returns>
    /// <inheritdoc cref="GetHook{T}"/>
    bool TryGetHook<T>([NotNullWhen(true)] out T? hook) where T : ILiteClientHook;

    /// <summary>
    /// Finds by type a Lite client <see cref="ILiteClientHook">hook</see> that was added to this client and then removes.
    /// </summary>
    /// <typeparam name="T">The type of the Lite client <see cref="ILiteClientHook">hook</see> to remove.</typeparam>
    void RemoveHook<T>() where T : ILiteClientHook;

    /// <summary>
    /// Requests the latest masterchain information.
    /// </summary>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the latest masterchain information.</returns>
    /// <seealso href="https://docs.ton.org/learn/overviews/ton-blockchain#masterchain-blockchain-of-blockchains"/>
    Task<MasterchainInfo> GetMasterchainInfo(IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests the latest extended masterchain information.
    /// </summary>
    /// <param name="request">The extended masterchain information request.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the latest extended masterchain information.</returns>
    /// <seealso href="https://docs.ton.org/learn/overviews/ton-blockchain#masterchain-blockchain-of-blockchains"/>
    Task<MasterchainInfoExt> GetMasterchainInfoExt(GetMasterchainInfoExt request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a time of the remote LiteServer.
    /// </summary>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the time of the remote LiteServer.</returns>
    Task<uint> GetTime(IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a version of the remote LiteServer.
    /// </summary>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the version of the remote LiteServer.</returns>
    Task<LiteServerVersion> GetVersion(IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests full data of a block.
    /// </summary>
    /// <param name="request">The full block data request.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the full block data.</returns>
    Task<Block> GetBlock(GetBlock request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a block state.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockState> GetState(GetState request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a header of a block.
    /// </summary>
    /// <param name="request">The block's header request.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the header of a block.</returns>
    Task<BlockHeader> GetBlockHeader(GetBlockHeader request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a message to blockchain.
    /// </summary>
    /// <param name="request">The send message request.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message sending status.</returns>
    Task<SendMsgStatus> SendMessage(SendMessage request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests an account state.
    /// </summary>
    /// <param name="request">The account state request.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account state.</returns>
    Task<AccountState> GetAccountState(GetAccountState request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a pruned account state.
    /// </summary>
    /// <param name="request">The pruned account state request.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the pruned account state.</returns>
    Task<AccountState> GetAccountStatePruned(GetAccountStatePrunned request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a GET method of the smart contract.
    /// </summary>
    /// <param name="request">The request to execute the GET method of the smart contract.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the result of executing the GET method.</returns>
    Task<RunMethodResult> RunSmcMethod(RunSmcMethod request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<ShardInfo> GetShardInfo(GetShardInfo request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<AllShardsInfo> GetAllShardsInfo(GetAllShardsInfo request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<TransactionInfo> GetOneTransaction(GetOneTransaction request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<TransactionList> GetTransactions(GetTransactions request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockHeader> LookupBlock(LookupBlock request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<LookupBlockResult> LookupBlockWithProof(LookupBlockWithProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockTransactions> ListBlockTransactions(ListBlockTransactions request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockTransactionsExt> ListBlockTransactionsExt(ListBlockTransactionsExt request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<PartialBlockProof> GetBlockProof(GetBlockProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockchainConfig> GetConfigAll(GetConfigAll request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockchainConfig> GetConfigParams(GetConfigParams request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<ValidatorStats> GetValidatorStats(GetValidatorStats request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<LibraryResult> GetLibraries(GetLibraries request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<LibraryResultWithProof> GetLibrariesWithProof(GetLibrariesWithProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<ShardBlockProof> GetShardBlockProof(GetShardBlockProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<OutMsgQueueSizes> GetOutMsgQueueSizes(GetOutMsgQueueSizes request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<BlockOutMsgQueueSize> GetBlockOutMsgQueueSize(GetBlockOutMsgQueueSize request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<DispatchQueueInfo> GetDispatchQueueInfo(GetDispatchQueueInfo request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<DispatchQueueMessages> GetDispatchQueueMessages(GetDispatchQueueMessages request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<ValidatorGroups> GetValidatorGroups(GetValidatorGroups request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<Candidate> GetCandidate(GetCandidate request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the</returns>
    Task<PendingShardBlocks> GetPendingShardBlocks(GetPendingShardBlocks request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default);

    /*
    /// <summary>
    /// Waits a masterchain block with specified sequence number.
    /// </summary>
    /// <param name="seqNo">The sequence number of a masterchain block for waiting.</param>
    /// <param name="timeout">The waiting timeout.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task WaitMasterchainSeqno(uint seqNo, TimeSpan timeout, CancellationToken cancellationToken = default);*/

    /// <summary>
    /// Executes custom Lite query without <see cref="LiteClientHook">hooks</see>.
    /// </summary>
    /// <typeparam name="TResponse">The type of the response object on the <paramref name="request"/>.</typeparam>
    /// <param name="request">The request to a Lite server.</param>
    /// <param name="prefix">Query prefix, e.g., <see cref="WaitMasterchainSeqno"/>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the response on the request.</returns>
    Task<TResponse> ExecuteQueryAsync<TResponse>(ILiteServerRequest<TResponse> request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        where TResponse : ILiteServerResponse;
}