using System.Net.Sockets;

namespace NTon.Adnl.Connections.Tcp;

/// <summary>
/// Represents an ADNL TCP client configuration.
/// </summary>
public record AdnlTcpClientConfig
{
    /// <summary>
    /// The size of the send buffer of a <see cref="Socket"/>.
    /// </summary>
    public int SendBufferSize { get; init; } = 8192;

    /// <summary>
    /// The size of the receive buffer of a <see cref="Socket"/>.
    /// </summary>
    public int ReceiveBufferSize { get; init; } = 32768;

    /// <summary>
    /// The send timeout of a <see cref="Socket"/>.
    /// </summary>
    public TimeSpan SendTimeout { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// The receive timeout of a <see cref="Socket"/>.
    /// </summary>
    public TimeSpan ReceiveTimeout { get; init; } = TimeSpan.FromSeconds(20);

    /// <summary>
    /// The ping timeout of an <see cref="IAdnlClient"/>.
    /// </summary>
    public TimeSpan PingTimeout { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// The connect timeout.
    /// </summary>
    public TimeSpan ConnectTimeout { get; init; } = TimeSpan.FromSeconds(7);

    /// <summary>
    /// The reconnect timeout after disconnecting connection.
    /// If specify <see cref="Timeout.InfiniteTimeSpan"/> or timespan less <see cref="TimeSpan.Zero"/>,
    /// reconnect will be disabled;
    /// otherwise, it will be enabled with an awaiting specified timeout after disconnecting.
    /// </summary>
    public TimeSpan ReconnectTimeout
    {
        get;
        init
        {
            field = value;
            _canReconnect = value >= TimeSpan.Zero;
        }
    } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Specify whether the connection can automatically reconnect.
    /// </summary>
    public bool CanReconnect => _canReconnect;

    public int RateLimit { get; init; }
    public TimeSpan RateLimitWindow { get; init; } = TimeSpan.FromSeconds(1);

    private readonly bool _canReconnect = true;
}