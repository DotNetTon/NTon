using System.Net;
using NTon.Adnl.Queries;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections;

/// <summary>
/// Represents an ANDL client.
/// </summary>
public abstract class AdnlClient : IAdnlClient
{
    public virtual bool IsConnected { get; internal set; }
    public AdnlClientType Type { get; }
    public IPubCipherKey PublicKey { get; }
    public IPEndPoint RemoteEndPoint { get; internal set; }
    public int CreateDate { get; } = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public DateTimeOffset LastReceiveTime { get; private set; } = DateTimeOffset.UnixEpoch;
    public DateTimeOffset LastSendTime { get; private set; } = DateTimeOffset.UnixEpoch;
    public event IAdnlClient.DisconnectEvent OnDisconnect = delegate { };
    public QueryManager QueryManager { get; }

    /// <summary>
    /// The logger of this ADNL client.
    /// </summary>
    protected ILogger? Logger { get; }

    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlClient"/> class.
    /// </summary>
    /// <param name="clientType"><inheritdoc cref="Type" path="/summary"/></param>
    /// <param name="publicKey"><inheritdoc cref="PublicKey" path="/summary"/></param>
    /// <param name="remoteEndPoint"><inheritdoc cref="RemoteEndPoint" path="/summary"/></param>
    /// <param name="loggerFactory">The logger factory.</param>
    protected AdnlClient(
        AdnlClientType clientType,
        IPubCipherKey publicKey,
        IPEndPoint remoteEndPoint,
        ILoggerFactory? loggerFactory = null
    )
    {
        Logger = loggerFactory?.CreateLogger(
            $"{GetType().Name}|{publicKey.GetHash().ToString(BytesEncoding.Base64)}"
        );
        Type = clientType;
        PublicKey = publicKey;
        RemoteEndPoint = remoteEndPoint;
        QueryManager = new QueryManager(Logger);
    }

    /// <summary>
    /// Sends a message to the remote party.
    /// </summary>
    /// <param name="message">The ADNL message to send.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal abstract Task SendMessage(ITLSchema message, CancellationToken cancellationToken = default);
    public virtual async Task<T> ExecuteQuery<T>(
        ITLSchema request,
        Hash? queryId = null,
        CancellationToken cancellationToken = default
    ) where T : IDeserializableTLSchema
    {
        AdnlQuery query = new()
        {
            QueryId = queryId ?? Hash.CreateRandom(),
            Data = new(request)
        };
        QueryTask<T> queryTask = QueryManager.Create<T>(query.QueryId, query);

        await using (cancellationToken.UnsafeRegister(CancellationCallback, queryTask))
        {
            try
            {
                await SendMessage(query, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                queryTask.TryFail(e);
            }

            return await queryTask.Task.ConfigureAwait(false);
        }
    }
    public Task SendCustom(ITLSchema data, CancellationToken cancellationToken = default)
        => SendMessage(new AdnlCustom { Data = new(data) }, cancellationToken);

    /// <summary>
    /// Raises the event <see cref="OnDisconnect"/> of this ADNL client.
    /// </summary>
    /// <param name="exception">The error occurred on disconnect.</param>
    protected virtual void RaiseDisconnect(Exception? exception = null)
    {
        IsConnected = false;
        QueryManager.FailAllQueries(new AdnlException("The connection was closed."));
        OnDisconnect(this, exception);
    }

    /// <summary>
    /// Updates <see cref="LastReceiveTime"/> property to the current time.
    /// </summary>
    protected void UpdateLastReceiveTime() => LastReceiveTime = DateTimeOffset.UtcNow;

    /// <summary>
    /// Updates <see cref="LastSendTime"/> property to the current time.
    /// </summary>
    protected void UpdateLastSendTime() => LastSendTime = DateTimeOffset.UtcNow;
    public void Disconnect() => RaiseDisconnect();
    private static void CancellationCallback(object? state, CancellationToken cancellationToken)
    {
        if (state is not IQueryTask queryTask)
            return;

        queryTask.TryCancel(cancellationToken);
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            RaiseDisconnect();
        }

        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected abstract void Dispose(bool disposing);
}