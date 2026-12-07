using System.Net;
using System.Net.Sockets;
using System.Threading.Channels;
using NTon.Logging;

namespace NTon.Adnl.Connections.Udp;

internal class AdnlUdpNetworkManager : IDisposable
{
    private static readonly IPEndPoint Any = new(IPAddress.Any, IPEndPoint.MinPort);
    private static readonly IPEndPoint IPv6Any = new(IPAddress.IPv6Any, IPEndPoint.MinPort);

    /// <inheritdoc cref="IAdnlUdpServer.LocalEndPoint"/>
    public IPEndPoint LocalEndPoint { get; }

    /// <summary>
    /// The UDP socket of the ADNL UDP server.
    /// </summary>
    public Socket Socket { get; }

    /// <summary>
    /// The buffers (byte arrays) used for receiving UDP packets.
    /// </summary>
    public AdnlUdpArrayPool ReceiveBuffers { get; }

    /// <summary>
    /// The buffers (byte arrays) used for sending UDP packets.
    /// </summary>
    public AdnlUdpArrayPool SendBuffers { get; }

    private readonly ILogger? _logger;
    private readonly IPEndPoint _receiveFrom;
    private readonly ChannelWriter<AdnlUdpPacket> _channel;
    private bool _isDisposed;
    public AdnlUdpNetworkManager(
        AdnlUdpServerConfig config,
        ChannelWriter<AdnlUdpPacket> channel,
        ILoggerFactory? loggerFactory = null
    )
    {
        AddressFamily family = config.EndPoint.LocalEndPoint.AddressFamily;

        _logger = loggerFactory?.CreateLogger(nameof(AdnlUdpNetworkManager));
        _receiveFrom = family == AddressFamily.InterNetwork ? Any : IPv6Any;
        _channel = channel;

        Socket = new(family, SocketType.Dgram, ProtocolType.Udp) { DontFragment = true };
        Socket.Bind(config.EndPoint.LocalEndPoint);
        Socket.ReceiveBufferSize = config.ReceiveBufferSize;
        Socket.SendBufferSize = config.SendBufferSize;
        LocalEndPoint = (IPEndPoint?)Socket.LocalEndPoint ?? throw new IOException("Local endpoint is not defined.");
        ReceiveBuffers = new(
            config.ReceiveBufferPoolSize,
            loggerFactory?.CreateLogger($"{nameof(AdnlUdpNetworkManager)}.{nameof(ReceiveBuffers)}")
        );
        SendBuffers = new(
            config.SendBufferPoolSize,
            loggerFactory?.CreateLogger($"{nameof(AdnlUdpNetworkManager)}.{nameof(SendBuffers)}")
        );
    }
    public void Start() => _ = Task.Run(ReadLoop);
    public ValueTask<SocketReceiveFromResult> ReceiveAsync(Memory<byte> buffer)
    {
        return Socket.ReceiveFromAsync(
            buffer,
            SocketFlags.None,
            _receiveFrom,
            CancellationToken.None
        );
    }
    public async ValueTask SendPacket(
        ReadOnlyMemory<byte> datagram,
        IPEndPoint endPoint,
        CancellationToken cancellationToken = default
    )
    {
        int bytesSent = await Socket.SendToAsync(
            datagram,
            SocketFlags.None,
            endPoint,
            cancellationToken
        ).ConfigureAwait(false);

        if (bytesSent != datagram.Length)
        {
            throw new IOException(
                $"Not all data could be written to the socket. {bytesSent} bytes out of {datagram.Length} were sent."
            );
        }
    }
    private async Task ReadLoop()
    {
        ChannelWriter<AdnlUdpPacket> channel = _channel;

        while (!_isDisposed)
        {
            byte[] buffer = ReceiveBuffers.Rent();

            try
            {
                SocketReceiveFromResult result = await ReceiveAsync(buffer).ConfigureAwait(false);

                if (result.ReceivedBytes < AdnlUdpPacket.MinDataSize)
                {
                    ReceiveBuffers.Return(buffer);

                    if (result.ReceivedBytes == 0)
                    {
                        _logger?.Warn("Socket receive operation was unsuccessful.");
                    }
#if DEBUG
                    else
                    {
                        _logger?.Trace("An incoming data is too short.");
                    }
#endif
                }
                else
                {
                    AdnlUdpPacket packet = new(
                        ReceiveBuffers,
                        buffer,
                        result.ReceivedBytes,
                        (IPEndPoint)result.RemoteEndPoint
                    );

                    if (!channel.TryWrite(packet))
                        _logger?.Warn("The packet was not written to the channel.");
                }
            }
            catch (Exception e)
            {
                _logger?.Error(nameof(ReadLoop), e);
            }
        }
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            Socket.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}