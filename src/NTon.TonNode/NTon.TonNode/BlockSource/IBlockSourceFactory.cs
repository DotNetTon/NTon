using NTon.TonNode.TL;

namespace NTon.TonNode;

public interface IBlockSourceFactory
{
    IBlockSource GetBlockSource(ShardId shardId);
}