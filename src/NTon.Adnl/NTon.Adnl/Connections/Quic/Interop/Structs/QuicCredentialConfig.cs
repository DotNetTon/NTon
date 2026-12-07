using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// The description for the security configuration to load for a configuration object.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_CREDENTIAL_CONFIG.html"/>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicCredentialConfig
{
    /// <inheritdoc cref="QuicCredentialType" path="/summary"/>
    public QuicCredentialType Type;

    /// <inheritdoc cref="QuicCredentialFlags" path="/summary"/>
    public QuicCredentialFlags Flags;

    /// <summary>
    /// The certificate payload.
    /// </summary>
    public QuicCertificateData* Data;

    /// <summary>
    /// Principal name string to select certificate by the principal name.
    /// Only supported by Schannel.
    /// </summary>
    public sbyte* Principal;

    /// <summary>
    /// Currently unused.
    /// </summary>
    public void* Reserved;

    /// <summary>
    /// Optional callback to receive completion of asynchronous credential load.
    /// Only used with QUIC_CREDENTIAL_FLAG_LOAD_ASYNCHRONOUS flag.
    /// </summary>
    public delegate* unmanaged[Cdecl]<QuicHandle*, void*, int, void> AsyncHandler;

    /// <summary>
    /// A set of flags indicating which cipher suites are available to negotiate.
    /// Must be used with QUIC_CREDENTIAL_FLAG_SET_ALLOWED_CIPHER_SUITES.
    /// </summary>
    public QuicAllowedCipherSuiteFlags AllowedCipherSuites;

    /// <summary>
    /// Optional pointer to CA certificate file that will be used when validating the peer certificate.
    /// This allows the use of a private CA. Must be used with <see cref="QuicCredentialFlags.SetCaCertificateFile"/>.
    /// </summary>
    public sbyte* CaCertificateFile;
}

[StructLayout(LayoutKind.Explicit)]
public struct QuicCertificateData
{
    /// <inheritdoc cref="QuicCertificateHash" path="/summary"/>
    [FieldOffset(0)]
    public QuicCertificateHash Hash;

    /// <inheritdoc cref="QuicCertificateHashStore" path="/summary"/>
    [FieldOffset(0)]
    public QuicCertificateHashStore HashStore;

    /// <inheritdoc cref="QuicCertificateFile" path="/summary"/>
    [FieldOffset(0)]
    public QuicCertificateFile File;

    /// <inheritdoc cref="QuicCertificateFileProtected" path="/summary"/>
    [FieldOffset(0)]
    public QuicCertificateFileProtected FileProtected;

    /// <inheritdoc cref="QuicCertificatePkcs12" path="/summary"/>
    [FieldOffset(0)]
    public QuicCertificatePkcs12 Pkcs12;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicCertificateHash
{
    public fixed byte ShaHash[20];
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicCertificateHashStore
{
    public QuicCertificateHashStoreFlags Flags;
    public fixed byte ShaHash[20];
    public fixed sbyte StoreName[128];
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicCertificateFile
{
    public sbyte* PrivateKeyFile;
    public sbyte* CertificateFile;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicCertificateFileProtected
{
    public sbyte* PrivateKeyFile;
    public sbyte* CertificateFile;
    public sbyte* PrivateKeyPassword;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicCertificatePkcs12
{
    public byte* Asn1Blob;
    public uint Asn1BlobLength;
    public sbyte* PrivateKeyPassword;
}