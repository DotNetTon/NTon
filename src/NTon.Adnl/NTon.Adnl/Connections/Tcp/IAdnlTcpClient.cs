namespace NTon.Adnl.Connections.Tcp;

/// <summary>
/// Exposes an ADNL connection via TCP protocol.
/// </summary>
public interface IAdnlTcpClient : IAdnlClient
{
    /// <inheritdoc cref="AdnlTcpConnection.ConnectAsync(CancellationToken)"/>
    Task ConnectAsync(CancellationToken cancellationToken = default);
}