using System.Net;
using System.Net.Sockets;
using NTon.Adnl.TL;

namespace NTon.Adnl.Connections;

/// <summary>
/// Represent of an ADNL socket endpoint parameters.
/// </summary>
public record AdnlSocketEndPoint
{
    /// <summary>
    /// <para>The local endpoint of the ADNL server. This is the endpoint that will be bound by the <see cref="Socket"/>.</para>
    /// <para>By default, it's <see cref="IPAddress.Any"/> with random port.</para>
    /// </summary>
    public IPEndPoint LocalEndPoint { get; init; } = new(IPAddress.Any, 0);

    /// <summary>
    /// <para>The public endpoint of the ADNL server.</para>
    /// <para>If it is specified, this public endpoint will be used without resolving via <see cref="PublicIPResolver"/>.</para>
    /// </summary>
    public IPEndPoint? PublicEndPoint { get; init; }

    /// <summary>
    /// <para>
    /// The public IP resolver object.
    /// The resolved IP address will be added to the address list of the <see cref="AdnlNode"/> object of the ADNL server.
    /// </para>
    /// <para>If an object is not specified, it will be chosen by ADNL server.</para>
    /// </summary>
    public IPublicIPResolver? PublicIPResolver { get; init; }
    public static implicit operator AdnlSocketEndPoint(IPEndPoint ipEndPoint) => new() { LocalEndPoint = ipEndPoint };
}