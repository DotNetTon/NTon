using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.Connections.Tcp;
using NTon.Adnl.TL;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.TonClient.LiteClient.TL;

namespace NTon.TonClient.LiteClient;

/// <summary>
/// Creates a new instance of the <see cref="LiteClient"/> class for the specified <see cref="AdnlTcpClient"/> with the specified access rights and the specified <see cref="AdnlTcpClient"/> ownership.
/// </summary>
/// <param name="client">The <see cref="AdnlTcpClient"/> that the <see cref="LiteClient"/> will use to send and receive data.</param>
/// <param name="ownsClient">Set to <see cref="bool">true</see> to indicate that the <see cref="LiteClient"/> will take ownership of the <see cref="AdnlTcpClient"/>; otherwise, <see cref="bool">false</see>.</param>
public partial class LiteClient(IAdnlTcpClient client, bool ownsClient = true) : ILiteClient
{
    public IAdnlTcpClient Client { get; } = client;
    public TimeSpan QueryTimeout { get; set; } = TimeSpan.FromSeconds(15);

    private ImmutableDictionary<Type, ILiteClientHook> _hooks = ImmutableDictionary<Type, ILiteClientHook>.Empty;
    private bool _isDisposed;
    public LiteClient(LiteServerAddress address, AdnlTcpClientConfig? config = null)
        : this(new AdnlTcpClient(address, config)) { }
    public Task ConnectAsync()
    {
        if (Client.IsConnected)
            return Task.CompletedTask;

        return Client.ConnectAsync();
    }
    public void AddHook(ILiteClientHook hook) => _hooks = _hooks.Add(hook.GetType(), hook);
    public T GetHook<T>()
        where T : ILiteClientHook
    {
        if (!_hooks.TryGetValue(typeof(T), out ILiteClientHook? hook))
            throw new ArgumentException($"Hook with type '{typeof(T).Name}' not found.", typeof(T).Name);

        return (T)hook;
    }
    public bool TryGetHook<T>([NotNullWhen(true)] out T? hook)
        where T : ILiteClientHook
    {
        if (_hooks.TryGetValue(typeof(T), out ILiteClientHook? existHook))
        {
            hook = (T)existHook;

            return true;
        }

        hook = default;

        return false;
    }
    public void RemoveHook<T>()
        where T : ILiteClientHook
        => _hooks = _hooks.Remove(typeof(T));
    public Task<MasterchainInfo> GetMasterchainInfo(IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(TL.GetMasterchainInfo.Instance, prefix, cancellationToken);
    public Task<MasterchainInfoExt> GetMasterchainInfoExt(GetMasterchainInfoExt request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public async Task<uint> GetTime(IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => (uint)(await HookQueryAsync(TL.GetTime.Instance, prefix, cancellationToken).ConfigureAwait(false)).Now;
    public Task<LiteServerVersion> GetVersion(IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(TL.GetVersion.Instance, prefix, cancellationToken);
    public async Task<Block> GetBlock(GetBlock request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => (await HookQueryAsync(request, prefix, cancellationToken).ConfigureAwait(false)).Data.Value;
    public Task<BlockState> GetState(GetState request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<BlockHeader> GetBlockHeader(GetBlockHeader request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<SendMsgStatus> SendMessage(SendMessage request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<AccountState> GetAccountState(GetAccountState request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<AccountState> GetAccountStatePruned(GetAccountStatePrunned request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<RunMethodResult> RunSmcMethod(RunSmcMethod request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<ShardInfo> GetShardInfo(GetShardInfo request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<AllShardsInfo> GetAllShardsInfo(GetAllShardsInfo request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<TransactionInfo> GetOneTransaction(GetOneTransaction request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<TransactionList> GetTransactions(GetTransactions request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<BlockHeader> LookupBlock(LookupBlock request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<LookupBlockResult> LookupBlockWithProof(LookupBlockWithProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<BlockTransactions> ListBlockTransactions(ListBlockTransactions request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<BlockTransactionsExt> ListBlockTransactionsExt(ListBlockTransactionsExt request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<PartialBlockProof> GetBlockProof(GetBlockProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public async Task<BlockchainConfig> GetConfigAll(GetConfigAll request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
    {
        ConfigInfo configInfo = await ExecuteQueryAsync(request, prefix, cancellationToken).ConfigureAwait(false);

        return configInfo.ConfigProof.Data.Custom!.Config.Config;
    }
    public async Task<BlockchainConfig> GetConfigParams(GetConfigParams request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
    {
        ConfigInfo configInfo = await ExecuteQueryAsync(request, prefix, cancellationToken).ConfigureAwait(false);

        return configInfo.ConfigProof.Data.Custom!.Config.Config;
    }
    public Task<ValidatorStats> GetValidatorStats(GetValidatorStats request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<LibraryResult> GetLibraries(GetLibraries request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<LibraryResultWithProof> GetLibrariesWithProof(GetLibrariesWithProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<ShardBlockProof> GetShardBlockProof(GetShardBlockProof request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<OutMsgQueueSizes> GetOutMsgQueueSizes(GetOutMsgQueueSizes request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<BlockOutMsgQueueSize> GetBlockOutMsgQueueSize(GetBlockOutMsgQueueSize request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<DispatchQueueInfo> GetDispatchQueueInfo(GetDispatchQueueInfo request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<DispatchQueueMessages> GetDispatchQueueMessages(GetDispatchQueueMessages request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<ValidatorGroups> GetValidatorGroups(GetValidatorGroups request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<Candidate> GetCandidate(GetCandidate request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    public Task<PendingShardBlocks> GetPendingShardBlocks(GetPendingShardBlocks request, IQueryPrefix? prefix = null, CancellationToken cancellationToken = default)
        => HookQueryAsync(request, prefix, cancellationToken);
    /*public async Task WaitMasterchainSeqno(uint seqNo, TimeSpan timeout, CancellationToken cancellationToken = default)
    {
        try
        {
            await ExecuteQueryAsync<ILiteServerResponse>(new WaitMasterchainSeqno()
            {
                SeqNo = seqNo,
                Timeout = timeout
            }, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        catch (LiteClientException e)
        {
            if (e.Code != 0)
                throw;
        }
    }*/
    public async Task<TResponse> ExecuteQueryAsync<TResponse>(
        ILiteServerRequest<TResponse> request,
        IQueryPrefix? prefix = null,
        CancellationToken cancellationToken = default
    ) where TResponse : ILiteServerResponse
    {
        LiteQuery query = new()
        {
            Prefix = prefix,
            Data = request
        };
        Hash queryId = Hash.CreateRandom();
        TimeSpan timeout = QueryTimeout;

        if (prefix is WaitMasterchainSeqno wms)
            timeout += wms.Timeout;

        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(timeout);

        TResponse response = await Client.ExecuteQuery<TResponse>(query, queryId, cts.Token).ConfigureAwait(false);

        if (response is Error error)
            throw new LiteClientException(error);

        return response;
    }

    /// <summary>
    /// Hooks a Lite client query.
    /// </summary>
    /// <inheritdoc cref="ILiteClient.ExecuteQueryAsync{TResponse}(ILiteServerRequest{TResponse}, IQueryPrefix?, CancellationToken)"/>
    protected virtual async Task<TResponse> HookQueryAsync<TResponse>(
        ILiteServerRequest<TResponse> request,
        IQueryPrefix? prefix,
        CancellationToken cancellationToken
    ) where TResponse : ILiteServerResponse
    {
        foreach (ILiteClientHook hook in _hooks.Values)
        {
            TResponse? response = await hook.HookRequest(
                request,
                prefix,
                cancellationToken
            ).ConfigureAwait(false);

            if (response is not null)
                return response;
        }

        return await ExecuteQueryAsync(request, prefix, cancellationToken).ConfigureAwait(false);
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        if (ownsClient)
            Client.Dispose();
    }
    ~LiteClient() => Dispose(false);
}