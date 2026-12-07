using System.Net.Security;
using System.Runtime.InteropServices;
using NTon.Adnl.Connections.Quic.Interop;

namespace NTon.Adnl.Tests;

internal class MsQuicApiMock(IMsQuicApiSafe apiSafe) : IMsQuicApi
{
    public unsafe void SetContext(MsQuicComponent component, void* context)
        => apiSafe.SetContext(component, (nint)context);
    public unsafe void* GetContext(MsQuicComponent component)
        => (void*)apiSafe.GetContext(component);
    public unsafe void SetCallbackHandler(MsQuicComponent component, void* callback, GCHandle context)
        => apiSafe.SetCallbackHandler(component, (nint)callback, context);
    public QuicStatus SetParam<T>(MsQuicComponent component, uint param, ref T value)
        where T : unmanaged
        => apiSafe.SetParam(component, param, ref value);
    public QuicStatus GetParam<T>(MsQuicComponent component, uint parameter, out T value)
        where T : unmanaged
        => apiSafe.GetParam(component, parameter, out value);
    public unsafe QuicStatus RegistrationOpen(
        MsQuicRegistrationFactory registrationFactory,
        string appName,
        QuicExecutionProfile executionProfile,
        out QuicHandle* quicHandle
    )
    {
        QuicStatus status = apiSafe.RegistrationOpen(
            registrationFactory,
            appName,
            executionProfile,
            out nint ptr
        );
        quicHandle = (QuicHandle*)ptr;

        return status;
    }
    public void RegistrationClose(MsQuicRegistration registration) => apiSafe.RegistrationClose(registration);
    public void RegistrationShutdown(
        MsQuicRegistration registration,
        QuicConnectionShutdownFlags flags,
        ulong errorCode
    )  => apiSafe.RegistrationShutdown(registration, flags, errorCode);
    public unsafe QuicStatus ConfigurationOpen(
        MsQuicRegistration registration,
        SslApplicationProtocol alpn,
        QuicSettings settings,
        out QuicHandle* quicHandle
    )
    {
        QuicStatus status = apiSafe.ConfigurationOpen(
            registration,
            alpn,
            settings,
            out nint ptr
        );
        quicHandle = (QuicHandle*)ptr;

        return status;
    }
    public void ConfigurationClose(MsQuicConfiguration configuration) => apiSafe.ConfigurationClose(configuration);
    public QuicStatus ConfigurationLoadCredential(
        MsQuicConfiguration configuration,
        QuicCredentialConfig config
    )  => apiSafe.ConfigurationLoadCredential(configuration, config);
    public unsafe QuicStatus ListenerOpen(
        MsQuicRegistration registration,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicListenerEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    )
    {
        QuicStatus status = apiSafe.ListenerOpen(
            registration,
            (nint)callback,
            context,
            out nint ptr
        );
        quicHandle = (QuicHandle*)ptr;

        return status;
    }
    public void ListenerClose(MsQuicListener listener) => apiSafe.ListenerClose(listener);
    public QuicStatus ListenerStart(MsQuicListener listener, SslApplicationProtocol alpn, QuicAddr localEndPoint)
        => apiSafe.ListenerStart(listener, alpn, localEndPoint);
    public void ListenerStop(MsQuicListener listener) => apiSafe.ListenerStop(listener);
    public unsafe QuicStatus ConnectionOpen(
        MsQuicRegistration registration,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicConnectionEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    )
    {
        QuicStatus status = apiSafe.ConnectionOpen(
            registration,
            (nint)callback,
            context,
            out nint ptr
        );
        quicHandle = (QuicHandle*)ptr;

        return status;
    }
    public void ConnectionClose(MsQuicConnection connection) => apiSafe.ConnectionClose(connection);
    public void ConnectionShutdown(MsQuicConnection connection, QuicConnectionShutdownFlags flags, ulong errorCode)
        => apiSafe.ConnectionShutdown(connection, flags, errorCode);
    public QuicStatus ConnectionStart(
        MsQuicConnection connection,
        MsQuicConfiguration configuration,
        ushort addressFamily,
        string? serverName,
        ushort serverPort
    ) => apiSafe.ConnectionStart(connection, configuration, addressFamily, serverName, serverPort);
    public QuicStatus ConnectionSetConfiguration(MsQuicConnection connection, MsQuicConfiguration configuration)
        => apiSafe.ConnectionSetConfiguration(connection, configuration);
    public unsafe QuicStatus StreamOpen(
        MsQuicConnection connection,
        QuicStreamOpenFlags flags,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicStreamEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    )
    {
        QuicStatus status = apiSafe.StreamOpen(
            connection,
            flags,
            (nint)callback,
            context,
            out nint ptr
        );
        quicHandle = (QuicHandle*)ptr;

        return status;
    }
    public void StreamClose(MsQuicStream stream) => apiSafe.StreamClose(stream);
    public QuicStatus StreamStart(MsQuicStream stream, QuicStreamStartFlags flags)
        => apiSafe.StreamStart(stream, flags);
    public QuicStatus StreamShutdown(MsQuicStream stream, QuicStreamShutdownFlags flags, ulong errorCode)
        => apiSafe.StreamShutdown(stream, flags, errorCode);
    public unsafe QuicStatus StreamSend(
        MsQuicStream stream,
        QuicBuffer* buffers,
        uint buffersCount,
        QuicSendFlags flags = default,
        void* context = null
    ) => apiSafe.StreamSend(stream, (nint)buffers, buffersCount, flags, (nint)context);
}