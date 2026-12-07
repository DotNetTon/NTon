namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Any combination of the following flags which change the credential behavior.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CREDENTIAL_CONFIG.html"/>
[Flags]
public enum QuicCredentialFlags
{
    /// <summary>
    /// Used with server in default configuration.
    /// </summary>
    None = 0x00000000,

    /// <summary>
    /// Presence of this flag indicates this is a client. Absence indicates server.
    /// </summary>
    Client = 0x00000001,

    /// <summary>
    /// Return <see cref="QuicStatusCode.Pending"/> immediately from <see cref="QuicApiTable.ConfigurationLoadCredential"/> and load the credentials asynchronously.
    /// Completion is indicated via the <see cref="QuicCredentialConfig.AsyncHandler"/> callback.
    /// </summary>
    LoadAsynchronous = 0x00000002,

    /// <summary>
    /// Indicate to the TLS layer that no server certificate validation is to be performed.
    /// THIS IS DANGEROUS; DO NOT USE IN PRODUCTION
    /// </summary>
    NoCertificateValidation = 0x00000004,

    /// <summary>
    /// Enable OCSP stapling for this connection.
    /// Only valid for Schannel.
    /// </summary>
    EnableOcsp = 0x00000008,

    /// <summary>
    /// Receive <see cref="QuicConnectionEventType.PeerCertificateReceived"/> events when a certificate is received from the peer (client or server).
    /// </summary>
    IndicateCertificateReceived = 0x00000010,

    /// <summary>
    /// Request the TLS layer perform validation on the received certificate,
    /// and provide results to the application via <see cref="QuicConnectionEventType.PeerCertificateReceived"/> events,
    /// and allow the application to override failed validation.
    /// Only supported by Schannel.
    /// Requires <see cref="QuicCredentialFlags.IndicateCertificateReceived"/> to also be set.
    /// </summary>
    DeferCertificateValidation = 0x00000020,

    /// <summary>
    /// Require clients to provide authentication for the handshake to succeed.
    /// Not supported on client.
    /// </summary>
    RequireClientAuthentication = 0x00000040,

    /// <summary>
    /// Use the built-in TLS library's certificate validation instead of the platform's certificate validation.
    /// This is enabled by default on non-Windows systems, and only has effect on Windows when OpenSSL is used.
    /// </summary>
    UseTlsBuiltinCertificateValidation = 0x00000080,

    /// <summary>
    /// Only check the leaf certificate for revocation.
    /// Only valid on Windows.
    /// </summary>
    RevocationCheckEndCert = 0x00000100,

    /// <summary>
    /// Check every certificate in the chain for revocation.
    /// Only valid on Windows.
    /// </summary>
    RevocationCheckChain = 0x00000200,

    /// <summary>
    /// Check every certificate in the chain, except the root, for revocation.
    /// Only valid on Windows.
    /// </summary>
    RevocationCheckChainExcludeRoot = 0x00000400,

    /// <summary>
    /// Ignore errors from no revocation check being performed.
    /// Only valid on Windows.
    /// </summary>
    IgnoreNoRevocationCheck = 0x00000800,

    /// <summary>
    /// Ignore revocation offline failures.
    /// Only valid on Windows.
    /// </summary>
    IgnoreRevocationOffline = 0x00001000,

    /// <summary>
    /// Enables which cipher suites are available for negotiation via the AllowedCipherSuites member.
    /// </summary>
    SetAllowedCipherSuites = 0x00002000,

    /// <summary>
    /// Provide the remote X.509 certificate as a DER (binary) blob and entire certificate chain to the application
    /// as a PKCS #7 DER blob in the <see cref="QuicConnectionEventType.PeerCertificateReceived"/> event.
    /// Not supported in kernel mode.
    /// </summary>
    UsePortableCertificates = 0x00004000,

    /// <summary>
    /// Tells the TLS layer (currently only supported by Schannel) to only use the supplied client certificate and
    /// not go looking for one on its own if the server asked for a certificate but the client app didn't supply one.
    /// More information can be found <see href="https://docs.microsoft.com/en-us/windows/win32/secauthn/performing-authentication-using-schannel#authenticating-the-client"/>here</see>.
    /// </summary>
    UseSuppliedCredentials = 0x00008000,

    /// <summary>
    /// Tells the TLS layer (only supported by Schannel server) to use the system credential mapper
    /// to map the client-supplied credentials to a user account on the system.
    /// </summary>
    UseSystemMapper = 0x00010000,

    /// <summary>
    /// Only use certificates already cached when doing URL retrieval to build a certificate chain.
    /// Only valid on Windows.
    /// </summary>
    CacheOnlyUrlRetrieval = 0x00020000,

    /// <summary>
    /// Only use cached revocation information when checking a certificate chain.
    /// Only valid on Windows.
    /// </summary>
    RevocationCheckCacheOnly = 0x00040000,

    /// <summary>
    /// Obtain the peer certificate using a faster in-process API call.
    /// Only available on Schannel in the latest Windows 11 builds.
    /// </summary>
    InprocPeerCertificate = 0x00080000,

    /// <summary>
    /// Enable CA certificate file provided in the <see cref="QuicCredentialConfig.CaCertificateFile"/> member.
    /// Only valid for OpenSSL.
    /// </summary>
    SetCaCertificateFile = 0x00100000,

    /// <summary>
    /// The following flag can be set to explicitly disable AIA retrievals.
    /// Only valid on Windows.
    /// </summary>
    DisableAia = 0x00200000,

    UseRpk = 0x00400000
}