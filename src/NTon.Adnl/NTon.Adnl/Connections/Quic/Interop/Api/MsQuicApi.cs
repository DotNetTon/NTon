using System.Net.Security;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NTon.Adnl.Connections.Quic.Interop;

internal unsafe class MsQuicApi(QuicApiTable* apiTable) : IMsQuicApi
{
    private static readonly uint SettingsSize = (uint)Marshal.SizeOf<QuicSettings>();
    public void SetContext(MsQuicComponent component, void* context)
    {
        bool success = false;

        try
        {
            component.DangerousAddRef(ref success);
            apiTable->SetContext(component.Handle, context);
        }
        finally
        {
            if (success)
                component.DangerousRelease();
        }
    }
    public void* GetContext(MsQuicComponent component)
    {
        bool success = false;

        try
        {
            component.DangerousAddRef(ref success);

            return apiTable->GetContext(component.Handle);
        }
        finally
        {
            if (success)
                component.DangerousRelease();
        }
    }
    public void SetCallbackHandler(MsQuicComponent component, void* callback, GCHandle context)
    {
        bool success = false;

        try
        {
            component.DangerousAddRef(ref success);
            apiTable->SetCallbackHandler(component.Handle, callback, (void*)GCHandle.ToIntPtr(context));
        }
        catch
        {
            if (context.IsAllocated)
                context.Free();

            throw;
        }
        finally
        {
            if (success)
                component.DangerousRelease();
        }
    }
    public QuicStatus SetParam<T>(MsQuicComponent component, uint parameter, ref T value)
        where T : unmanaged
    {
        fixed (T* ptr = &value)
        {
            bool success = false;

            try
            {
                component.DangerousAddRef(ref success);

                return apiTable->SetParam(component.Handle, parameter, (uint)sizeof(T), ptr);
            }
            finally
            {
                if (success)
                    component.DangerousRelease();
            }
        }
    }
    public QuicStatus GetParam<T>(MsQuicComponent component, uint parameter, out T value)
        where T : unmanaged
    {
        bool success = false;
        uint length = (uint)sizeof(T);

        fixed (T* valuePtr = &value)
        {
            try
            {
                component.DangerousAddRef(ref success);

                return apiTable->GetParam(component.Handle, parameter, &length, valuePtr);
            }
            finally
            {
                if (success)
                    component.DangerousRelease();
            }
        }
    }
    public QuicStatus RegistrationOpen(
        MsQuicRegistrationFactory registrationFactory,
        string appName,
        QuicExecutionProfile executionProfile,
        out QuicHandle* quicHandle
    )
    {
        byte* pAppName = Utf8StringMarshaller.ConvertToUnmanaged(appName);
        QuicRegistrationConfig config = new()
        {
            AppName = (sbyte*)pAppName,
            ExecutionProfile = executionProfile
        };
        bool success = false;

        try
        {
            registrationFactory.DangerousAddRef(ref success);

            return apiTable->RegistrationOpen(&config, out quicHandle);
        }
        finally
        {
            Utf8StringMarshaller.Free(pAppName);

            if (success)
                registrationFactory.DangerousRelease();
        }
    }
    public void RegistrationClose(MsQuicRegistration registration)
    {
        bool success = false;

        try
        {
            registration.DangerousAddRef(ref success);
            apiTable->RegistrationClose(registration.Handle);
        }
        finally
        {
            if (success)
                registration.DangerousRelease();
        }
    }
    public void RegistrationShutdown(
        MsQuicRegistration registration,
        QuicConnectionShutdownFlags flags,
        ulong errorCode
    )
    {
        bool success = false;

        try
        {
            registration.DangerousAddRef(ref success);
            apiTable->RegistrationShutdown(registration.Handle, flags, errorCode);
        }
        finally
        {
            if (success)
                registration.DangerousRelease();
        }
    }
    public QuicStatus ConfigurationOpen(
        MsQuicRegistration registration,
        SslApplicationProtocol alpn,
        QuicSettings settings,
        out QuicHandle* quicHandle
    )
    {
        fixed (byte* alpnPtr = &MemoryMarshal.GetReference(alpn.Protocol.Span))
        {
            bool success = false;
            QuicBuffer buffer = new()
            {
                Length = (uint)alpn.Protocol.Length,
                Buffer = alpnPtr
            };

            try
            {
                registration.DangerousAddRef(ref success);

                return apiTable->ConfigurationOpen(
                    registration.Handle,
                    &buffer,
                    1,
                    &settings,
                    SettingsSize,
                    null,
                    out quicHandle
                );
            }
            finally
            {
                if (success)
                    registration.DangerousRelease();
            }
        }
    }
    public void ConfigurationClose(MsQuicConfiguration configuration)
    {
        bool success = false;

        try
        {
            configuration.DangerousAddRef(ref success);
            apiTable->ConfigurationClose(configuration.Handle);
        }
        finally
        {
            if (success)
                configuration.DangerousRelease();
        }
    }
    public QuicStatus ConfigurationLoadCredential(MsQuicConfiguration configuration, QuicCredentialConfig config)
    {
        bool success = false;

        try
        {
            configuration.DangerousAddRef(ref success);

            return apiTable->ConfigurationLoadCredential(configuration.Handle, &config);
        }
        finally
        {
            if (success)
                configuration.DangerousRelease();
        }
    }
    public QuicStatus ListenerOpen(
        MsQuicRegistration registration,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicListenerEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    )
    {
        bool success = false;

        try
        {
            registration.DangerousAddRef(ref success);

            return apiTable->ListenerOpen(
                registration.Handle,
                callback,
                (void*)GCHandle.ToIntPtr(context),
                out quicHandle
            );
        }
        catch
        {
            if (context.IsAllocated)
                context.Free();

            throw;
        }
        finally
        {
            if (success)
                registration.DangerousRelease();
        }
    }
    public void ListenerClose(MsQuicListener listener)
    {
        bool success = false;

        try
        {
            listener.DangerousAddRef(ref success);
            apiTable->ListenerClose(listener.Handle);
        }
        finally
        {
            if (success)
                listener.DangerousRelease();
        }
    }
    public QuicStatus ListenerStart(MsQuicListener listener, SslApplicationProtocol alpn, QuicAddr localEndPoint)
    {
        fixed (byte* alpnPtr = &MemoryMarshal.GetReference(alpn.Protocol.Span))
        {
            bool success = false;
            QuicBuffer buffer = new()
            {
                Length = (uint)alpn.Protocol.Length,
                Buffer = alpnPtr
            };

            try
            {
                listener.DangerousAddRef(ref success);

                return apiTable->ListenerStart(listener.Handle, &buffer, 1, &localEndPoint);
            }
            finally
            {
                if (success)
                    listener.DangerousRelease();
            }
        }
    }
    public void ListenerStop(MsQuicListener listener)
    {
        bool success = false;

        try
        {
            listener.DangerousAddRef(ref success);
            apiTable->ListenerStop(listener.Handle);
        }
        finally
        {
            if (success)
                listener.DangerousRelease();
        }
    }
    public QuicStatus ConnectionOpen(
        MsQuicRegistration registration,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicConnectionEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    )
    {
        bool success = false;

        try
        {
            registration.DangerousAddRef(ref success);

            return apiTable->ConnectionOpen(
                registration.Handle,
                callback,
                (void*)GCHandle.ToIntPtr(context),
                out quicHandle
            );
        }
        catch
        {
            if (context.IsAllocated)
                context.Free();

            throw;
        }
        finally
        {
            if (success)
                registration.DangerousRelease();
        }
    }
    public void ConnectionClose(MsQuicConnection connection)
    {
        bool success = false;

        try
        {
            connection.DangerousAddRef(ref success);
            apiTable->ConnectionClose(connection.Handle);
        }
        finally
        {
            if (success)
                connection.DangerousRelease();
        }
    }
    public void ConnectionShutdown(MsQuicConnection connection, QuicConnectionShutdownFlags flags, ulong errorCode)
    {
        bool success = false;

        try
        {
            connection.DangerousAddRef(ref success);
            apiTable->ConnectionShutdown(connection.Handle, flags, errorCode);
        }
        finally
        {
            if (success)
                connection.DangerousRelease();
        }
    }
    public QuicStatus ConnectionStart(
        MsQuicConnection connection,
        MsQuicConfiguration configuration,
        ushort addressFamily,
        string? targetHost,
        ushort serverPort
    )
    {
        bool connectionSuccess = false;
        bool configurationSuccess = false;
        byte* targetHostPtr = Utf8StringMarshaller.ConvertToUnmanaged(targetHost);

        try
        {
            connection.DangerousAddRef(ref connectionSuccess);
            configuration.DangerousAddRef(ref configurationSuccess);

            return apiTable->ConnectionStart(
                connection.Handle,
                configuration.Handle,
                addressFamily,
                (sbyte*)targetHostPtr,
                serverPort
            );
        }
        finally
        {
            if (targetHostPtr is not null)
                Utf8StringMarshaller.Free(targetHostPtr);

            if (connectionSuccess)
                connection.DangerousRelease();

            if (configurationSuccess)
                configuration.DangerousRelease();
        }
    }
    public QuicStatus ConnectionSetConfiguration(MsQuicConnection connection, MsQuicConfiguration configuration)
    {
        bool connectionSuccess = false;
        bool configurationSuccess = false;

        try
        {
            connection.DangerousAddRef(ref connectionSuccess);
            configuration.DangerousAddRef(ref configurationSuccess);

            return apiTable->ConnectionSetConfiguration(connection.Handle, configuration.Handle);
        }
        finally
        {
            if (connectionSuccess)
                connection.DangerousRelease();

            if (configurationSuccess)
                configuration.DangerousRelease();
        }
    }
    public QuicStatus StreamOpen(
        MsQuicConnection connection,
        QuicStreamOpenFlags flags,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicStreamEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    )
    {
        bool success = false;

        try
        {
            connection.DangerousAddRef(ref success);

            return apiTable->StreamOpen(
                connection.Handle,
                flags,
                callback,
                (void*)GCHandle.ToIntPtr(context),
                out quicHandle
            );
        }
        catch
        {
            if (context.IsAllocated)
                context.Free();

            throw;
        }
        finally
        {
            if (success)
                connection.DangerousRelease();
        }
    }
    public void StreamClose(MsQuicStream stream)
    {
        bool success = false;

        try
        {
            stream.DangerousAddRef(ref success);
            apiTable->StreamClose(stream.Handle);
        }
        finally
        {
            if (success)
                stream.DangerousRelease();
        }
    }
    public QuicStatus StreamStart(MsQuicStream stream, QuicStreamStartFlags flags)
    {
        bool success = false;

        try
        {
            stream.DangerousAddRef(ref success);

            return apiTable->StreamStart(stream.Handle, flags);
        }
        finally
        {
            if (success)
                stream.DangerousRelease();
        }
    }
    public QuicStatus StreamShutdown(MsQuicStream stream, QuicStreamShutdownFlags flags, ulong errorCode)
    {
        bool success = false;

        try
        {
            stream.DangerousAddRef(ref success);

            return apiTable->StreamShutdown(stream.Handle, flags, errorCode);
        }
        finally
        {
            if (success)
                stream.DangerousRelease();
        }
    }
    public QuicStatus StreamSend(
        MsQuicStream stream,
        QuicBuffer* buffers,
        uint buffersCount,
        QuicSendFlags flags = default,
        void* context = null
    )
    {
        bool success = false;

        try
        {
            stream.DangerousAddRef(ref success);

            return apiTable->StreamSend(stream.Handle, buffers, buffersCount, flags, context);
        }
        finally
        {
            if (success)
                stream.DangerousRelease();
        }
    }
}