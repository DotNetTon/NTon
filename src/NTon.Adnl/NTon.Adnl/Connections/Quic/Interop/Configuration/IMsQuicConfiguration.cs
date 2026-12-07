namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Abstracts the configuration for a connection.
/// This generally consists both of security related and common QUIC settings.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/API.html#configuration"/>
public interface IMsQuicConfiguration : IDisposable
{
    /// <inheritdoc cref="IMsQuicApi.ConfigurationLoadCredential"/>
    void LoadCredential(QuicCredentialConfig config);
}