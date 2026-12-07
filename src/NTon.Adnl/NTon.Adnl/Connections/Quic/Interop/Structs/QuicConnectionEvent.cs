using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// QUIC connection events and the corresponding payload.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html"/>
[StructLayout(LayoutKind.Sequential)]
public ref struct QuicConnectionEvent
{
    /// <summary>
    /// The QUIC_CONNECTION_EVENT_TYPE that indicates which type of event this is,
    /// and which payload to reference (if any) for additional information.
    /// </summary>
    public readonly QuicConnectionEventType Type;

    /// <summary>
    /// The payload for QUIC connection events.
    /// </summary>
    public QuicConnectionEventData Data;
}

[StructLayout(LayoutKind.Explicit)]
public ref struct QuicConnectionEventData
{
    /// <inheritdoc cref="QuicConnectedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicConnectedData Connected;

    /// <inheritdoc cref="QuicShutdownByTransportData" path="/summary"/>
    [FieldOffset(0)]
    public QuicShutdownByTransportData ShutdownByTransport;

    /// <inheritdoc cref="QuicShutdownByPeerData" path="/summary"/>
    [FieldOffset(0)]
    public QuicShutdownByPeerData ShutdownByPeer;

    /// <inheritdoc cref="QuicShutdownCompleteData" path="/summary"/>
    [FieldOffset(0)]
    public QuicShutdownCompleteData ShutdownComplete;

    /// <inheritdoc cref="QuicAddressChangedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicAddressChangedData LocalAddressChanged;

    /// <inheritdoc cref="QuicAddressChangedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicAddressChangedData PeerAddressChanged;

    /// <inheritdoc cref="QuicPeerStreamStartedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicPeerStreamStartedData PeerStreamStarted;

    /// <inheritdoc cref="QuicStreamsAvailableData" path="/summary"/>
    [FieldOffset(0)]
    public QuicStreamsAvailableData StreamsAvailable;

    /// <inheritdoc cref="QuicIdealProcessorChangedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicIdealProcessorChangedData IdealProcessorChanged;

    /// <inheritdoc cref="QuicDatagramStateChangedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicDatagramStateChangedData DatagramStateChanged;

    /// <inheritdoc cref="QuicDatagramReceivedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicDatagramReceivedData DatagramReceived;

    /// <inheritdoc cref="QuicDatagramSendStateChangedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicDatagramSendStateChangedData DatagramSendStateChanged;

    /// <inheritdoc cref="QuicResumedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicResumedData Resumed;

    /// <inheritdoc cref="QuicResumptionTicketReceivedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicResumptionTicketReceivedData ResumptionTicketReceived;

    /// <inheritdoc cref="QuicPeerCertificateReceivedData" path="/summary"/>
    [FieldOffset(0)]
    public QuicPeerCertificateReceivedData PeerCertificateReceived;
}

/// <summary>
/// Additional state can be found in the CONNECTED struct/union.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicConnectedData
{
    /// <summary>
    /// A flag that indicates if a previous TLS session was successfully resumed.
    /// </summary>
    public byte SessionResumed { get; init; }

    /// <summary>
    /// The length of the NegotiatedAlpn field.
    /// </summary>
    public byte NegotiatedAlpnLength { get; init; }

    /// <summary>
    /// The buffer (not null terminated) that holds the ALPN that was negotiated during the handshake.
    /// </summary>
    public byte* NegotiatedAlpn { get; init; }

    /// <inheritdoc cref="SessionResumed"/>
    public bool IsSessionResumed => SessionResumed != 0;
    public string GetNegotiatedAlpn()
    {
        if (NegotiatedAlpn is null || NegotiatedAlpnLength == 0)
            return string.Empty;

        return Encoding.UTF8.GetString(NegotiatedAlpn, NegotiatedAlpnLength);
    }
}

/// <summary>
/// Additional status can be found in the SHUTDOWN_INITIATED_BY_TRANSPORT struct/union.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicShutdownByTransportData
{
    /// <summary>
    /// The platform status code that indicates the reason for the shutdown.
    /// </summary>
    public int Status { get; init; }

    /// <summary>
    /// The wire format error code that indicates the reason for the shutdown.
    /// </summary>
    public ulong ErrorCode { get; init; }
}

/// <summary>
/// Error code is found in the SHUTDOWN_INITIATED_BY_PEER struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#shutdown_initiated_by_peer"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicShutdownByPeerData
{
    /// <summary>
    /// The error code received from the peer for the shutdown.
    /// </summary>
    public ulong ErrorCode { get; init; }
}

/// <summary>
/// Various state flags are contained in the SHUTDOWN_COMPLETE struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#shutdown_complete"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicShutdownCompleteData
{
    /// <summary>
    /// A flag indicating if the QUIC handshake completed before the connection was shutdown.
    /// </summary>
    public bool HandshakeCompleted
    {
        get => (_flags & 1) != 0;
        init => _flags = (byte)(value ? _flags | 1 : _flags & ~1);
    }

    /// <summary>
    /// A flag indicating if the peer explicitly acknowledged the connection shutdown.
    /// </summary>
    public bool PeerAcknowledgedShutdown
    {
        get => (_flags & 2) != 0;
        init => _flags = (byte)(value ? _flags | 2 : _flags & ~2);
    }

    /// <summary>
    /// A flag indicating that the application called <see cref="QuicApiTable.ConnectionClose"/> on this connection.
    /// </summary>
    public bool AppCloseInProgress
    {
        get => (_flags & 4) != 0;
        init => _flags = (byte)(value ? _flags | 4 : _flags & ~4);
    }

    private readonly byte _flags;
}

/// <summary>
/// New local address is passed in the LOCAL_ADDRESS_CHANGED/PEER_ADDRESS_CHANGED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#local_address_changed"/>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#peer_address_changed"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicAddressChangedData
{
    /// <summary>
    /// The new peer IP address.
    /// </summary>
    public QuicAddr* Address { get; init; }
}

/// <summary>
/// Details of the new stream are passed in the PEER_STREAM_STARTED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#peer_stream_started"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicPeerStreamStartedData
{
    /// <summary>
    /// A handle to the newly peer-created stream.
    /// </summary>
    public QuicHandle* Stream { get; init; }

    /// <inheritdoc cref="QuicStreamOpenFlags" path="/summary"/>
    public QuicStreamOpenFlags Flags { get; init; }
}

/// <summary>
/// New stream counts are passed in the STREAMS_AVAILABLE struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#streams_available"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicStreamsAvailableData
{
    /// <summary>
    /// The number of bidirectional streams the peer is willing to accept.
    /// </summary>
    public ushort BidirectionalCount  { get; init; }

    /// <summary>
    /// The number of unidirectional streams the peer is willing to accept.
    /// </summary>
    public ushort UnidirectionalCount  { get; init; }
}

/// <summary>
/// The new processor number is passed in the IDEAL_PROCESSOR_CHANGED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#ideal_processor_changed"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicIdealProcessorChangedData
{
    /// <summary>
    /// The processor number that should be ideally used for processing the connection.
    /// </summary>
    public ushort IdealProcessor  { get; init; }
}

/// <summary>
/// New datagram state is passed in the DATAGRAM_STATE_CHANGED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#datagram_state_changed"/>
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct QuicDatagramStateChangedData
{
    /// <inheritdoc cref="SendEnabled"/>
    public bool IsSendEnabled => SendEnabled != 0;

    /// <summary>
    /// A flag that indicates datagrams are allowed to be sent.
    /// </summary>
    public byte SendEnabled { get; init; }

    /// <summary>
    /// When enabled, indicates the maximum length of a single datagram that can fit in a packet.
    /// </summary>
    public ushort MaxSendLength { get; init; }
}

/// <summary>
/// Unreliable datagram buffer and metadata are passed in the DATAGRAM_RECEIVED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#datagram_received"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicDatagramReceivedData
{
    /// <summary>
    /// Contains a pointer to the received data along with the length of the data.
    /// </summary>
    public QuicBuffer* Buffer { get; init; }

    /// <inheritdoc cref="QuicReceiveFlags" path="/summary"/>
    public QuicReceiveFlags Flags { get; init; }
}

/// <summary>
/// Unreliable datagram send state is passed in the SEND_STATE_CHANGED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#send_state_changed"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicDatagramSendStateChangedData
{
    /// <summary>
    /// The context pointer passed into DatagramSend as ClientSendContext.
    /// </summary>
    public void* ClientContext { get; init; }

    /// <inheritdoc cref="QuicDatagramSendState" path="/summary"/>
    public QuicDatagramSendState State { get; init; }
}

/// <summary>
/// Connection resumption state is passed in the Resumed struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#resumed"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicResumedData
{
    /// <summary>
    /// The length of the <see cref="ResumptionState"/> buffer.
    /// </summary>
    public ushort ResumptionStateLength { get; init; }

    /// <summary>
    /// The resumption ticket data previously sent to the client via <see cref="QuicApiTable.ConnectionSendResumptionTicket"/>.
    /// </summary>
    public byte* ResumptionState { get; init; }
    public ReadOnlySpan<byte> GetResumptionStateSpan()
    {
        if (ResumptionState is null || ResumptionStateLength == 0)
            return ReadOnlySpan<byte>.Empty;

        return new(ResumptionState, ResumptionStateLength);
    }
}

/// <summary>
/// Resumption ticket state is passed in the RESUMPTION_TICKET_RECEIVED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#resumption_ticket_received"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicResumptionTicketReceivedData
{
    /// <summary>
    /// The length of the <see cref="ResumptionTicket"/> buffer.
    /// </summary>
    public uint ResumptionTicketLength { get; init; }

    /// <summary>
    /// The resumption ticket data received from the server.
    /// For a client to later resume the session in a new connection,
    /// it must pass this data to the new connection via the <see cref="QuicParamConnection.ResumptionTicket"/> parameter.
    /// </summary>
    public byte* ResumptionTicket { get; init; }
    public ReadOnlySpan<byte> GetResumptionTicketSpan()
    {
        if (ResumptionTicket is null || ResumptionTicketLength == 0)
            return ReadOnlySpan<byte>.Empty;

        return new(ResumptionTicket, (int)ResumptionTicketLength);
    }
}

/// <summary>
/// The peer certificate and related data is passed in the PEER_CERTIFICATE_RECEIVED struct/union.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CONNECTION_EVENT.html#peer_certificate_received"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicPeerCertificateReceivedData
{
    /// <summary>
    /// Pointer to a platform/TLS specific certificate. Valid only during the callback.
    /// If <see cref="QuicCredentialFlags.UsePortableCertificates"/> was specified in the <see cref="QuicCredentialConfig"/>,
    /// this will be a <see cref="QuicBuffer"/> containing the DER (binary) encoded remote X.509 certificate.
    /// </summary>
    public void* Certificate { get; init; }

    /// <summary>
    /// Bit flag of errors encountered when doing deferring validation of the certificate.
    /// Valid only with <see cref="QuicCredentialFlags.DeferCertificateValidation"/> flag specified upfront.
    /// Only supported with Schannel currently.
    /// </summary>
    public uint DeferredErrorFlags { get; init; }

    /// <summary>
    /// Most severe error status when doing deferred validation of the certificate.
    /// Valid only with <see cref="QuicCredentialFlags.DeferCertificateValidation"/> flag specified upfront.
    /// </summary>
    public int DeferredStatus { get; init; }

    /// <summary>
    /// Pointer to a platform/TLS specific certificate chain. Valid only during the callback.
    /// If <see cref="QuicCredentialFlags.UsePortableCertificates"/> was specified in the <see cref="QuicCredentialConfig"/>,
    /// this will be a <see cref="QuicBuffer"/> containing the PKCS #7 DER (binary) encoded certificate chain.
    /// </summary>
    public void* Chain { get; init; }
    public void* RawPublicKey { get; init; }
    public X509Certificate2? GetCertificate()
    {
        nint certificatePtr = (nint)Certificate;

        if (certificatePtr != nint.Zero)
        {
            QuicBuffer* buffer = (QuicBuffer*)Certificate;
            int length = (int)buffer->Length;

            switch (length)
            {
                case < 0:
                    throw new MsQuicException($"Invalid QuicBuffer length '{length}'.");
                case > 0:
                    return X509CertificateLoader.LoadCertificate(buffer->Span);
            }
        }

        return null;
    }
    public PublicKey? GetRawPublicKey()
    {
        nint rpkPtr = (nint)RawPublicKey;

        if (rpkPtr != nint.Zero)
        {
            QuicBuffer* buffer = (QuicBuffer*)RawPublicKey;
            int length = (int)buffer->Length;

            switch (length)
            {
                case < 0:
                    throw new MsQuicException($"Invalid QuicBuffer length '{length}'.");
                case > 0:
                    return PublicKey.CreateFromSubjectPublicKeyInfo(buffer->Span, out _);
            }
        }

        return null;
    }
}