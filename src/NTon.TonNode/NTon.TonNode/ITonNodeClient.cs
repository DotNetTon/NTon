using NTon.Adnl.Overlay;
using NTon.TonNode.TL;

namespace NTon.TonNode;

public interface ITonNodeClient : IOverlayPeer
{
    TonNodeCapabilities? Capabilities { get; }
    int CompletedResponsesCount { get; set; }
    int CanceledResponsesCount { get; set; }
    int InvalidResponsesCount { get; set; }
    TimeSpan ResponseLatency { get; set; }
    Task<TonNodeCapabilities> GetCapabilities(CancellationToken cancellationToken = default);
    Task<IDataFull> DownloadBlockFull(TonNodeBlockIdExt block, CancellationToken cancellationToken = default);
    Task<IDataFull> DownloadNextBlockFull(TonNodeBlockIdExt prevBlock, CancellationToken cancellationToken = default);
    Task<NextBlocksFull> DownloadNextBlocksFull(
        TonNodeBlockIdExt prevBlock,
        int maxBlocks = 10,
        CancellationToken cancellationToken = default
    );
    Task<KeyBlocks> GetNextKeyBlockIds(
        TonNodeBlockIdExt block,
        int maxSize = 10,
        CancellationToken cancellationToken = default
    );
    Task<IPersistentStateSize> GetPersistentStateSize(
        PersistentStateIdV2 persistentStateId,
        CancellationToken cancellationToken = default
    );
    Task<IDataFull> DownloadZeroState(
        TonNodeBlockIdExt zeroStateBlock,
        CancellationToken cancellationToken = default
    );
    Task<IPreparedProof> PrepareBlockProof(
        TonNodeBlockIdExt block,
        bool allowPartial = true,
        CancellationToken cancellationToken = default
    );
    Task<IPreparedBlock> PrepareBlock(
        TonNodeBlockIdExt block,
        CancellationToken cancellationToken = default
    );
    Task<IPreparedState> PrepareZeroState(
        TonNodeBlockIdExt zeroStateBlock,
        CancellationToken cancellationToken = default
    );
    Task<IPreparedState> PreparePersistentState(
        TonNodeBlockIdExt shardBlock,
        TonNodeBlockIdExt masterchainBlock,
        CancellationToken cancellationToken = default
    );
}