using NTon.Adnl.DHT;
using NTon.Base.TLB.Config;
using NTon.TonNode.TL;

namespace NTon.TonNode;

public interface IFullNode
{
    IDhtServer DhtServer { get; }
    MasterchainProcessor Masterchain { get; }
    IDictionary<ShardId, ShardProcessor> Shards { get; }
    BlockchainConfig BlockchainConfig { get; }
    TonNodeOverlay Overlay { get; }
    event ShardProcessor.BlockProcessed OnBlockProcessed;
    Task Start();
}