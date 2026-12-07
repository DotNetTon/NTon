namespace NTon.Adnl.Connections.Quic.Interop;

/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_API_TABLE.html"/>
public unsafe struct QuicApiTable
{
    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/SetContext.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void*, void> SetContext;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/GetContext.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void*> GetContext;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/SetCallbackHandler.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void*, void*, void> SetCallbackHandler;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/SetParam.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, uint, uint, void*, int> SetParam;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/GetParam.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, uint, uint*, void*, int> GetParam;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationOpen.html"/>
    public delegate* unmanaged[Cdecl]<QuicRegistrationConfig*, out QuicHandle*, int> RegistrationOpen;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationClose.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void> RegistrationClose;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/RegistrationShutdown.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicConnectionShutdownFlags, ulong, void> RegistrationShutdown;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConfigurationOpen.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicBuffer*, uint, QuicSettings*, uint, void*, out QuicHandle*, int> ConfigurationOpen;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConfigurationClose.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void> ConfigurationClose;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConfigurationLoadCredential.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicCredentialConfig*, int> ConfigurationLoadCredential;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerOpen.html"/>
    public delegate* unmanaged[Cdecl]<
        QuicHandle*,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicListenerEvent*, int>,
        void*,
        out QuicHandle*,
        int
        > ListenerOpen;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerClose.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void> ListenerClose;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerStart.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicBuffer*, uint, QuicAddr*, int> ListenerStart;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ListenerStop.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void> ListenerStop;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionOpen.html"/>
    public delegate* unmanaged[Cdecl]<
        QuicHandle*,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicConnectionEvent*, int>,
        void*,
        out QuicHandle*,
        int
        > ConnectionOpen;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionClose.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void> ConnectionClose;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionShutdown.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicConnectionShutdownFlags, ulong, void> ConnectionShutdown;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionStart.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicHandle*, ushort, sbyte*, ushort, int> ConnectionStart;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionSetConfiguration.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicHandle*, int> ConnectionSetConfiguration;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionSendResumptionTicket.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicSendResumptionFlags, ushort, byte*, int> ConnectionSendResumptionTicket;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamOpen.html"/>
    public delegate* unmanaged[Cdecl]<
        QuicHandle*,
        QuicStreamOpenFlags,
        delegate* unmanaged[Cdecl]<QuicHandle*, void*, QuicStreamEvent*, int>,
        void*,
        out QuicHandle*,
        int
        > StreamOpen;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamClose.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void> StreamClose;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamStart.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicStreamStartFlags, int> StreamStart;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamShutdown.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicStreamShutdownFlags, ulong, int> StreamShutdown;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamSend.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicBuffer*, uint, QuicSendFlags, void*, int> StreamSend;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamReceiveComplete.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, ulong, void> StreamReceiveComplete;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/StreamReceiveSetEnabled.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, byte, int> StreamReceiveSetEnabled;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/DatagramSend.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, QuicBuffer*, uint, QuicSendFlags, void*, int> DatagramSend;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionResumptionTicketValidationComplete.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, byte, int> ConnectionResumptionTicketValidationComplete;

    /// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/ConnectionCertificateValidationComplete.html"/>
    public delegate* unmanaged[Cdecl]<QuicHandle*, byte, QuicTlsAlertCodes, int> ConnectionCertificateValidationComplete;
}