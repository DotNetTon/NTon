using System.Collections.Frozen;
using System.Threading.Channels;
using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.DHT;
using NTon.Adnl.Overlay.TL;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Overlay;

public abstract class ShardOverlay<TClient> : IShardOverlay<TClient>
    where TClient : IOverlayPeer
{
    public PubOverlay OverlayId { get; }
    public IDhtServer DhtServer { get; }
    public OverlayNodeV1 NodeV1 { get; private set; }
    public OverlayNodeV2 NodeV2 { get; private set; }
    public IOverlayPrivacyRules PrivacyRules { get; set; } = OverlayPrivacyRules.Default;
    public ShardOverlayConfig Config { get; }
    public FrozenDictionary<Hash, TClient> Clients => _peersList.Clients;
    public BroadcastSimpleManager SimpleBroadcasts { get; }
    public BroadcastFecManager FecBroadcasts { get; }
    public OverlayPeerPingManager<TClient> PingManager { get; }
    public int MaxNodes { get => _nodesManager.MaxNodes; set => _nodesManager.MaxNodes = value; }
    protected ILogger? Logger { get; }

    private readonly ILoggerFactory? _loggerFactory;
    private readonly AdnlQuicServer _adnlQuicServer;
    private readonly IOverlayPeersSource _peersSource;
    private readonly OverlayPeersList<TClient> _peersList = new();
    private readonly OverlayPeersManager<TClient> _nodesManager;
    private readonly System.Timers.Timer _nodeInfoTimer;
    private bool _isDisposed;
    protected ShardOverlay(
        PubOverlay overlayId,
        ShardOverlayConfig config,
        AdnlQuicServer adnlQuicServer,
        IDhtServer dhtServer,
        ILoggerFactory? loggerFactory = null
    )
    {
        Logger = loggerFactory?.CreateLogger(nameof(ShardOverlay<>));
        Config = config;
        DhtServer = dhtServer;
        OverlayId = overlayId;
        SimpleBroadcasts = new(this, loggerFactory);
        FecBroadcasts = new(this, loggerFactory);
        PingManager = new(this, loggerFactory);
        NodeV1 = new(adnlQuicServer.Keys.PublicKey, OverlayId, 0);
        NodeV2 = new(NodeV1, 0, EmptyMemberCertificate.Instance);

        _loggerFactory = loggerFactory;
        _adnlQuicServer = adnlQuicServer;
        _peersSource = new FixedListSource();
        //_peersSource = new DhtSource<TClient>(this, Logger);
        _nodesManager = new(this, _peersSource, Logger);
        _nodeInfoTimer = new(TimeSpan.FromSeconds(IOverlayNode.MaxTTL / 2D));
        _nodeInfoTimer.Elapsed += (_, _) => UpdateNodeInfo();
        _nodeInfoTimer.Start();

        PingManager.OnNodesReceived += _peersSource.PostNodes;
        UpdateNodeInfo();
    }
    protected abstract TClient ClientFactory(IMsQuicConnection connection, ILoggerFactory? loggerFactory = null);
    public async Task<bool> Start()
    {
        await _adnlQuicServer.Start().ConfigureAwait(false);
        UpdateNodeInfo();
        _nodesManager.StartLookup();
        _ = OverlayServerWorker();

        return true;
    }
    public OverlayNodesV1 GetRandomPeersV1(int limit = OverlayNodesV1.MaxNodesCount)
    {
        List<OverlayNodeV1> peers = new(limit) { NodeV1 };

        foreach (TClient client in Clients.Values)
        {
            if (peers.Count == peers.Capacity)
                break;

            OverlayNodeV1? node = client.OverlayNodeV1;

            if (node is not null)
                peers.Add(node);
        }

        return new(peers.AsReadOnly());
    }
    public OverlayNodesV2 GetRandomPeersV2(int limit = OverlayNodesV1.MaxNodesCount)
    {
        List<OverlayNodeV2> peers = new(limit) { NodeV2 };

        foreach (TClient client in Clients.Values)
        {
            if (peers.Count == peers.Capacity)
                break;

            OverlayNodeV2? node = client.OverlayNodeV2;

            if (node is not null)
                peers.Add(node);
        }

        return new(peers.AsReadOnly());
    }
    public int GetBroadcastFanout()
    {
        int fanout = (int)(2 * Math.Log2(Clients.Count));

        return Math.Clamp(fanout, Config.MinFanout, Config.MaxFanout);
    }
    public int GetNeighbors(Span<IOverlayPeer> destination, IPublicKey excludePublicKey)
    {
        int length = destination.Length;

        if (length == 0)
            return 0;

        // reservoir sampling
        Random random = Random.Shared;
        Hash excludeKeyHash = excludePublicKey.GetHash();
        int count = 0;

        foreach (KeyValuePair<Hash, TClient> row in Clients)
        {
            IOverlayPeer client = row.Value;

            if (row.Key.Equals(excludeKeyHash))
                continue;

            if (count < length)
            {
                destination[count] = client;
            }
            else
            {
                int randomIndex = random.Next(count + 1);

                if (randomIndex < length)
                    destination[randomIndex] = client;
            }

            count++;
        }

        return Math.Min(count, length);
    }
    public async Task<TClient> ConnectTo(IOverlayNode overlayNode, CancellationToken cancellationToken = default)
    {
        if (!overlayNode.VerifySign())
            throw new ArgumentException("Overlay node signature is mismatch.", nameof(overlayNode));

        Hash adnlAddress = overlayNode.Id.GetHash();

        if (Clients.TryGetValue(adnlAddress, out TClient? overlayClient))
            return overlayClient;

        AdnlNode adnlNode = await DhtServer.FindAdnlAddress(
            adnlAddress,
            new() { UseDataBase = true },
            cancellationToken
        ).ConfigureAwait(false);

        return await ConnectTo(adnlNode, cancellationToken).ConfigureAwait(false);
    }
    public async Task<TClient> ConnectTo(AdnlNode overlayNode, CancellationToken cancellationToken = default)
    {
        if (Clients.TryGetValue(overlayNode.Id.GetHash(), out TClient? overlayClient))
            return overlayClient;

        if (overlayNode.Id is not IPubCipherKey publicKey)
        {
            throw new ArgumentException(
                $"The public key of the node must be assigned by the '{nameof(IPubCipherKey)}' interface. " +
                $"'{overlayNode.Id.GetType().Name}' was passed.",
                nameof(overlayNode)
            );
        }

        IReadOnlyList<IAdnlAddress> addresses = overlayNode.AddressList.Addresses;

        if (addresses.Count == 0)
            throw new ArgumentException("The node doesn't have any ADNL address.", nameof(overlayNode));

        QuicAddress? quicAddress = (QuicAddress?)addresses.FirstOrDefault(x => x is QuicAddress);

        if (quicAddress is null)
        {
            UdpAddress? udpAddress = (UdpAddress?)addresses.FirstOrDefault(x => x is UdpAddress);

            if (udpAddress is null)
                throw new ArgumentException("The node doesn't have an ADNL UDP address.", nameof(overlayNode));

            // hidden QUIC address. Need to remove this code?
            quicAddress = new(
                udpAddress.IpAddress,
                unchecked((ushort)(udpAddress.Port + 1000))
            );
        }

        return await ConnectTo(publicKey, quicAddress, cancellationToken).ConfigureAwait(false);
    }
    public virtual async Task<TClient> ConnectTo(
        IPubCipherKey publicKey,
        QuicAddress quicAddress,
        CancellationToken cancellationToken = default
    )
    {
        Hash adnlAddress = publicKey.GetHash();

        if (Clients.TryGetValue(adnlAddress, out TClient? overlayClient))
        {
#if DEBUG
            Logger?.Debug($"Node '{adnlAddress.ToString(BytesEncoding.Base64)}' connected already.");
#endif

            return overlayClient;
        }

#if DEBUG
        Logger?.Debug($"Connecting to node '{adnlAddress.ToString(BytesEncoding.Base64)}'.");
#endif

        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken
        );
        cts.CancelAfter(Config.PingTimeout);

        IMsQuicConnection connection = await _adnlQuicServer.ConnectTo(
            publicKey,
            quicAddress.IpEndPoint,
            cts.Token
        ).ConfigureAwait(false);
        overlayClient = ClientFactory(connection, _loggerFactory);

#if DEBUG
        Logger?.Debug(
            $"Connection to node '{adnlAddress.ToString(BytesEncoding.Base64)}' established."
        );
#endif

        try
        {
            IOverlayNodes nodes = await overlayClient.GetRandomPeersV1(cts.Token).ConfigureAwait(false);
            _peersSource.PostNodes(nodes);

            if (!_peersList.TryAdd(adnlAddress, overlayClient))
            {
                throw new OverlayException(
                    $"Connection to node '{adnlAddress.ToString(BytesEncoding.Base64)}' exist already."
                );
            }

#if DEBUG
            Logger?.Debug(
                $"Handshake with node '{adnlAddress.ToString(BytesEncoding.Base64)}' completed."
            );
#endif

            _ = OverlayClientWorker(overlayClient);
        }
        catch
        {
            await overlayClient.DisposeAsync().ConfigureAwait(false);

            throw;
        }

        return overlayClient;
    }
    private async Task OverlayClientWorker(TClient overlayClient)
    {
        try
        {
            while (overlayClient.IsConnected)
                await overlayClient.AcceptRequest().ConfigureAwait(false);
        }
        catch (OperationCanceledException) { }
        catch (ChannelClosedException) { }
        catch (Exception e)
        {
            Logger?.Error(nameof(OverlayClientWorker), e);
        }
        finally
        {
            _peersList.Remove(overlayClient);

            await overlayClient.DisposeAsync().ConfigureAwait(false);

#if DEBUG
            Logger?.Debug(
                $"Node '{overlayClient.PublicKey.GetHash().ToString(BytesEncoding.Base64)}' disconnected."
            );
#endif
        }
    }
    private async Task OverlayServerWorker()
    {
        while (!_isDisposed)
        {
            try
            {
                IMsQuicConnection connection = await _adnlQuicServer.AcceptConnection().ConfigureAwait(false);
                TClient overlayClient = ClientFactory(connection, _loggerFactory);

                if (!_peersList.TryAdd(overlayClient))
                {
                    Logger?.Info(
                        $"Connection to node '{overlayClient.PublicKey.GetHash().ToString(BytesEncoding.Base64)}' exist already."
                    );

                    await overlayClient.DisposeAsync().ConfigureAwait(false);

                    continue;
                }

                _ = OverlayClientWorker(overlayClient);
            }
            catch (Exception e)
            {
                Logger?.Error(nameof(OverlayServerWorker), e);
            }
        }
    }

    /// <summary>
    /// Updates overlay node information and
    /// stores ADNL address list and overlay node information to <see cref="IDhtServer.DataBase"/>.
    /// </summary>
    private void UpdateNodeInfo()
    {
        int now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        NodeV1 = NodeV1 with { Version = now };
        NodeV1.Sign(_adnlQuicServer.Keys);
        NodeV2 = NodeV2 with { Version = now };
        NodeV2.Sign(_adnlQuicServer.Keys);

        if (_adnlQuicServer.AdnlNode.AddressList.Addresses.Count == 0)
            return;

        DhtServer.StoreAddress(
            _adnlQuicServer.Keys,
            _adnlQuicServer.AdnlNode.AddressList,
            propagate: Config.PropagateHimself
        );

        if (Config.StoreHimselfToNodesList)
            DhtServer.StoreOverlayNodes([NodeV1], OverlayId, Config.PropagateNodesList);
    }
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();
        GC.SuppressFinalize(this);
    }
    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        _adnlQuicServer.Dispose();
        _nodeInfoTimer.Dispose();
        SimpleBroadcasts.Dispose();
        FecBroadcasts.Dispose();
        await _nodesManager.DisposeAsync();
        await PingManager.DisposeAsync();
    }
}