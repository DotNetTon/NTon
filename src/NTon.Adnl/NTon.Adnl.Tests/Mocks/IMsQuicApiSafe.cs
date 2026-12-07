using System.Net.Security;
using System.Runtime.InteropServices;
using NTon.Adnl.Connections.Quic.Interop;

namespace NTon.Adnl.Tests;

internal interface IMsQuicApiSafe
{
    /// <inheritdoc cref="IMsQuicApi.SetContext"/>
    void SetContext(MsQuicComponent component, nint context);

    /// <inheritdoc cref="IMsQuicApi.GetContext"/>
    nint GetContext(MsQuicComponent component);

    /// <inheritdoc cref="IMsQuicApi.SetCallbackHandler"/>
    void SetCallbackHandler(MsQuicComponent component, nint callback, GCHandle context);

    /// <inheritdoc cref="IMsQuicApi.SetParam"/>
    QuicStatus SetParam<T>(MsQuicComponent component, uint param, ref T value)
        where T : unmanaged;

    /// <inheritdoc cref="IMsQuicApi.GetParam"/>
    QuicStatus GetParam<T>(MsQuicComponent component, uint parameter, out T value)
        where T : unmanaged;

    /// <inheritdoc cref="IMsQuicApi.RegistrationOpen"/>
    QuicStatus RegistrationOpen(
        MsQuicRegistrationFactory registrationFactory,
        string appName,
        QuicExecutionProfile executionProfile,
        out nint quicHandle
    );

    /// <inheritdoc cref="IMsQuicApi.RegistrationClose"/>
    void RegistrationClose(MsQuicRegistration registration);

    /// <inheritdoc cref="IMsQuicApi.RegistrationShutdown"/>
    void RegistrationShutdown(MsQuicRegistration registration, QuicConnectionShutdownFlags flags, ulong errorCode);

    /// <inheritdoc cref="IMsQuicApi.ConfigurationOpen"/>
    QuicStatus ConfigurationOpen(
        MsQuicRegistration registration,
        SslApplicationProtocol alpn,
        QuicSettings settings,
        out nint quicHandle
    );

    /// <inheritdoc cref="IMsQuicApi.ConfigurationClose"/>
    void ConfigurationClose(MsQuicConfiguration configuration);

    /// <inheritdoc cref="IMsQuicApi.ConfigurationLoadCredential"/>
    QuicStatus ConfigurationLoadCredential(MsQuicConfiguration configuration, QuicCredentialConfig config);

    /// <inheritdoc cref="IMsQuicApi.ListenerOpen"/>
    QuicStatus ListenerOpen(
        MsQuicRegistration registration,
        nint callback,
        GCHandle context,
        out nint quicHandle
    );

    /// <inheritdoc cref="IMsQuicApi.ListenerClose"/>
    void ListenerClose(MsQuicListener listener);

    /// <inheritdoc cref="IMsQuicApi.ListenerStart"/>
    QuicStatus ListenerStart(MsQuicListener listener, SslApplicationProtocol alpn, QuicAddr localEndPoint);

    /// <inheritdoc cref="IMsQuicApi.ListenerStop"/>
    void ListenerStop(MsQuicListener listener);

    /// <inheritdoc cref="IMsQuicApi.ConnectionOpen"/>
    QuicStatus ConnectionOpen(
        MsQuicRegistration registration,
        nint callback,
        GCHandle context,
        out nint quicHandle
    );

    /// <inheritdoc cref="IMsQuicApi.ConnectionClose"/>
    void ConnectionClose(MsQuicConnection connection);

    /// <inheritdoc cref="IMsQuicApi.ConnectionShutdown"/>
    void ConnectionShutdown(MsQuicConnection connection, QuicConnectionShutdownFlags flags, ulong errorCode);

    /// <inheritdoc cref="IMsQuicApi.ConnectionStart"/>
    QuicStatus ConnectionStart(
        MsQuicConnection connection,
        MsQuicConfiguration configuration,
        ushort addressFamily,
        string? serverName,
        ushort serverPort
    );

    /// <inheritdoc cref="IMsQuicApi.ConnectionSetConfiguration"/>
    QuicStatus ConnectionSetConfiguration(MsQuicConnection connection, MsQuicConfiguration configuration);

    /// <inheritdoc cref="IMsQuicApi.StreamOpen"/>
    QuicStatus StreamOpen(
        MsQuicConnection connection,
        QuicStreamOpenFlags flags,
        nint callback,
        GCHandle context,
        out nint quicHandle
    );

    /// <inheritdoc cref="IMsQuicApi.StreamClose"/>
    void StreamClose(MsQuicStream stream);

    /// <inheritdoc cref="IMsQuicApi.StreamStart"/>
    QuicStatus StreamStart(MsQuicStream stream, QuicStreamStartFlags flags);

    /// <inheritdoc cref="IMsQuicApi.StreamShutdown"/>
    QuicStatus StreamShutdown(MsQuicStream stream, QuicStreamShutdownFlags flags, ulong errorCode);

    /// <inheritdoc cref="IMsQuicApi.StreamSend"/>
    QuicStatus StreamSend(
        MsQuicStream stream,
        nint buffers,
        uint buffersCount,
        QuicSendFlags flags,
        nint context
    );
}