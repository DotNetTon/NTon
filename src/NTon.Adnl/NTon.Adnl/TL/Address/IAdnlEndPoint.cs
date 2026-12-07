using System.Net;

namespace NTon.Adnl.TL;

/// <summary>
/// Exposes an ADNL endpoint that contains IP address and port number.
/// </summary>
public interface IAdnlEndPoint
{
    /// <summary>
    /// The IP (v4 or v6) address of an ADNL endpoint.
    /// </summary>
    IPAddress IpAddress { get; }

    /// <summary>
    /// The port number of an ADNL endpoint.
    /// </summary>
    int Port { get; }

    /// <summary>
    /// The <see cref="IPEndPoint"/> of an ADNL endpoint.
    /// </summary>
    IPEndPoint IpEndPoint { get; }
}