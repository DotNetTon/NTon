using NTon.Adnl.Connections.Quic;
using NTon.Adnl.DHT;
using NTon.Adnl.Overlay;
using NTon.Logging;
using NTon.TonNode.TL;

namespace NTon.TonNode;

public class OverlayBlockSourceFactory : IBlockSourceFactory
{
    public TonNodeOverlay Overlay { get; }

    private readonly ILoggerFactory? _loggerFactory;
    private readonly Lock _syncRoot = new();
    private readonly Dictionary<ShardId, OverlayBlockSource> _blockSources = [];
    public OverlayBlockSourceFactory(
        ShardOverlayConfig config,
        IDhtServer dhtServer,
        TonNodeBlockIdExt zeroState,
        ShardId shardId,
        ILoggerFactory? loggerFactory = null
    )
    {
        AdnlQuicServer server = new(config, loggerFactory);

        _loggerFactory = loggerFactory;
        Overlay = new(
            ShardPublicOverlayId.CreatePublicKey(zeroState, shardId),
            config,
            server,
            dhtServer,
            loggerFactory
        );
    }
    public IBlockSource GetBlockSource(ShardId shardId)
    {
        lock (_syncRoot)
        {
            if (!_blockSources.TryGetValue(shardId, out OverlayBlockSource? blockSource))
            {
                //PubOverlay overlayId = ShardPublicOverlayId.CreatePublicKey(zeroState, shardId);
                blockSource = new OverlayBlockSource(
                    shardId,
                    this,
                    _loggerFactory
                );
                _blockSources.Add(shardId, blockSource);
            }

            return blockSource;
        }
    }
    internal bool RemoveBlockSource(ShardId shardId)
    {
        lock (_syncRoot)
            return _blockSources.Remove(shardId);
    }
}