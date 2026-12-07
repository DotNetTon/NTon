using NTon.Adnl.DHT;
using NTon.Adnl.Overlay;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TLB.Config;
using NTon.Logging;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonNode;

public class FullNode : IFullNode
{
    public IDhtServer DhtServer { get; }
    public MasterchainProcessor Masterchain { get; }
    public IDictionary<ShardId, ShardProcessor> Shards => _shards;
    public BlockchainConfig BlockchainConfig { get; }
    public TonNodeOverlay Overlay => _blockSourceFactory.Overlay;
    public event ShardProcessor.BlockProcessed OnBlockProcessed = delegate { };

    private readonly ILogger? _logger;
    private readonly OverlayBlockSourceFactory _blockSourceFactory;
    private readonly Dictionary<ShardId, ShardProcessor> _shards = new();
    public FullNode(FullNodeConfig config, ILoggerFactory? loggerFactory = null)
    {
        _logger = loggerFactory?.CreateLogger(nameof(FullNode));
        _blockSourceFactory = new(
            config,
            config.DhtServer,
            config.ValidatorConfig.ZeroState,
            new ShardId(config.LastMasterchainId),
            loggerFactory
        );
        Masterchain = new(
            config.LastMasterchainId,
            config.BlockchainConfig,
            _blockSourceFactory,
            blocksBufferSize: config.BlocksBufferSize,
            loggerFactory: loggerFactory
        );
        Masterchain.OnBlockProcessed += OnMasterchainBlock;
        Masterchain.OnShardCreated += OnShardCreated;
        Masterchain.OnShardRemoved += OnShardRemoved;
        _shards.Add(Masterchain.ShardId, Masterchain);

        DhtServer = config.DhtServer;
        BlockchainConfig = config.BlockchainConfig;

        UpdatePrivacyRules();
    }
    private void OnMasterchainBlock(BlockData blockData)
    {
        if (blockData.Block.Info.KeyBlock)
        {
            BlockchainConfig.MergeWith(blockData.Block.Extra.Custom!.ConfigParams!.Config);
            UpdatePrivacyRules();
        }

        OnBlockProcessed(blockData);
    }
    private void OnShardchainBlock(BlockData blockData) => OnBlockProcessed(blockData);
    private void OnShardCreated(ShardchainProcessor processor)
    {
        ShardId shardId = processor.ShardId;

        _logger?.Info($"Shard '{(int)shardId.Workchain}:{shardId.Shard.ToHex()}' created.");

        processor.OnBlockProcessed += OnShardchainBlock;
        _shards.Add(shardId, processor);
    }
    private void OnShardRemoved(ShardchainProcessor processor)
    {
        ShardId shardId = processor.ShardId;

        _logger?.Info($"Shard '{(int)shardId.Workchain}:{shardId.Shard.ToHex()}' removed.");

        processor.OnBlockProcessed -= OnShardchainBlock;
        _shards.Remove(shardId);
    }
    private void UpdatePrivacyRules()
    {
        var validatorsList = BlockchainConfig.CurrentValidators.Value.List;
        Dictionary<Hash, int> authorizedKeys = new(validatorsList.Count);

        foreach (ValidatorDescription validator in validatorsList)
            authorizedKeys.Add(validator.PublicKey.Ed25519Key.GetHash(), BroadcastFec.MaxDataSize);

        OverlayPrivacyRules privacyRules = new(
            flags: OverlayCertificateFlag.AllowFec,
            authorizedKeys: authorizedKeys
        );
        _blockSourceFactory.Overlay.PrivacyRules = privacyRules;
    }
    public Task Start()
    {
        Masterchain.StartMonitoring();

        return _blockSourceFactory.Overlay.Start();
    }
}