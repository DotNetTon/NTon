using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.Overlay;
using NTon.Adnl.Overlay.TL;
using NTon.Json;
using NTon.Logging;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode;

public class TonNodeClient(
    TonNodeOverlay nodeOverlay,
    IMsQuicConnection connection,
    ILoggerFactory? loggerFactory = null
) : OverlayPeer(nodeOverlay, connection, loggerFactory), ITonNodeClient
{
    public TonNodeCapabilities? Capabilities { get; private set; }
    public int CompletedResponsesCount { get; set; }
    public int CanceledResponsesCount { get; set; }
    public int InvalidResponsesCount { get; set; }
    public TimeSpan ResponseLatency { get; set; }
    protected override ITLSchema OnOverlayQuery(IOverlayQuery query)
    {
        return query.Data switch
        {
            ITonNodeTLSchema tonNodeRequest => HandleTonNodeRequest(tonNodeRequest),
            _ => base.OnOverlayQuery(query)
        };
    }
    protected virtual ITLSchema HandleTonNodeRequest(ITonNodeTLSchema request)
    {
#if DEBUG
        //Logger?.Debug($"TonNodeRequest: {request.GetType().Name}");
#endif

        return request switch
        {
            GetArchiveInfo => ArchiveNotFound.Instance,
            // GetArchiveSlice

            GetNextBlockDescription => BlockDescriptionEmpty.Instance,
            GetNextBlocksDescription => new TonNodeBlocksDescription { Ids = [], Incomplete = false },
            GetPrevBlocksDescription => new TonNodeBlocksDescription { Ids = [], Incomplete = false },

            // DownloadBlock
            TL.DownloadBlockFull => DataFullEmpty.Instance,

            TL.DownloadNextBlockFull => DataFullEmpty.Instance,
            TL.DownloadNextBlocksFull => new NextBlocksFull { Blocks = [] },
            TL.GetNextKeyBlockIds => new KeyBlocks { Blocks = [], Incomplete = false, Error = true },

            // DownloadPersistentState
            // DownloadPersistentStateSlice
            // DownloadZeroState

            // DownloadBlockProof
            // DownloadKeyBlockProof

            // DownloadBlockProofLink
            // DownloadKeyBlockProofLink

            TL.PrepareBlock => NotFoundBlock.Instance,

            TL.PrepareBlockProof => PreparedProofEmpty.Instance,
            PrepareKeyBlockProof => PreparedProofEmpty.Instance,

            TL.PreparePersistentState => NotFoundState.Instance,
            TL.PrepareZeroState => NotFoundState.Instance,

            TL.GetCapabilities => new TonNodeCapabilities
            {
                VersionMajor = 3,
                VersionMinor = 4,
                Flags = 0
            },
            SendExtMessage => TonNodeSuccess.Instance,
            // TonNodeQuery
            _ => OnUnknownData(request)
        };

        ITLSchema OnUnknownData(ITLSchema data)
        {
            Logger?.Warn($"{nameof(HandleTonNodeRequest)}. {data.AsJson(false)}");

            throw new OverlayException("Unknown query.");
        }
    }
    public async Task<TonNodeCapabilities> GetCapabilities(CancellationToken cancellationToken = default)
    {
        Capabilities = await ExecuteOverlayQuery<TonNodeCapabilities>(
            TL.GetCapabilities.Instance,
            cancellationToken
        ).ConfigureAwait(false);

        return Capabilities;
    }
    public Task<IDataFull> DownloadBlockFull(
        TonNodeBlockIdExt block,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IDataFull>(new DownloadBlockFull
        {
            Block = block
        }, cancellationToken);
    }
    public Task<IDataFull> DownloadNextBlockFull(
        TonNodeBlockIdExt prevBlock,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IDataFull>(new DownloadNextBlockFull
        {
            PrevBlock = prevBlock
        }, cancellationToken);
    }
    public Task<NextBlocksFull> DownloadNextBlocksFull(
        TonNodeBlockIdExt prevBlock,
        int maxBlocks = 10,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<NextBlocksFull>(new DownloadNextBlocksFull
        {
            PrevBlock = prevBlock,
            MaxBlocks = maxBlocks
        }, cancellationToken);
    }
    public Task<KeyBlocks> GetNextKeyBlockIds(
        TonNodeBlockIdExt block,
        int maxSize = 10,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<KeyBlocks>(new GetNextKeyBlockIds
        {
            Block = block,
            MaxSize = maxSize
        }, cancellationToken);
    }
    public Task<IPersistentStateSize> GetPersistentStateSize(
        PersistentStateIdV2 persistentStateId,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IPersistentStateSize>(new GetPersistentStateSizeV2
        {
            State = persistentStateId
        }, cancellationToken);
    }
    public Task<IDataFull> DownloadZeroState(
        TonNodeBlockIdExt zeroStateBlock,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IDataFull>(new DownloadZeroState
        {
            Block = zeroStateBlock
        }, cancellationToken);
    }
    public Task<IPreparedProof> PrepareBlockProof(
        TonNodeBlockIdExt block,
        bool allowPartial = true,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IPreparedProof>(new PrepareBlockProof
        {
            Block = block,
            AllowPartial = allowPartial
        }, cancellationToken);
    }
    public Task<IPreparedBlock> PrepareBlock(
        TonNodeBlockIdExt block,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IPreparedBlock>(new PrepareBlock
        {
            Block = block
        }, cancellationToken);
    }
    public Task<IPreparedState> PrepareZeroState(
        TonNodeBlockIdExt zeroStateBlock,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IPreparedState>(new PrepareZeroState
        {
            Block = zeroStateBlock
        }, cancellationToken);
    }
    public Task<IPreparedState> PreparePersistentState(
        TonNodeBlockIdExt shardBlock,
        TonNodeBlockIdExt masterchainBlock,
        CancellationToken cancellationToken = default
    )
    {
        return ExecuteOverlayQuery<IPreparedState>(new PreparePersistentState
        {
            Block = shardBlock,
            MasterchainBlock = masterchainBlock
        }, cancellationToken);
    }
}