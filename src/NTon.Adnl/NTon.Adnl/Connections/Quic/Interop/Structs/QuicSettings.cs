using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_SETTINGS.html"/>
[StructLayout(LayoutKind.Sequential)]
public readonly record struct QuicSettings
{
    private readonly ulong _isSetFlags;

    /// <summary>
    /// Maximum number of bytes to encrypt with a single 1-RTT encryption key before initiating key update.
    /// </summary>
    /// <remarks>Default value: 274,877,906,944.</remarks>
    public ulong MaxBytesPerKey
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 0; }
    }

    /// <summary>
    /// How long a handshake can idle before it is discarded.
    /// </summary>
    /// <remarks>Default value: 10,000.</remarks>
    public ulong HandshakeIdleTimeoutMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 1; }
    }

    /// <summary>
    /// How long a connection can go idle before it is gracefully shut down.
    /// 0 to disable timeout.
    /// </summary>
    /// <remarks>Default value: 30,000.</remarks>
    public ulong IdleTimeoutMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 2; }
    }

    /// <summary>
    /// The time in microseconds to wait before reattempting MTU probing if max was not reached.
    /// </summary>
    /// <remarks>Default value: 600,000,000.</remarks>
    public ulong MtuDiscoverySearchCompleteTimeoutUs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 3; }
    }

    /// <summary>
    /// How much client TLS data to buffer.
    /// If the application expects large client certificates, or long client certificate chains, this value should be increased.
    /// </summary>
    /// <remarks>Default value: 4,096.</remarks>
    public uint TlsClientMaxSendBuffer
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 4; }
    }

    /// <summary>
    /// How much server TLS data to buffer.
    /// If the application expects very large server certificates, or long server certificate chains, this value should be increased.
    /// </summary>
    /// <remarks>Default value: 8,192.</remarks>
    public uint TlsServerMaxSendBuffer
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 5; }
    }

    /// <summary>
    /// Initial stream receive flow control window size. This applies to all stream types.
    /// Limits for specific stream types can be set using <see cref="StreamRecvWindowBidirLocalDefault"/>,
    /// <see cref="StreamRecvWindowBidirRemoteDefault"/> and <see cref="StreamRecvWindowUnidiDefault"/>.
    /// The value must be a power of 2.
    /// </summary>
    /// <remarks>Default value: 65,536.</remarks>
    public uint StreamRecvWindowDefault
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 6; }
    }

    /// <summary>
    /// Stream initial buffer size.
    /// </summary>
    /// <remarks>Default value: 4,096.</remarks>
    public uint StreamRecvBufferDefault
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 7; }
    }

    /// <summary>
    /// Connection-wide flow control window.
    /// </summary>
    /// <remarks>Default value: 16,777,216.</remarks>
    public uint ConnFlowControlWindow
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 8; }
    }

    /// <summary>
    /// The maximum queue delay (in microseconds) allowed for a worker thread.
    /// This affects loss detection and probe timeouts.
    /// </summary>
    /// <remarks>Default value: 250,000.</remarks>
    public uint MaxWorkerQueueDelayUs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 9; }
    }

    /// <summary>
    /// The maximum number of stateless operations that may be queued on a worker at any one time.
    /// </summary>
    /// <remarks>Default value: 16.</remarks>
    public uint MaxStatelessOperations
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 10; }
    }

    /// <summary>
    /// The size (in packets) of the initial congestion window for a connection.
    /// </summary>
    /// <remarks>Default value: 10.</remarks>
    public uint InitialWindowPackets
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 11; }
    }

    /// <summary>
    /// Reset congestion control after being idle SendIdleTimeoutMs milliseconds.
    /// </summary>
    /// <remarks>Default value: 1000.</remarks>
    public uint SendIdleTimeoutMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 12; }
    }

    /// <summary>
    /// Initial RTT estimate.
    /// </summary>
    /// <remarks>Default value: 333.</remarks>
    public uint InitialRttMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 13; }
    }

    /// <summary>
    /// How long to wait after receiving data before sending an ACK.
    /// This controls batch sending ACKs, to get higher throughput with less overhead.
    /// Too long causes retransmits from the peer, too short wastefully sends ACKs.
    /// </summary>
    /// <remarks>Default value: 25.</remarks>
    public uint MaxAckDelayMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 14; }
    }

    /// <summary>
    /// How long to wait for an ACK before declaring a path dead and disconnecting.
    /// </summary>
    /// <remarks>Default value: 16,000.</remarks>
    public uint DisconnectTimeoutMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 15; }
    }

    /// <summary>
    /// How often to send PING frames to keep a connection alive.
    /// This also helps keep NAT table entries from expiring.
    /// </summary>
    /// <remarks>Default value: 0 (disabled).</remarks>
    public uint KeepAliveIntervalMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 16; }
    }

    /// <summary>
    /// QUIC_CONGESTION_CONTROL_ALGORITHM
    /// </summary>
    /// <remarks>Default value: 0.</remarks>
    public ushort CongestionControlAlgorithm
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 17; }
    }

    /// <summary>
    /// Number of bidirectional streams to allow the peer to open.
    /// Must be non-zero to allow the peer to open any streams at all.
    /// </summary>
    /// <remarks>Default value: 0.</remarks>
    public ushort PeerBidiStreamCount
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 18; }
    }

    /// <summary>
    /// Number of unidirectional streams to allow the peer to open.
    /// Must be non-zero to allow the peer to open any streams at all.
    /// </summary>
    /// <remarks>Default value: 0.</remarks>
    public ushort PeerUnidiStreamCount
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 19; }
    }

    /// <summary>
    /// The maximum number of stateless operations that may be queued on a binding at any one time.
    /// </summary>
    /// <remarks>Default value: 100.</remarks>
    public ushort MaxBindingStatelessOperations
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 20; }
    }

    /// <summary>
    /// The time limit between operations for the same endpoint, in milliseconds.
    /// </summary>
    /// <remarks>Default value: 100.</remarks>
    public ushort StatelessOperationExpirationMs
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 21; }
    }

    /// <summary>
    /// The minimum MTU supported by a connection.
    /// This will be used as the starting MTU.
    /// </summary>
    /// <remarks>Default value: 1248.</remarks>
    public ushort MinimumMtu
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 22; }
    }

    /// <summary>
    /// The maximum MTU supported by a connection.
    /// This will be the maximum probed value.
    /// </summary>
    /// <remarks>Default value: 1500.</remarks>
    public ushort MaximumMtu
    {
        get;
        init { field = value; _isSetFlags |= 1UL << 23; }
    }

    public readonly byte _bitfield;

    /// <summary>
    /// Buffer send data within MsQuic instead of holding application buffers until sent data is acknowledged.
    /// </summary>
    /// <remarks>Default value: TRUE.</remarks>
    public byte SendBufferingEnabled
    {
        get => (byte)(_bitfield & 0x1u);
        init => _bitfield = (byte)((_bitfield & ~0x1u) | (value & 0x1u));
    }

    /// <summary>
    /// Pace sending to avoid overfilling buffers on the path.
    /// </summary>
    /// <remarks>Default value: TRUE.</remarks>
    public byte PacingEnabled
    {
        get => (byte)((_bitfield >> 1) & 0x1u);
        init => _bitfield = (byte)((_bitfield & ~(0x1u << 1)) | ((value & 0x1u) << 1));
    }

    /// <summary>
    /// Enable clients to migrate IP addresses and tuples.
    /// Requires the server to be behind a cooperative load-balancer, or behind no load-balancer.
    /// </summary>
    /// <remarks>Default value: TRUE.</remarks>
    public byte MigrationEnabled
    {
        get => (byte)((_bitfield >> 2) & 0x1u);
        init => _bitfield = (byte)((_bitfield & ~(0x1u << 2)) | ((value & 0x1u) << 2));
    }

    /// <summary>
    /// Advertise support for QUIC datagram extension.
    /// Both sides of a connection need to set this to TRUE for DatagramSend to be functional and supported.
    /// </summary>
    /// <remarks>Default value: FALSE.</remarks>
    public byte DatagramReceiveEnabled
    {
        get => (byte)((_bitfield >> 3) & 0x1u);
        init => _bitfield = (byte)((_bitfield & ~(0x1u << 3)) | ((value & 0x1u) << 3));
    }

    /// <summary>
    /// Server only. Controls resumption tickets and/or 0-RTT server support.
    /// QUIC_SERVER_RESUME_ONLY enables sending and receiving TLS resumption tickets.
    /// The server app must call ConnectionSendResumptionTicket to send a resumption ticket to the client.
    /// QUIC_SERVER_RESUME_AND_ZERORTT enables sending and receiving TLS resumption tickets and generating 0-RTT keys and receiving 0-RTT payloads.
    /// The server app may decide accept/reject each 0-RTT payload individually.
    /// </summary>
    /// <remarks>Default value: QUIC_SERVER_NO_RESUME (disabled).</remarks>
    public byte ServerResumptionLevel
    {
        get => (byte)((_bitfield >> 4) & 0x3u);
        init => _bitfield = (byte)((_bitfield & ~(0x3u << 4)) | ((value & 0x3u) << 4));
    }

    /// <summary>
    /// Advertise support for QUIC Grease Bit Extension.
    /// Both sides of a connection need to set this to TRUE for receiving and sending necessary transport parameter.
    /// </summary>
    /// <remarks>Default value: FALSE.</remarks>
    public byte GreaseQuicBitEnabled
    {
        get => (byte)((_bitfield >> 6) & 0x1u);
        init => _bitfield = (byte)((_bitfield & ~(0x1u << 6)) | ((value & 0x1u) << 6));
    }

    /// <summary>
    /// Enable sender-side ECN support.
    /// The connection will validate and react to ECN feedback from peer.
    /// </summary>
    /// <remarks>Default value: FALSE.</remarks>
    public byte EcnEnabled
    {
        get => (byte)((_bitfield >> 7) & 0x1u);
        init => _bitfield = (byte)((_bitfield & ~(0x1u << 7)) | ((value & 0x1u) << 7));
    }

    /// <summary>
    /// The maximum number of operations to drain per connection quantum.
    /// </summary>
    /// <remarks>Default value: 16.</remarks>
    public byte MaxOperationsPerDrain { get; init; }

    /// <summary>
    /// The number of MTU probes to retry before exiting MTU probing.
    /// </summary>
    /// <remarks>Default value: 3.</remarks>
    public byte MtuDiscoveryMissingProbeCount { get; init; }

    /// <summary>
    /// Idle timeout period after which the destination CID is updated before sending again.
    /// </summary>
    /// <remarks>Default value: 20,000.</remarks>
    public uint DestCidUpdateIdleTimeoutMs { get; init; }

    private readonly ulong _flags;

    /// <summary>
    /// Initial stream receive flow control window size for locally initiated bidirectional streams.
    /// If set, this value overwrites the <see cref="StreamRecvWindowDefault"/>.
    /// </summary>
    /// <remarks>Default value: 0 (no overwrite).</remarks>
    public uint StreamRecvWindowBidirLocalDefault { get; init; }

    /// <summary>
    /// Initial stream receive flow control window size for remotely initiated bidirectional streams.
    /// If set, this value overwrites the <see cref="StreamRecvWindowDefault"/>.
    /// </summary>
    /// <remarks>Default value: 0 (no overwrite).</remarks>
    public uint StreamRecvWindowBidirRemoteDefault { get; init; }

    /// <summary>
    /// Initial stream receive flow control window size for remotely initiated unidirectional streams.
    /// If set, this value overwrites the <see cref="StreamRecvWindowDefault"/>.
    /// </summary>
    /// <remarks>Default value: 0 (no overwrite).</remarks>
    public uint StreamRecvWindowUnidiDefault { get; init; }
}