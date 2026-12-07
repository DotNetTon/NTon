using NTon.Adnl.Connections.Quic;

namespace NTon.Adnl.Overlay;

public record ShardOverlayConfig : AdnlQuicServerConfig
{
    public int MinFanout { get; init; } = 5;
    public int MaxFanout { get; init; } = 30;

    /// <summary>
    /// <para>Indicates that the shard overlay should propagate received simple broadcasts to neighboring nodes.</para>
    /// <para>Default is <see cref="bool">true</see>.</para>
    /// </summary>
    public bool PropagateSimpleBroadcasts { get; init; } = true;

    /// <summary>
    /// <para>Indicates that the shard overlay should propagate received FEC broadcasts to neighboring nodes.</para>
    /// <para>Default is <see cref="bool">true</see>.</para>
    /// </summary>
    public bool PropagateFecBroadcasts { get; init; } = true;
    public bool PropagateHimself { get; init; } = true;
    public bool StoreHimselfToNodesList { get; init; } = true;
    public bool PropagateNodesList { get; init; } = true;
    public TimeSpan PingInterval { get; init; } = TimeSpan.FromSeconds(60);
    public TimeSpan PingTimeout { get; init; } = TimeSpan.FromMilliseconds(2500);
}