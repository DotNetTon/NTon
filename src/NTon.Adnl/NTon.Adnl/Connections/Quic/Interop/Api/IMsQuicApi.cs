using System.Net.Security;
using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The top level handle and function table for all other API calls.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/API.html#library-function-table"/>
internal unsafe interface IMsQuicApi
{
    /// <summary>
    /// Sets the application context for the API object.
    /// </summary>
    /// <param name="component">The valid handle to any API object. This includes handles to registration, configuration, listener, connection and stream objects.</param>
    /// <param name="context">A new application context to register with the API object.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/SetContext.html"/>
    void SetContext(MsQuicComponent component, void* context);

    /// <summary>
    /// Gets the application context from the API object.
    /// </summary>
    /// <param name="component">The valid handle to any API object. This includes handles to registration, configuration, listener, connection and stream objects.</param>
    /// <returns>The function returns the previously set application context for the object.</returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/GetContext.html"/>
    void* GetContext(MsQuicComponent component);

    /// <summary>
    /// Sets the application context and callback function pointer for the API object.
    /// </summary>
    /// <param name="component">The valid handle to any API object that uses callback handlers. This includes handles to listener, connection and stream objects.</param>
    /// <param name="callback">A new application callback handler to register with the API object.</param>
    /// <param name="context">A new application context to register with the API object.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/SetCallbackHandler.html"/>
    void SetCallbackHandler(MsQuicComponent component, void* callback, GCHandle context);

    /// <summary>
    /// Sets a parameter on an API object.
    /// </summary>
    /// <param name="component">
    /// The valid handle to any API object.
    /// This includes handles to registration, configuration, listener, connection and stream objects.
    /// For global parameters, this parameter must be NULL.
    /// </param>
    /// <param name="parameter">The parameter for which the value is to be set.</param>
    /// <param name="value">A pointer to the value for the requested option is to be returned.</param>
    /// <typeparam name="T">The type of the <paramref name="value"/>.</typeparam>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/SetParam.html"/>
    QuicStatus SetParam<T>(MsQuicComponent component, uint parameter, ref T value)
        where T : unmanaged;

    /// <summary>
    /// Gets a parameter from an API object.
    /// </summary>
    /// <param name="component">
    /// The valid handle to any API object.
    /// This includes handles to registration, configuration, listener, connection and stream objects.
    /// For global parameters, this parameter must be NULL.
    /// </param>
    /// <param name="parameter">The parameter for which the value is to be set.</param>
    /// <param name="value">A pointer to the value for the requested parameter is specified.</param>
    /// <typeparam name="T">The type of the <paramref name="value"/>.</typeparam>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/GetParam.html"/>
    QuicStatus GetParam<T>(MsQuicComponent component, uint parameter, out T value)
        where T : unmanaged;

    /// <summary>
    /// Creates a new registration.
    /// </summary>
    /// <param name="registrationFactory">The registration factory object.</param>
    /// <param name="appName">
    /// An optional (may be NULL), null-terminated string describing the application that created the registration.
    /// This field is primarily used for debugging purposes.
    /// </param>
    /// <param name="executionProfile"><inheritdoc cref="QuicExecutionProfile" path="/summary"/></param>
    /// <param name="quicHandle">On success, returns a handle to the newly created registration.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationOpen.html"/>
    QuicStatus RegistrationOpen(
        MsQuicRegistrationFactory registrationFactory,
        string appName,
        QuicExecutionProfile executionProfile,
        out QuicHandle* quicHandle
    );

    /// <summary>
    /// Closes an existing registration.
    /// </summary>
    /// <param name="registration">A registration handle from a previous call to <see cref="RegistrationOpen"/>.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationClose.html"/>
    void RegistrationClose(MsQuicRegistration registration);

    /// <summary>
    /// Starts the shutdown process for all connections in the registration.
    /// </summary>
    /// <param name="registration">The valid handle to an open registration object.</param>
    /// <param name="flags"><inheritdoc cref="QuicConnectionShutdownFlags" path="/summary"/></param>
    /// <param name="errorCode">The 62-bit error code to indicate to the peer as the reason for the shutdown.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationShutdown.html"/>
    void RegistrationShutdown(MsQuicRegistration registration, QuicConnectionShutdownFlags flags, ulong errorCode);

    /// <summary>
    /// Creates a new configuration.
    /// </summary>
    /// <param name="registration">The valid handle to an open registration object.</param>
    /// <param name="alpn">
    /// An array of <see href="https://www.rfc-editor.org/rfc/rfc7301">Application Layer Protocol Negotiation</see> (ALPN).
    /// </param>
    /// <param name="settings">An optional struct that defines the initial parameters for this configuration.</param>
    /// <param name="quicHandle">On success, returns a handle to the newly opened configuration object.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConfigurationOpen.html"/>
    QuicStatus ConfigurationOpen(
        MsQuicRegistration registration,
        SslApplicationProtocol alpn,
        QuicSettings settings,
        out QuicHandle* quicHandle
    );

    /// <summary>
    /// Closes an existing connection.
    /// </summary>
    /// <param name="configuration">The valid handle to an open connection object.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConfigurationClose.html"/>
    void ConfigurationClose(MsQuicConfiguration configuration);

    /// <summary>
    /// Loads the specified credential configuration for the configuration object.
    /// </summary>
    /// <param name="configuration">The valid handle to an open configuration object.</param>
    /// <param name="config">The config that describes the security configuration to load for the configuration.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConfigurationLoadCredential.html"/>
    QuicStatus ConfigurationLoadCredential(MsQuicConfiguration configuration, QuicCredentialConfig config);

    /// <summary>
    /// Creates a new listener.
    /// </summary>
    /// <param name="registration">The valid handle to an open registration object.</param>
    /// <param name="callback">A pointer to the app's callback handler to be invoked for all listener events.</param>
    /// <param name="context">The app context pointer (possibly null) to be associated with the listener object.</param>
    /// <param name="quicHandle">On success, returns a handle to the newly opened listener object.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerOpen.html"/>
    QuicStatus ListenerOpen(
        MsQuicRegistration registration,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicListenerEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    );

    /// <summary>
    /// Closes an existing listener.
    /// </summary>
    /// <param name="listener">A valid handle to an open listener object.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerClose.html"/>
    void ListenerClose(MsQuicListener listener);

    /// <summary>
    /// Starts listening for incoming connection requests.
    /// </summary>
    /// <param name="listener">A valid handle to an open listener object.</param>
    /// <param name="alpn">
    /// An array of <see href="https://www.rfc-editor.org/rfc/rfc7301">Application Layer Protocol Negotiation</see>,
    /// in order of preference, to be negotiated by the incoming connections.
    /// </param>
    /// <param name="localEndPoint">
    /// Optional pointer to a QUIC_ADDR to indicate the address and/or port to listen for connections on.
    /// May be NULL to let the networking stack choose.
    /// </param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerStart.html"/>
    QuicStatus ListenerStart(MsQuicListener listener, SslApplicationProtocol alpn, QuicAddr localEndPoint);

    /// <summary>
    /// Stops listening for incoming connection requests.
    /// </summary>
    /// <param name="listener">A valid handle to an open, and started, listener object.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerStop.html"/>
    void ListenerStop(MsQuicListener listener);

    /// <summary>
    /// Creates a new connection.
    /// </summary>
    /// <param name="registration">The valid handle to an open registration object.</param>
    /// <param name="callback">A pointer to the app's callback handler to be invoked for all connection events.</param>
    /// <param name="context">The app context pointer (possibly null) to be associated with the connection object.</param>
    /// <param name="quicHandle">On success, returns a handle to the newly opened connection object.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionOpen.html"/>
    QuicStatus ConnectionOpen(
        MsQuicRegistration registration,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicConnectionEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    );

    /// <summary>
    /// Closes an existing connection.
    /// </summary>
    /// <param name="connection">The valid handle to an open connection object.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionClose.html"/>
    void ConnectionClose(MsQuicConnection connection);

    /// <summary>
    /// Starts the shutdown process on a connection.
    /// </summary>
    /// <param name="connection">The valid handle to an open connection object.</param>
    /// <param name="flags"><inheritdoc cref="QuicConnectionShutdownFlags" path="/summary"/></param>
    /// <param name="errorCode">The 62-bit error code to indicate to the peer as the reason for the shutdown.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionShutdown.html"/>
    void ConnectionShutdown(MsQuicConnection connection, QuicConnectionShutdownFlags flags, ulong errorCode);

    /// <summary>
    /// Starts connecting to the server.
    /// </summary>
    /// <param name="connection">The valid handle to an open connection object.</param>
    /// <param name="configuration">The valid handle to an open and loaded configuration object.</param>
    /// <param name="addressFamily">The address family to use for resolving the IP address of the ServerName parameter.</param>
    /// <param name="serverName">The name of the server to connect to. It may also be an IP literal.</param>
    /// <param name="serverPort">The UDP port, in host byte order, to connect to on the server.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionStart.html"/>
    QuicStatus ConnectionStart(
        MsQuicConnection connection,
        MsQuicConfiguration configuration,
        ushort addressFamily,
        string? serverName,
        ushort serverPort
    );

    /// <summary>
    /// Sets the (server-side) configuration handle for the connection.
    /// This must be called on an accepted connection in order to proceed with the QUIC handshake.
    /// </summary>
    /// <param name="connection">The valid handle to an open connection object.</param>
    /// <param name="configuration">The valid handle to an open and loaded configuration object.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionSetConfiguration.html"/>
    QuicStatus ConnectionSetConfiguration(MsQuicConnection connection, MsQuicConfiguration configuration);

    /// <summary>
    /// Creates a new stream.
    /// </summary>
    /// <param name="connection">
    /// The valid handle to an open connection object.
    /// The connection does not need to be started via <see cref="ConnectionStart"/>.
    /// </param>
    /// <param name="flags"><inheritdoc cref="QuicStreamOpenFlags" path="/summary"/></param>
    /// <param name="callback">A pointer to the app's callback handler to be invoked for all stream events.</param>
    /// <param name="context">The app context pointer (possibly null) to be associated with the stream object and passed back to the app's handler when invoked.</param>
    /// <param name="quicHandle">On success, returns a handle to the newly created stream.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamOpen.html"/>
    QuicStatus StreamOpen(
        MsQuicConnection connection,
        QuicStreamOpenFlags flags,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicStreamEvent*, int> callback,
        GCHandle context,
        out QuicHandle* quicHandle
    );

    /// <summary>
    /// Closes an existing stream.
    /// </summary>
    /// <param name="stream">A Stream handle from a previous call to <see cref="StreamOpen"/>.</param>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamClose.html"/>
    void StreamClose(MsQuicStream stream);

    /// <summary>
    /// Assigns an ID and starts processing the stream.
    /// </summary>
    /// <param name="stream">The valid handle to an open stream object.</param>
    /// <param name="flags"><inheritdoc cref="QuicStreamStartFlags" path="/summary"/></param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamStart.html"/>
    QuicStatus StreamStart(MsQuicStream stream, QuicStreamStartFlags flags);

    /// <summary>
    /// Starts the shutdown process on a stream.
    /// </summary>
    /// <param name="stream">The valid handle to an open and started stream object.</param>
    /// <param name="flags"><inheritdoc cref="QuicStreamShutdownFlags" path="/summary"/></param>
    /// <param name="errorCode">
    /// Used for the abortive shutdown cases (<see cref="QuicStreamShutdownFlags.AbortSend"/> and <see cref="QuicStreamShutdownFlags.AbortReceive"/>)
    /// to indicate the reason why the abort happened to the peer.
    /// </param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamShutdown.html"/>
    QuicStatus StreamShutdown(MsQuicStream stream, QuicStreamShutdownFlags flags, ulong errorCode);

    /// <summary>
    /// Queues app data to be sent on a stream.
    /// </summary>
    /// <param name="stream">The valid handle to an open stream object.</param>
    /// <param name="buffers">
    /// An array of <see cref="QuicBuffer"/> structs that each contain a pointer and length to app data to send on the stream.
    /// This may be NULL only if BufferCount is zero.
    /// </param>
    /// <param name="buffersCount">The number of <see cref="QuicBuffer"/> structs in the Buffers array. This may be zero.</param>
    /// <param name="flags"><inheritdoc cref="QuicSendFlags" path="/summary"/></param>
    /// <param name="context">The app context pointer (possibly null) to be associated with the send.</param>
    /// <returns>
    /// The function returns a <see cref="QuicStatus"/>.
    /// The app may use <see cref="QuicStatus.IsFail"/> or <see cref="QuicStatus.IsSuccess"/> to determine if the function failed or succeeded.
    /// </returns>
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamSend.html"/>
    QuicStatus StreamSend(
        MsQuicStream stream,
        QuicBuffer* buffers,
        uint buffersCount,
        QuicSendFlags flags = default,
        void* context = null
    );
}