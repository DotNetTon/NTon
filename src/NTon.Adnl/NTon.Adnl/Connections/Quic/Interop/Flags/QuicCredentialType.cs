namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Indicates which type of credential is represented.
/// </summary>
public enum QuicCredentialType
{
    /// <summary>
    /// Only valid for clients. No client authentication is provided.
    /// </summary>
    None,

    /// <summary>
    /// Search the Windows Current User (Local Machine for kernel mode) My certificate store
    /// for the certificate thumbprint pointed to by the CertificateHash member.
    /// Only valid on Windows with Schannel.
    /// </summary>
    CertificateHash,

    /// <summary>
    /// Search the Windows Current User (Local Machine for kernel mode) certificate store
    /// for the provided store name and certificate thumbprint pointed to by the CertificateHashStore member.
    /// Only valid on Windows with Schannel.
    /// </summary>
    CertificateHashStore,

    /// <summary>
    /// Provide a Windows CAPI CERTIFICATE_CONTEXT with the certificate to use in the CertificateContext member.
    /// Only valid on Windows in user mode.
    /// </summary>
    CertificateContext,

    /// <summary>
    /// Provide file paths to a private key file in PEM format,
    /// and a certificate file in PEM or CER format, pointed to by the CertificateFile member.
    /// Only valid for OpenSSL.
    /// </summary>
    CertificateFile,

    /// <summary>
    /// Provide file paths to a protected private key file,
    /// and a certificate file, and a password to unprotect the private key,
    /// pointed to by the CertificateFileProtected member.
    /// Only valid for OpenSSL.
    /// </summary>
    CertificateFileProtected,

    /// <summary>
    /// Provide an in-memory ASN.1 blob of a PKCS12 (PFX) certificate and private,
    /// with optional private key password, pointed to by the CertificatePkcs12 member.
    /// Only valid for OpenSSL.
    /// </summary>
    CertificatePkcs12
}