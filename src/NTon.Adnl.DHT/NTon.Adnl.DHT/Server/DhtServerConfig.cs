using NTon.Adnl.Connections.Udp;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT;

/// <summary>
/// Represents an ADNL DHT server configuration.
/// </summary>
public record DhtServerConfig : AdnlUdpServerConfig
{
    /// <summary>
    /// The TON DHT global configuration.
    /// </summary>
    public DhtConfigGlobal DhtConfigGlobal { get; init; } = new();

    /// <summary>
    /// <para>
    /// <see cref="IDhtServer.DhtNode">DHT server node information</see> update interval.
    /// Specify <see cref="Timeout.InfiniteTimeSpan"/> to prevent automatic updating.
    /// </para>
    /// <para>Default is 10 minutes.</para>
    /// </summary>
    public TimeSpan UpdateNodeInterval { get; init; } = TimeSpan.FromMinutes(10);

    /// <summary>
    /// <para>
    /// Indicates that the DHT server should propagate node information about its own node to neighboring DHT nodes.
    /// </para>
    /// <para>
    /// If <see cref="bool">true</see>, then the propagation will be raised with
    /// the node information update action on a timer with
    /// the interval defined in <see cref="UpdateNodeInterval"/>.
    /// </para>
    /// <para>Default is <see cref="bool">true</see>.</para>
    /// </summary>
    public bool PropagateHimself { get; init; } = true;
}