using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Udp;

/// <summary>
/// Exposes an ADNL UDP client to communicate with a remote peer.
/// </summary>
public interface IAdnlUdpClient : IAdnlClient
{
    /// <summary>
    /// The node information of the remote peer.
    /// </summary>
    IAdnlNode Node { get; }

    /// <summary>
    /// Indicates that the communication channel is established.
    /// </summary>
    bool IsChannelEstablished { get; }
}