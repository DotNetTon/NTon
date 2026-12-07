using System.Collections;
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections.Udp;

/// <summary>
/// <para>
/// Represents a list of ADNL UDP clients that groups and sorts them by the hash of their <see cref="IPublicKey"/>.
/// The list also contains the <see cref="ClientChannel"/> IDs of these clients.
/// </para>
/// <para>This list is thread safe.</para>
/// </summary>
/// <typeparam name="TClient">The type ADNL UDP client.</typeparam>
public class AdnlUdpClientsList<TClient> : IReadOnlyCollection<KeyValuePair<Hash, TClient>>
    where TClient : AdnlUdpClient<TClient>
{
    /// <inheritdoc cref="AdnlUdpServer{TClient}.ClientFactory(IAdnlNode, IPEndPoint, AdnlClientType)"/>
    internal delegate TClient ClientFactory(IAdnlNode peerNode, IPEndPoint remoteEndPoint, AdnlClientType clientType);
    public ImmutableArray<Hash> Keys { get; private set; } = [];
    public ImmutableArray<TClient> Values { get; private set; } = [];
    public int Count => _optimizedClients.Count;

    /// <summary>
    /// The number of channels in the list.
    /// </summary>
    internal int ChannelCount => _optimizedChannels.Count;
    public TClient this[Hash key] => _optimizedClients[key];

    private readonly Lock _clientsSyncRoot = new();
    private readonly Lock _channelsSyncRoot = new();
    private readonly Lock _sortedSyncRoot = new();
    private readonly ILogger? _logger;
    private readonly ClientFactory _clientFactory;

    /// <summary>
    /// The list of clients grouped by its <see cref="IPublicKey"/> hash.
    /// </summary>
    private readonly Dictionary<Hash, TClient> _clients = [];

    /// <summary>
    /// The list of clients grouped by its hash of a channel's <see cref="ClientChannel.DecryptKey"/>.
    /// </summary>
    private readonly Dictionary<Hash, AdnlUdpClient<TClient>> _channels = [];

    /// <summary>
    /// The list of clients grouped and sorted by its <see cref="IPublicKey"/> hash.
    /// </summary>
    private readonly SortedList<Hash, TClient> _sortedClients = [];

    /// <summary>
    /// The read-optimized copy of the <see cref="_clients"/> list.
    /// </summary>
    private FrozenDictionary<Hash, TClient> _optimizedClients = FrozenDictionary<Hash, TClient>.Empty;

    /// <summary>
    /// The read-optimized copy of the <see cref="_channels"/> list.
    /// </summary>
    private FrozenDictionary<Hash, AdnlUdpClient<TClient>> _optimizedChannels
        = FrozenDictionary<Hash, AdnlUdpClient<TClient>>.Empty;
    internal AdnlUdpClientsList(ClientFactory clientFactory, ILogger? logger = null)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    /// <summary>
    /// <para>Adds a new client by its node information.</para>
    /// <para>If the client with the provided information already exists in the list, the existing client will be returned.</para>
    /// <para>This method is used for creating clients initiated by the server.</para>
    /// </summary>
    /// <param name="peerNode">The node information of the client.</param>
    /// <param name="remoteEndPoint">The remote endpoint of the client.</param>
    /// <returns>The new or existing client instance.</returns>
    internal TClient GetOrAdd(IAdnlNode peerNode, IPEndPoint remoteEndPoint)
    {
        Hash publicKeyHash = peerNode.IdShort.Id;

        lock (_clientsSyncRoot)
        {
            if (!_optimizedClients.TryGetValue(publicKeyHash, out TClient? udpClient))
            {
                udpClient = _clientFactory(peerNode, remoteEndPoint, AdnlClientType.Outgoing);
                AddClient(publicKeyHash, udpClient);
            }

            return udpClient;
        }
    }

    /// <summary>
    /// <para>Adds a new client by its node information.</para>
    /// <para>If the client with the provided information already exists in the list, the existing client will be returned.</para>
    /// <para>This method is used for creating clients initiated by a remote party.</para>
    /// </summary>
    /// <param name="publicKey">The public key of the client.</param>
    /// <param name="remoteEndPoint">The remote endpoint of the client.</param>
    /// <param name="addressList">The address list of the client.</param>
    /// <returns>The new or existing client instance.</returns>
    internal TClient GetOrAdd(
        IPublicKey publicKey,
        IPEndPoint remoteEndPoint,
        AddressList? addressList
    )
    {
        Hash publicKeyHash = publicKey.GetHash();

        lock (_clientsSyncRoot)
        {
            if (!_optimizedClients.TryGetValue(publicKeyHash, out TClient? udpClient))
            {
                AdnlNode peerNode = new()
                {
                    Id = publicKey,
                    AddressList = addressList ?? new() { Addresses = [] }
                };

                udpClient = _clientFactory(peerNode, remoteEndPoint, AdnlClientType.Incoming);
                AddClient(publicKeyHash, udpClient);
            }

            return udpClient;
        }
    }

    /// <summary>
    /// Adds a client to the channel's list.
    /// </summary>
    /// <param name="key">The hash of a channel's <see cref="ClientChannel.DecryptKey"/>.</param>
    /// <param name="udpClient">The client instance.</param>
    /// <returns><see cref="bool">true</see> if the client was added to the channel's list; otherwise, <see cref="bool">false</see>.</returns>
    internal bool TryAddChannel(Hash key, AdnlUdpClient<TClient> udpClient)
    {
        lock (_channelsSyncRoot)
        {
            if (_channels.TryAdd(key, udpClient))
            {
                _optimizedChannels = _channels.ToFrozenDictionary();

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Updates a channel key of a client.
    /// </summary>
    /// <param name="oldKey">The hash of a previous channel's <see cref="ClientChannel.DecryptKey"/>.</param>
    /// <param name="newKey">The hash of a new channel's <see cref="ClientChannel.DecryptKey"/>.</param>
    /// <returns><see cref="bool">true</see> if the client was updated; otherwise, <see cref="bool">false</see>.</returns>
    internal bool TryUpdateChannel(Hash oldKey, Hash newKey)
    {
        lock (_channelsSyncRoot)
        {
            if (_channels.Remove(oldKey, out AdnlUdpClient<TClient>? udpClient))
            {
                bool result = _channels.TryAdd(newKey, udpClient);
                _optimizedChannels = _channels.ToFrozenDictionary();

                return result;
            }
        }

        return false;
    }

    /// <summary>
    /// Tries to get the client by its <paramref name="idShort"/>.
    /// </summary>
    /// <param name="idShort">The client's short ID.</param>
    /// <param name="udpClient">The client instance.</param>
    /// <returns><see cref="bool">true</see> if the client exist in the clients list; otherwise, <see cref="bool">false</see>.</returns>
    internal bool TryGetByIdShort(IdShort idShort, [NotNullWhen(true)] out TClient? udpClient)
        => _optimizedClients.TryGetValue(idShort.Id, out udpClient);

    /// <summary>
    /// Tries to get the client by its channel <paramref name="key"/>.
    /// </summary>
    /// <param name="key">The hash of a channel's <see cref="ClientChannel.DecryptKey"/>.</param>
    /// <param name="udpClient">The client instance.</param>
    /// <returns><see cref="bool">true</see> if the client exist in the channels list; otherwise, <see cref="bool">false</see>.</returns>
    internal bool TryGetByChannel(Hash key, [NotNullWhen(true)] out AdnlUdpClient<TClient>? udpClient)
        => _optimizedChannels.TryGetValue(key, out udpClient);

    /// <summary>
    /// Removes the client from the clients list.
    /// </summary>
    /// <param name="udpClient">The client instance.</param>
    /// <inheritdoc cref="TryRemoveClient(Hash)"/>
    internal bool TryRemoveClient(AdnlUdpClient<TClient> udpClient)
        => TryRemoveClient(udpClient.PublicKey.GetHash());

    /// <summary>
    /// Removes the client from the clients list by its <see cref="IPublicKey"/> hash.
    /// </summary>
    /// <param name="key">The hash of a peer's <see cref="IPublicKey"/>.</param>
    /// <returns><see cref="bool">true</see> if the client was removed from the clients list; otherwise, <see cref="bool">false</see>.</returns>
    internal bool TryRemoveClient(Hash key)
    {
        lock (_clientsSyncRoot)
        {
            if (_clients.Remove(key, out _))
            {
                UpdateOptimizedClients();

                lock (_sortedSyncRoot)
                    _sortedClients.Remove(key);

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Removes the client from the channels list by its channel's <see cref="ClientChannel.DecryptKey"/> hash.
    /// </summary>
    /// <param name="key">The hash of a channel's <see cref="ClientChannel.DecryptKey"/>.</param>
    /// <returns><see cref="bool">true</see> if the client was removed from the channels list; otherwise, <see cref="bool">false</see>.</returns>
    internal bool TryRemoveChannel(Hash key)
    {
        lock (_channelsSyncRoot)
        {
            if (_channels.Remove(key))
            {
                _optimizedChannels = _channels.ToFrozenDictionary();

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Adds a client to the client list by its <see cref="IPublicKey"/> hash.
    /// </summary>
    /// <param name="key">The hash of a peer's <see cref="IPublicKey"/>.</param>
    /// <param name="udpClient">The client instance.</param>
    private void AddClient(Hash key, TClient udpClient)
    {
        _clients.Add(key, udpClient);
        UpdateOptimizedClients();

        lock (_sortedSyncRoot)
            _sortedClients.Add(key, udpClient);

#if DEBUG
        _logger?.Trace(
            $"Added client with public key '{key.ToString(BytesEncoding.Base64)}' " +
            $"and endpoint '{udpClient.RemoteEndPoint}'."
        );
#endif
    }

    /// <inheritdoc cref="SortedList{Hash, TValue}.GetKeyAtIndex(int)"/>
    public Hash GetKeyAtIndex(int index)
    {
        lock (_sortedSyncRoot)
            return _sortedClients.GetKeyAtIndex(index);
    }

    /// <inheritdoc cref="SortedList{TKey, TValue}.GetValueAtIndex(int)"/>
    public TClient GetClientAtIndex(int index)
    {
        lock (_sortedSyncRoot)
            return _sortedClients.GetValueAtIndex(index);
    }
    public List<TOutput> GetNearestNodes<TOutput>(
        Hash key,
        int maxCount,
        NearestNodeFinder<TClient, TOutput>.Selector selector
    )
    {
        lock (_sortedSyncRoot)
        {
            NearestNodeFinder<TClient, TOutput> nodeFinder = new(_sortedClients, key, selector);

            return nodeFinder.GetList(maxCount);
        }
    }

    /// <inheritdoc cref="IDictionary{Hash, TValue}.ContainsKey(Hash)"/>
    public bool ContainsKey(Hash key) => _optimizedClients.ContainsKey(key);

    /// <inheritdoc cref="IDictionary{Hash, TValue}.TryGetValue(Hash, out TValue)"/>
    public bool TryGetValue(Hash key, [MaybeNullWhen(false)] out TClient value)
        => _optimizedClients.TryGetValue(key,out value);
    public IEnumerator<KeyValuePair<Hash, TClient>> GetEnumerator() => _optimizedClients.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => _optimizedClients.GetEnumerator();
    private void UpdateOptimizedClients()
    {
        _optimizedClients = _clients.ToFrozenDictionary();
        Keys = _optimizedClients.Keys;
        Values = _optimizedClients.Values;
    }
}