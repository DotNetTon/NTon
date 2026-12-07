using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.Overlay.TL;
using NTon.Json;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.Overlay;

/// <summary>
/// Represents an overlay client to communicate with a remote peer by overlay protocol.
/// </summary>
/// <param name="overlay">The shard overlay.</param>
/// <inheritdoc cref="AdnlQuicClient"/>
public class OverlayPeer(IShardOverlay overlay, IMsQuicConnection connection, ILoggerFactory? loggerFactory = null)
    : AdnlQuicClient(connection, loggerFactory), IOverlayPeer
{
    public OverlayNodeV1? OverlayNodeV1 { get; private set; }
    public OverlayNodeV2? OverlayNodeV2 { get; private set; }
    public BroadcastStats SimpleBroadcastStats { get; } = new();
    public BroadcastStats FecBroadcastStats { get; } = new();
    protected override ITLSchema HandleQuery(ITLSchema request)
    {
        if (request is not IOverlayQuery overlayQuery)
        {
            throw new OverlayException(
                $"The query contains data with the type of '{request.GetType().Name}' " +
                $"that is not assigned by the '{nameof(IOverlayQuery)}'."
            );
        }

        return OnOverlayQuery(overlayQuery);
    }
    protected override void HandleMessage(ITLSchema request)
    {
        if (request is not IOverlayMessage overlayMessage)
        {
            throw new OverlayException(
                $"The query contains data with the type of '{request.GetType().Name}' " +
                $"that is not assigned by the '{nameof(IOverlayMessage)}'."
            );
        }

        OnOverlayMessage(overlayMessage);
    }
    protected virtual ITLSchema OnOverlayQuery(IOverlayQuery query)
    {
        if (query is OverlayQueryWithExtra extra)
            Logger?.Warn($"{nameof(OverlayQueryWithExtra)}. {extra.AsJson(false)}");

        return query.Data switch
        {
            IOverlayQuery => throw new OverlayException("Recursive query detected."),
            OverlayPing ping => OnOverlayPing(ping),
            GetRandomPeersV1 peers => OnGetRandomPeersV1(peers),
            GetRandomPeersV2 peers => OnGetRandomPeersV2(peers),
            _ => OnUnknownData(query.Data)
        };

        ITLSchema OnUnknownData(ITLSchema data)
        {
            Logger?.Warn($"{nameof(OnOverlayQuery)}. {data.AsJson(false)}");

            throw new OverlayException("Unknown query.");
        }
    }
    protected ITLSchema? OnOverlayMessage(IOverlayMessage message)
    {
        if (message is OverlayMessageWithExtra extra)
            Logger?.Warn($"{nameof(OverlayMessageWithExtra)}. {extra.AsJson(false)}");

        /*if (overlayMessage.Overlay != overlay.OverlayId.GetHash())
        {
            Logger?.Warn($"Different overlay '{overlayMessage.Overlay.ToString(BytesEncoding.Base64)}'.");

            return null;
        }*/

        ITLSchema? responseData = message.Data switch
        {
            BroadcastSimple broadcast => OnSimpleBroadcast(broadcast),
            BroadcastFec broadcastFec => OnFecBroadcast(broadcastFec),
            BroadcastFecCompleted => null,
            BroadcastFecReceived => null,
            _ => OnUnknownData(message.Data)
        };

        if (responseData is null)
            return null;

        return new OverlayMessage
        {
            Overlay = message.Overlay,
            Data = responseData
        };

        ITLSchema? OnUnknownData(ITLSchema data)
        {
            Logger?.Warn($"{nameof(OnOverlayMessage)}. {data.AsJson(false)}");

            return null;
        }
    }
    protected OverlayPong OnOverlayPing(OverlayPing ping) => OverlayPong.Instance;
    protected OverlayNodesV1 OnGetRandomPeersV1(GetRandomPeersV1 peers) => overlay.GetRandomPeersV1();
    protected OverlayNodesV2 OnGetRandomPeersV2(GetRandomPeersV2 peers) => overlay.GetRandomPeersV2();
    protected ITLSchema? OnSimpleBroadcast(BroadcastSimple broadcast)
    {
        overlay.SimpleBroadcasts.PostBroadcast(broadcast, this);

        return null;
    }
    protected ITLSchema? OnFecBroadcast(BroadcastFec broadcastFec)
        => overlay.FecBroadcasts.PostBroadcast(broadcastFec, this);
    public Task<OverlayNodesV1> GetRandomPeersV1(CancellationToken cancellationToken = default)
    {
        return GetRandomPeersV1(new GetRandomPeersV1
        {
            Peers = overlay.GetRandomPeersV1()
        }, cancellationToken);
    }
    public async Task<OverlayNodesV1> GetRandomPeersV1(
        GetRandomPeersV1 request,
        CancellationToken cancellationToken = default
    )
    {
        OverlayNodesV1 nodes = await ExecuteOverlayQuery<OverlayNodesV1>(request, cancellationToken);
        OverlayNodeV1 = nodes.List.FirstOrDefault(x => x.Id.Equals(PublicKey));

        return nodes;
    }
    public Task<OverlayNodesV2> GetRandomPeersV2(CancellationToken cancellationToken = default)
    {
        return GetRandomPeersV2(new GetRandomPeersV2
        {
            Peers = overlay.GetRandomPeersV2()
        }, cancellationToken);
    }
    public async Task<OverlayNodesV2> GetRandomPeersV2(
        GetRandomPeersV2 request,
        CancellationToken cancellationToken = default
    )
    {
        OverlayNodesV2 nodes = await ExecuteOverlayQuery<OverlayNodesV2>(request, cancellationToken);
        OverlayNodeV2 = nodes.List.FirstOrDefault(x => x.Id.Equals(PublicKey));

        return nodes;
    }
    public Task SendBroadcast(IOverlayBroadcast broadcast, CancellationToken cancellationToken = default)
    {
        OverlayMessage overlayMessage = new()
        {
            Overlay = overlay.OverlayId.GetHash(),
            Data = broadcast
        };

        return SendMessage(overlayMessage, cancellationToken);
    }
    public virtual Task<T> ExecuteOverlayQuery<T>(
        ITLSchema queryData,
        CancellationToken cancellationToken = default
    ) where T : IDeserializableTLSchema
    {
        OverlayQuery query = new()
        {
            Overlay = overlay.OverlayId.GetHash(),
            Data = queryData
        };

        return ExecuteQuery<T>(query, cancellationToken);
    }
}