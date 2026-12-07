using System.Buffers;
using System.Threading.Tasks.Dataflow;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;

namespace NTon.Adnl.Connections.Tcp;

/// <summary>
/// Represents an ADNL TCP client.
/// </summary>
public class AdnlTcpClient : AdnlClient, IAdnlTcpClient
{
    /// <summary>
    /// The address of the remote party.
    /// </summary>
    public LiteServerAddress Address { get; }

    /// <summary>
    /// The settings of the connection.
    /// </summary>
    public AdnlTcpClientConfig Config { get; }

    private readonly ILogger? _logger;
    private readonly PingStrategy _pingStrategy;
    private readonly RateLimitLock _rateLimitLock;
    private readonly BufferBlock<AdnlTcpPacket> _packetsBuffer;
    private readonly ActionBlock<ITLSchema> _sendAction;
    private readonly CancellationTokenSource _cts = new();
    private AdnlTcpConnection? _connection;
    private int _connecting;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlTcpClient"/> class.
    /// </summary>
    /// <param name="address">The remote Lite server address.</param>
    /// <param name="config">The ADNL TCP client configuration. If not specified, default settings will be used.</param>
    public AdnlTcpClient(
        LiteServerAddress address,
        AdnlTcpClientConfig? config = null,
        ILoggerFactory? loggerFactory = null
    ) : base(AdnlClientType.Outgoing, (IPubCipherKey)address.Id, address.IpEndPoint, loggerFactory)
    {
        Address = address;
        Config = config ?? new();
        _logger = loggerFactory?.CreateLogger(nameof(AdnlTcpClient));
        _pingStrategy = new(this, Config.PingTimeout, ticks => new TcpPing(ticks), _cts.Token);
        _rateLimitLock = new(Config.RateLimit, Config.RateLimitWindow);
        _packetsBuffer = new BufferBlock<AdnlTcpPacket>(new DataflowBlockOptions
        {
            TaskScheduler = TaskScheduler.Default,
            BoundedCapacity = -1,
            CancellationToken = _cts.Token,
            MaxMessagesPerTask = 1
        });
        _sendAction = new ActionBlock<ITLSchema>(SendPacketAsync, new ExecutionDataflowBlockOptions
        {
            MaxDegreeOfParallelism = 1,
            MaxMessagesPerTask = 1,
            CancellationToken = _cts.Token,
            TaskScheduler = TaskScheduler.Default
        });
        _ = Task.Factory.StartNew(HandlePacketLoop, TaskCreationOptions.LongRunning);
    }
    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (!_isDisposed)
        {
            if (IsConnected)
                throw new AdnlException("The connection is already established.");

            if (Interlocked.CompareExchange(ref _connecting, 1, 0) == 1)
                throw new AdnlException("The connection is connecting now.");

            try
            {
                await InternalConnectAsync(cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                Volatile.Write(ref _connecting, 0);
            }
        }
        else
        {
            throw new ObjectDisposedException(nameof(AdnlTcpClient));
        }
    }
    internal override Task SendMessage(ITLSchema message, CancellationToken cancellationToken = default)
    {
        if (!_isDisposed)
            return _sendAction.SendAsync(message, cancellationToken);

        throw new ObjectDisposedException(nameof(AdnlTcpClient));
    }
    private async Task InternalConnectAsync(CancellationToken cancellationToken)
    {
        _connection?.Dispose();
        _connection = new(PublicKey, RemoteEndPoint, Config);

        await _connection.ConnectAsync(cancellationToken).ConfigureAwait(false);

        IsConnected = true;
        _pingStrategy.Start();

        _ = Task.Factory.StartNew(ReadPacketLoop, TaskCreationOptions.LongRunning);
    }
    private async Task ReadPacketLoop()
    {
        while (IsConnected)
        {
            try
            {
                AdnlTcpPacket packet = await _connection!.ReadPacketAsync(_cts.Token).ConfigureAwait(false);

                _pingStrategy.NotifyActivity();
                _packetsBuffer.Post(packet);
            }
            catch (OperationCanceledException e)
            {
                RaiseDisconnect(e);
            }
            catch (IOException e)
            {
                RaiseDisconnect(e);
            }
            catch (Exception e)
            {
                _logger?.Error(nameof(ReadPacketLoop), e);
            }
        }
    }
    private async Task HandlePacketLoop()
    {
        while (!_isDisposed)
        {
            try
            {
                AdnlTcpPacket packet = await _packetsBuffer.ReceiveAsync(_cts.Token).ConfigureAwait(false);
                ITLSchema message = TLSchemaMap.Deserialize(packet.Payload);

                HandleMessage(message);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                _logger?.Error(nameof(HandlePacketLoop), e);
            }
        }
    }
    private void HandleMessage(ITLSchema message)
    {
        switch (message)
        {
            case TcpPing ping: OnPing(ping); break;
            case TcpPong pong: _pingStrategy.NotifyPong(pong); break;
            case AdnlAnswer answer: QueryManager.OnAnswerReceived(answer); break;
            default:
                _logger?.Warn($"Received unhandled message '{message.GetType().Name}'.");
                break;
        }
    }
    private async void OnPing(TcpPing ping)
    {
        try
        {
            await SendMessage(TcpPong.CreateFromPing(ping)).ConfigureAwait(false);
        }
        catch { /* ignore */ }
    }
    private async Task SendPacketAsync(ITLSchema message)
    {
        await _rateLimitLock.WaitAsync().ConfigureAwait(false);

        if (!IsConnected)
            return;

        int payloadSize = message.GetPayloadSize(true);
        int length = AdnlTcpPacket.EmptyPacketSize + payloadSize;
        byte[] buffer = ArrayPool<byte>.Shared.Rent(length);
        ArraySegment<byte> data = new(buffer, 0, length);
        AdnlTcpPacket adnlPacket = new(data, payloadSize);

        try
        {
            message.ToBytes(adnlPacket.Payload, true);
            adnlPacket.Serialize();

            await _connection!.SendDataAsync(data, _cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException e)
        {
            RaiseDisconnect(e);
        }
        catch (IOException e)
        {
            RaiseDisconnect(e);
        }
        catch (Exception e)
        {
            _logger?.Error(nameof(SendPacketAsync), e);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }
    protected override async void RaiseDisconnect(Exception? e = null)
    {
        if (IsConnected)
        {
            _pingStrategy.Stop();
            _connection?.Dispose();
            base.RaiseDisconnect(e);
        }

        if (!_isDisposed && Config.CanReconnect)
        {
            try
            {
                if (Interlocked.CompareExchange(ref _connecting, 1, 0) == 1)
                    return;

                await Task.Delay(Config.ReconnectTimeout, _cts.Token).ConfigureAwait(false);

                try
                {
                    await InternalConnectAsync(_cts.Token).ConfigureAwait(false);
                }
                finally
                {
                    Volatile.Write(ref _connecting, 0);
                }
            }
            catch (ObjectDisposedException) { }
            catch (AdnlException) { /* Connecting or connected */ }
            catch (Exception ex)
            {
                base.RaiseDisconnect(ex);
                RaiseDisconnect(ex);
            }
        }
    }
    protected override void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                _packetsBuffer.Complete();
                _sendAction.Complete();
                _cts.Cancel();
                _cts.Dispose();
                _connection?.Dispose();
            }
        }
    }
}