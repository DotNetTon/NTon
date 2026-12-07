using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using NTon.Logging;

namespace NTon.Adnl.Connections.Quic.Interop;

internal class MsQuicListener : MsQuicComponent, IMsQuicListener
{
    public IMsQuicRegistration Registration => _registration;
    public SslApplicationProtocol Alpn { get; }
    public IMsQuicConfiguration ListenerConfiguration => _listenerConfiguration;
    public IMsQuicConfiguration ConnectionConfiguration => _connectionConfiguration;
    public bool DosModeEnabled { get; private set; }

    private readonly ILoggerFactory? _loggerFactory;
    private readonly ILogger? _logger;
    private readonly MsQuicConfiguration _listenerConfiguration;
    private readonly MsQuicConfiguration _connectionConfiguration;
    private readonly MsQuicRegistration _registration;
    private readonly Channel<IMsQuicConnection> _connectionQueue = Channel.CreateUnbounded<IMsQuicConnection>(new()
    {
        SingleReader = false,
        SingleWriter = true
    });
    private bool _isDisposed;
    public unsafe MsQuicListener(
        MsQuicRegistration registration,
        SslApplicationProtocol alpn,
        QuicSettings settings,
        ILoggerFactory? loggerFactory = null
    ) : base(registration.Api)
    {
        _loggerFactory = loggerFactory;
        _logger = loggerFactory?.CreateLogger(nameof(MsQuicListener));
        _registration = registration;
        _listenerConfiguration = new(registration, alpn, settings);
        _connectionConfiguration = new(registration, alpn, settings);

        try
        {
            registration.Api.ListenerOpen(
                registration,
                &NativeCallback,
                Context,
                out QuicHandle* quicHandle
            ).ThrowIfFail();

            Alpn = alpn;
            Handle = quicHandle;
        }
        catch
        {
            ListenerConfiguration.Dispose();
            ConnectionConfiguration.Dispose();

            throw;
        }
    }
    public void Start(QuicAddr localEndPoint)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        Api.ListenerStart(this, Alpn, localEndPoint).ThrowIfFail();
    }
    public ValueTask<IMsQuicConnection> AcceptConnection(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        return _connectionQueue.Reader.ReadAsync(cancellationToken);
    }

    /// <remarks>
    /// This method should be here because cannot connect to a remote party without an initialized listener.
    /// </remarks>
    public async Task<IMsQuicConnection> ConnectTo(
        PublicKey expectedPublicKey,
        IPEndPoint remoteEndPoint,
        CancellationToken cancellationToken = default
    )
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        MsQuicConnection connection = new(_registration, expectedPublicKey, _loggerFactory);

        try
        {
            await connection.ConnectTo(
                _connectionConfiguration,
                remoteEndPoint,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return connection;
        }
        catch
        {
            connection.Dispose();

            throw;
        }
    }
    private async Task HandshakeIncomingConnection(MsQuicConnection connection)
    {
#if DEBUG
        _logger?.Info($"Accepting: {connection.GetHashCode()}");
#endif

        try
        {
            await connection.FinishAccept(_listenerConfiguration).ConfigureAwait(false);

            if (!_connectionQueue.Writer.TryWrite(connection))
                throw new InvalidOperationException("Connection channel closed.");

#if DEBUG
            _logger?.Info($"Accepted: {connection.GetHashCode()}");
#endif
        }
        catch (Exception e)
        {
            connection.Dispose();

            _logger?.Error(nameof(HandshakeIncomingConnection), e);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe int NativeCallback(QuicHandle* _, void* context, QuicListenerEvent* @event)
    {
        GCHandle stateHandle = GCHandle.FromIntPtr((nint)context);

        if (stateHandle is { IsAllocated: true, Target: MsQuicListener instance })
            return instance.HandleEvent(@event->Type, ref @event->Data).ToStatus();

        Console.WriteLine($"{nameof(MsQuicListener)}.NativeCallback. InvalidState. Event: {@event->Type}");

        return QuicStatusCode.InvalidState.ToStatus();
    }
    private QuicStatusCode HandleEvent(QuicListenerEventType type, ref QuicListenerEventData data)
    {
#if DEBUG
        _logger?.Trace($"Event: {type}");
#endif

        try
        {
            return type switch
            {
                QuicListenerEventType.NewConnection => OnNewConnection(data.NewConnection),
                QuicListenerEventType.StopComplete => OnStopComplete(data.StopComplete),
                QuicListenerEventType.DosModeChanged => OnDosModeChanged(data.DosModeChanged),
                _ => throw new NotSupportedException()
            };
        }
        catch (Exception e)
        {
            _logger?.Error($"{nameof(HandleEvent)}|{type}", e);

            return QuicStatusCode.InternalError;
        }
    }
    private QuicStatusCode OnNewConnection(QuicNewConnection data)
    {
        MsQuicConnection connection = new(_registration, data, _loggerFactory);

        _ = HandshakeIncomingConnection(connection);

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnStopComplete(QuicStopCompleteData data)
    {
#if DEBUG
        _logger?.Trace($"AppCloseInProgress: {data.AppCloseInProgress}");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnDosModeChanged(QuicDosModeChangedData data)
    {
        DosModeEnabled = data.DosModeEnabled;

        return QuicStatusCode.Success;
    }
    protected override void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        Api.ListenerStop(this);
        Api.ListenerClose(this);
        ListenerConfiguration.Dispose();
        ConnectionConfiguration.Dispose();

        _connectionQueue.Writer.TryComplete(new ObjectDisposedException(GetType().FullName));

        while (_connectionQueue.Reader.TryRead(out IMsQuicConnection? connection))
            connection.Dispose();

        base.Dispose(disposing);
    }
}