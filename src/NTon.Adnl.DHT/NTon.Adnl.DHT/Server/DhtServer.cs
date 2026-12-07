using System.Net;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.Overlay.TL;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.DHT;

public class DhtServer : AdnlUdpServer<DhtClient>, IDhtServer
{
    public DhtNode DhtNode { get; private set; }
    public DhtDataBase DataBase { get; } = new();
    public DhtServerConfig Config { get; }

    private readonly DhtNode[] _staticNodes;
    private readonly Timer _updateNodeInfoTimer;
    private readonly DhtClientPingManager _pingManager;
    private readonly ValuePropagator _valuePropagator;
    private bool _isDisposed;
    public DhtServer(DhtServerConfig config, ILoggerFactory? loggerFactory = null)
        : base(config, loggerFactory)
    {
        _staticNodes = [..config.DhtConfigGlobal.StaticNodes.List];
        _updateNodeInfoTimer = new(_ => UpdateNodeInfo());
        _pingManager = new(
            this, 
            TimeSpan.FromSeconds(30),
            TimeSpan.FromMicroseconds(2500),
            Logger
        );
        _valuePropagator = new(
            this,
            config.DhtConfigGlobal.A,
            config.DhtConfigGlobal.K,
            Logger
        );

        Config = config;
        DhtNode = AdnlNode.ToDhtNode(StartTime);
        DhtNode.Sign(Keys);
    }
    public override async Task<bool> Start()
    {
        if (await base.Start())
        {
            uint interval = (uint)Config.UpdateNodeInterval.TotalMilliseconds;

            _updateNodeInfoTimer.Change(interval, interval);
            UpdateNodeInfo();

            return true;
        }

        return false;
    }

    /// <summary>
    /// Updates <see cref="DhtNode">DHT node information</see> and stores the ADNL address list to <see cref="DataBase"/>.
    /// </summary>
    private void UpdateNodeInfo()
    {
        StoreAddress(Keys, AdnlNode.AddressList, propagate: Config.PropagateHimself);

        DhtNode = AdnlNode.ToDhtNode((int)DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        DhtNode.Sign(Keys);
    }
    protected override DhtClient ClientFactory(
        IAdnlNode peerNode,
        IPEndPoint remoteEndPoint,
        AdnlClientType clientType
    ) => new(this, peerNode, remoteEndPoint, clientType);
    public bool StoreAddress(
        AdnlEd25519KeyPair signingKeys,
        AddressList addressList,
        int ttl = DhtValue.MaxTTL,
        bool propagate = true
    )
    {
        DhtValue value = DhtValue.CreateSigned(
            signingKeys,
            addressList,
            ttl,
            DhtKey.NameAddress
        );

        return StoreValue(value, propagate);
    }
    public bool StoreOverlayNodes(
        IReadOnlyList<OverlayNodeV1> nodesList,
        PubOverlay overlayId,
        bool propagate = true
    )
    {
        OverlayNodesV1 nodes = new(nodesList);
        DhtValue value = new()
        {
            Id = overlayId,
            KeyDescription = new()
            {
                Id = overlayId,
                Key = new()
                {
                    Id = overlayId.GetHash(),
                    Name = DhtKey.NameNodes
                },
                UpdateRule = DhtUpdateRuleOverlayNodes.Instance
            },
            Data = nodes.ToBytes(true),
            TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTL
        };

        return StoreValue(value, propagate);
    }
    public Task<OverlayNodesV1> FindOverlayNodes(
        PubOverlay overlayPublicKey,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    )
    {
        DhtKey key = new()
        {
            Id = overlayPublicKey.GetHash(),
            Name = DhtKey.NameNodes,
            Index = @params.Index
        };

        return InternalFindOverlayNodes(key.GetHash(), @params, cancellationToken);
    }
    public Task<AdnlNode> FindAdnlAddress(
        IPublicKey publicKey,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    ) => FindAdnlAddress(publicKey.GetHash(), @params, cancellationToken);
    public Task<AdnlNode> FindAdnlAddress(
        Hash publicKeyHash,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    )
    {
        DhtKey key = new()
        {
            Id = publicKeyHash,
            Name = DhtKey.NameAddress,
            Index = @params.Index
        };

        return InternalFindAdnlAddress(key.GetHash(), @params, cancellationToken);
    }
    public Task<DhtValue> FindValue(
        DhtKey key,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    ) => FindValue(key.GetHash(), @params, cancellationToken);
    public Task<DhtValue> FindValue(
        Hash keyHash,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    ) => InternalFindAsync(keyHash, @params, cancellationToken: cancellationToken);
    internal virtual async Task<DhtValue> InternalFindAsync(
        Hash keyHash,
        FindValueParams @params,
        IDhtUpdateRule? updateRule = null,
        CancellationToken cancellationToken = default
    )
    {
        if (@params.UseDataBase && DataBase.TryGetValue(keyHash, out DhtValue? value))
            return value;

        AddStaticNodes();

        await using DhtValueFinder valueFinder = new(
            this,
            keyHash,
            @params,
            updateRule,
            cancellationToken
        );
        valueFinder.StartLookup();
        value = await valueFinder.Completion.ConfigureAwait(false);

        if (@params.UseDataBase)
        {
            // The value was checked in DhtValueFinder
            DataBase.Store(value, false);
        }

        return value;
    }
    private async Task<AdnlNode> InternalFindAdnlAddress(
        Hash keyHash,
        FindValueParams @params,
        CancellationToken cancellationToken
    )
    {
        DhtValue dhtValue = await InternalFindAsync(
            keyHash,
            @params,
            DhtUpdateRuleSignature.Instance,
            cancellationToken
        ).ConfigureAwait(false);

        return new()
        {
            Id = dhtValue.KeyDescription.Id,
            AddressList = dhtValue.GetDataAsSchema<AddressList>()
        };
    }
    private async Task<OverlayNodesV1> InternalFindOverlayNodes(
        Hash keyHash,
        FindValueParams @params,
        CancellationToken cancellationToken
    )
    {
        DhtValue dhtValue = await InternalFindAsync(
            keyHash,
            @params,
            DhtUpdateRuleOverlayNodes.Instance,
            cancellationToken
        ).ConfigureAwait(false);

        return dhtValue.GetDataAsSchema<OverlayNodesV1>();
    }
    private bool StoreValue(DhtValue value, bool propagate)
    {
        if (!DataBase.Store(value))
            return false;

#if DEBUG
        Logger?.Debug($"Value '{value.KeyDescription.Key.GetHash().ToString(BytesEncoding.Base64)}' stored.");
#endif

        if (propagate)
        {
            AddStaticNodes();
            _valuePropagator.Post(value);
        }

        return true;
    }
    private void AddStaticNodes()
    {
        if (Clients.Count == 0)
        {
            for (int i = 0, count = _staticNodes.Length; i < count; i++)
                GetOrAddClient(_staticNodes[i]);
        }
    }
    protected override async ValueTask DisposeAsyncCore()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            await _updateNodeInfoTimer.DisposeAsync().ConfigureAwait(false);
            await _pingManager.DisposeAsync().ConfigureAwait(false);
            await _valuePropagator.DisposeAsync().ConfigureAwait(false);
            DataBase.Dispose();
        }

        await base.DisposeAsyncCore().ConfigureAwait(false);
    }
}