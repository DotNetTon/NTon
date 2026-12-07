using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using NTon.Logging;

namespace NTon.Adnl.Connections.Quic.Interop;

internal class MsQuicConnection : MsQuicComponent, IMsQuicConnection
{
    public IMsQuicRegistration Registration { get; }
    public bool Incoming { get; }
    public IPEndPoint LocalEndPoint { get; private set; } = null!;
    public IPEndPoint RemoteEndPoint { get; private set; } = null!;
    public PublicKey PublicKey { get; private set; } = null!;
    public bool IsConnected { get; private set; }
    public ushort IdealProcessor { get; private set; }
    public int BidirectionalStreamCount { get; private set; }
    public int UnidirectionalStreamCount { get; private set; }

    private readonly ILoggerFactory? _loggerFactory;
    private readonly ILogger? _logger;
    private readonly PublicKey? _expectedPublicKey;
    private readonly ValueTaskSource _connectedVts = new();
    private readonly ValueTaskSource _shutdownVts = new();
    private readonly Channel<IMsQuicStream> _streamQueue = Channel.CreateUnbounded<IMsQuicStream>(new()
    {
        SingleReader = false,
        SingleWriter = true
    });
    private bool _isDisposed;
    public unsafe MsQuicConnection(
        MsQuicRegistration registration,
        PublicKey expectedPublicKey,
        ILoggerFactory? loggerFactory = null
    ) : this(registration, loggerFactory)
    {
        _expectedPublicKey = expectedPublicKey;
        Incoming = false;
        Api.ConnectionOpen(registration, &NativeCallback, Context, out QuicHandle* quicHandle).ThrowIfFail();
        Handle = quicHandle;
    }
    public unsafe MsQuicConnection(
        MsQuicRegistration registration,
        QuicNewConnection newConnection,
        ILoggerFactory? loggerFactory = null
    ) : this(registration, loggerFactory)
    {
        Incoming = true;
        LocalEndPoint = newConnection.Info->LocalAddress->ToIpEndPoint();
        RemoteEndPoint = newConnection.Info->RemoteAddress->ToIpEndPoint();
        Handle = newConnection.Connection;
        Api.SetCallbackHandler(
            this,
            (delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicConnectionEvent*, int>)&NativeCallback,
            Context
        );

#if DEBUG
        _logger?.Trace($"QuicVersion: {newConnection.Info->QuicVersion}");
        _logger?.Trace("CryptoBuffer: " + Convert.ToBase64String(newConnection.Info->GetCryptoBufferSpan()));
        _logger?.Trace("ClientAlpnList: " + string.Join(", ", newConnection.Info->GetClientAlpnList()));
        _logger?.Trace("NegotiatedAlpn: " + newConnection.Info->GetNegotiatedAlpn());
        _logger?.Trace("ServerName: " + newConnection.Info->GetServerName());
#endif
    }
    private MsQuicConnection(MsQuicRegistration registration, ILoggerFactory? loggerFactory = null)
        : base(registration.Api)
    {
        _loggerFactory = loggerFactory;
        _logger = loggerFactory?.CreateLogger(nameof(MsQuicConnection));
        Registration = registration;
    }
    internal ValueTask ConnectTo(
        MsQuicConfiguration configuration,
        IPEndPoint remoteEndPoint,
        string? serverName = null,
        CancellationToken cancellationToken = default
    )
    {
        if (_connectedVts.TryInitialize(out ValueTask valueTask, cancellationToken))
        {
            QuicAddr quicAddr = QuicAddr.FromIpEndPoint(remoteEndPoint);
            ushort addressFamily = (ushort)quicAddr.Family;
            ushort serverPort = (ushort)remoteEndPoint.Port;

            Api.SetParam(this, (uint)QuicParamConnection.RemoteAddress, ref quicAddr).ThrowIfFail();
            Api.ConnectionStart(this, configuration, addressFamily, serverName, serverPort).ThrowIfFail();
        }

        return valueTask;
    }
    internal ValueTask FinishAccept(
        MsQuicConfiguration listenerConfiguration,
        CancellationToken cancellationToken = default
    )
    {
        if (_connectedVts.TryInitialize(out ValueTask valueTask, cancellationToken))
            Api.ConnectionSetConfiguration(this, listenerConfiguration).ThrowIfFail();

        return valueTask;
    }
    public IMsQuicStream OpenStream(QuicStreamOpenFlags flags = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_shutdownVts.IsCompleted)
            throw new MsQuicException("Connection was disconnected.");

        if (BidirectionalStreamCount <= 0)
            throw new MsQuicException("Not enough streams.");

        return new MsQuicStream(this, flags, _loggerFactory);
    }
    public ValueTask<IMsQuicStream> AcceptStream(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        return _streamQueue.Reader.ReadAsync(cancellationToken);
    }
    public ValueTask Shutdown(ulong errorCode = 0x0B, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_shutdownVts.TryInitialize(out ValueTask valueTask, cancellationToken))
            Api.ConnectionShutdown(this, QuicConnectionShutdownFlags.None, errorCode);

        return valueTask;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe int NativeCallback(QuicHandle* _, void* context, QuicConnectionEvent* @event)
    {
        GCHandle stateHandle = GCHandle.FromIntPtr((nint)context);

        if (stateHandle is { IsAllocated: true, Target: MsQuicConnection instance })
            return instance.HandleEvent(@event->Type, ref @event->Data).ToStatus();

        Console.WriteLine($"{nameof(MsQuicConnection)}.NativeCallback. InvalidState. Event: {@event->Type}");

        return QuicStatusCode.InvalidState.ToStatus();
    }
    internal QuicStatusCode HandleEvent(QuicConnectionEventType type, ref QuicConnectionEventData data)
    {
#if DEBUG
        _logger?.Trace($"{GetHashCode()}. Event: {type}");
#endif

        try
        {
            return type switch
            {
                QuicConnectionEventType.Connected => OnConnected(data.Connected),
                QuicConnectionEventType.ShutdownInitiatedByTransport => OnShutdownInitiatedByTransport(data.ShutdownByTransport),
                QuicConnectionEventType.ShutdownInitiatedByPeer => OnShutdownInitiatedByPeer(data.ShutdownByPeer),
                QuicConnectionEventType.ShutdownComplete => OnShutdownComplete(data.ShutdownComplete),
                QuicConnectionEventType.LocalAddressChanged => OnLocalAddressChanged(data.LocalAddressChanged),
                QuicConnectionEventType.PeerAddressChanged => OnPeerAddressChanged(data.PeerAddressChanged),
                QuicConnectionEventType.PeerStreamStarted => OnPeerStreamStarted(data.PeerStreamStarted),
                QuicConnectionEventType.StreamsAvailable => OnStreamsAvailable(data.StreamsAvailable),
                QuicConnectionEventType.PeerNeedsStreams => OnPeerNeedsStreams(), // event without payload
                QuicConnectionEventType.IdealProcessorChanged => OnIdealProcessorChanged(data.IdealProcessorChanged),
                QuicConnectionEventType.DatagramStateChanged => OnDatagramStateChanged(data.DatagramStateChanged),
                QuicConnectionEventType.DatagramReceived => QuicStatusCode.Success,
                QuicConnectionEventType.DatagramSendStateChanged => QuicStatusCode.Success,
                QuicConnectionEventType.Resumed => QuicStatusCode.Success,
                QuicConnectionEventType.ResumptionTicketReceived => OnResumptionTicketReceived(data.ResumptionTicketReceived),
                QuicConnectionEventType.PeerCertificateReceived => OnPeerCertificateReceived(data.PeerCertificateReceived),
                QuicConnectionEventType.ReliableResetNegotiated => QuicStatusCode.Success,
                QuicConnectionEventType.OneWayDelayNegotiated => QuicStatusCode.Success,
                QuicConnectionEventType.NetworkStatistics => QuicStatusCode.Success,
                _ => throw new NotSupportedException()
            };
        }
        catch (Exception e)
        {
            _logger?.Error($"{nameof(HandleEvent)}|{type}", e);

            return QuicStatusCode.InternalError;
        }
    }
    private QuicStatusCode OnConnected(QuicConnectedData data)
    {
#if DEBUG
        _logger?.Trace($"IsSessionResumed: {data.IsSessionResumed}, NegotiatedAlpn: {data.GetNegotiatedAlpn()}");
#endif

        Api.GetParam(this, (uint)QuicParamConnection.LocalAddress, out QuicAddr localAddress).ThrowIfFail();
        Api.GetParam(this, (uint)QuicParamConnection.RemoteAddress, out QuicAddr remoteAddress).ThrowIfFail();
        Api.GetParam(this, (uint)QuicParamConnection.LocalBidiStreamCount, out ushort bidiCount).ThrowIfFail();
        Api.GetParam(this, (uint)QuicParamConnection.LocalUnidiStreamCount, out ushort unidiCount).ThrowIfFail();

        IsConnected = true;
        LocalEndPoint = localAddress.ToIpEndPoint();
        RemoteEndPoint = remoteAddress.ToIpEndPoint();
        BidirectionalStreamCount = bidiCount;
        UnidirectionalStreamCount = unidiCount;
        _connectedVts.TrySetResult();

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnShutdownInitiatedByTransport(QuicShutdownByTransportData data)
    {
        QuicStatus status = data.Status;
        MsQuicException exception = new(
            $"The connection was shut down by transport. Status is '{status}'. Error code is '{data.ErrorCode}'.",
            QuicStatusCode.Aborted,
            data.ErrorCode
        );

        SetDisconnected(exception);

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnShutdownInitiatedByPeer(QuicShutdownByPeerData data)
    {
        MsQuicException exception = new MsQuicException(
            $"The connection was shut down by the peer. Error code is '{data.ErrorCode}'.",
            QuicStatusCode.Aborted,
            data.ErrorCode
        );

        SetDisconnected(exception);

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnShutdownComplete(QuicShutdownCompleteData data)
    {
#if DEBUG
        _logger?.Trace(
            $"HandshakeCompleted: {data.HandshakeCompleted}, " +
            $"PeerAcknowledgedShutdown: {data.PeerAcknowledgedShutdown}, " +
            $"AppCloseInProgress: {data.AppCloseInProgress}"
        );
#endif

        SetDisconnected(new OperationCanceledException());
        _shutdownVts.TrySetResult();

        return QuicStatusCode.Success;
    }
    private unsafe QuicStatusCode OnLocalAddressChanged(QuicAddressChangedData data)
    {
        LocalEndPoint = data.Address->ToIpEndPoint();

        return QuicStatusCode.Success;
    }
    private unsafe QuicStatusCode OnPeerAddressChanged(QuicAddressChangedData data)
    {
        RemoteEndPoint = data.Address->ToIpEndPoint();

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerStreamStarted(QuicPeerStreamStartedData data)
    {
        MsQuicStream stream = new(this, data, _loggerFactory);

        if (!_streamQueue.Writer.TryWrite(stream))
            stream.Dispose();

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnStreamsAvailable(QuicStreamsAvailableData data)
    {
        BidirectionalStreamCount = data.BidirectionalCount;
        UnidirectionalStreamCount = data.UnidirectionalCount;

#if DEBUG
        _logger?.Trace($"Bidirectional: {data.BidirectionalCount}, Unidirectional: {data.UnidirectionalCount}");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerNeedsStreams()
    {
#if DEBUG
        _logger?.Trace("PeerNeedsStreams");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnIdealProcessorChanged(QuicIdealProcessorChangedData data)
    {
        IdealProcessor = data.IdealProcessor;

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnDatagramStateChanged(QuicDatagramStateChangedData data)
    {
#if DEBUG
        _logger?.Trace($"IsSendEnabled: {data.IsSendEnabled}, MaxSendLength: {data.MaxSendLength}");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnResumptionTicketReceived(QuicResumptionTicketReceivedData data)
    {
#if DEBUG
        _logger?.Trace($"ResumptionTicket: {Convert.ToBase64String(data.GetResumptionTicketSpan())}");
#endif

        return QuicStatusCode.Success;
    }
    private QuicStatusCode OnPeerCertificateReceived(QuicPeerCertificateReceivedData data)
    {
        try
        {
            PublicKey? rpk = data.GetRawPublicKey();

            if (rpk is not null)
            {
                PublicKey = rpk;
            }
            else
            {
                using X509Certificate2? certificate = data.GetCertificate();

                if (certificate is not null)
                    PublicKey = certificate.PublicKey;
                else
                    return QuicStatusCode.RequiredCertificate;
            }

            if (_expectedPublicKey is null || _expectedPublicKey.EqualsTo(PublicKey))
                return QuicStatusCode.Success;

            _logger?.Info(
                $"Peer public key '{Convert.ToBase64String(PublicKey.EncodedKeyValue.RawData)}' isn't equals to " +
                $"expected public key '{Convert.ToBase64String(_expectedPublicKey.EncodedKeyValue.RawData)}'."
            );

            return QuicStatusCode.BadCertificate;
        }
        catch (Exception e)
        {
            _logger?.Error(nameof(OnPeerCertificateReceived), e);

            return QuicStatusCode.BadCertificate;
        }
    }
    private void SetDisconnected(Exception exception)
    {
        IsConnected = false;

        _connectedVts.TrySetException(exception);
        _streamQueue.Writer.TryComplete(exception);
    }
    protected override void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        // Calling ConnectionClose without ConnectionShutdown will abortively and silently shutdown
        // the connection as well as all associated streams through an implicit call to ConnectionShutdown
        // with the QUIC_CONNECTION_SHUTDOWN_FLAG_SILENT flag.
        Api.ConnectionClose(this);
        SetDisconnected(new ObjectDisposedException(GetType().FullName));

        while (_streamQueue.Reader.TryRead(out IMsQuicStream? stream))
            stream.Dispose();

        _shutdownVts.TrySetResult();

        base.Dispose(disposing);
    }
}