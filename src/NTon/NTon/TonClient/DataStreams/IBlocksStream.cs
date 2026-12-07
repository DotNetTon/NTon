using NTon.TonNode.TL;

namespace NTon.TonClient.DataStreams;

public interface IBlocksStream : IDataStream
{
    delegate void BlockEvent(IBlockIdExt blockId);
    event BlockEvent OnBlock;
}