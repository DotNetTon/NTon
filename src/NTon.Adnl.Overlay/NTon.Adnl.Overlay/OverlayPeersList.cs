using System.Collections.Frozen;

namespace NTon.Adnl.Overlay;

public class OverlayPeersList<TClient>
    where TClient : IOverlayPeer
{
    public FrozenDictionary<Hash, TClient> Clients { get; private set; } = FrozenDictionary<Hash, TClient>.Empty;

    private readonly Lock _syncRoot = new();
    private readonly Dictionary<Hash, TClient> _clients = [];
    public bool TryAdd(TClient client) => TryAdd(client.PublicKey.GetHash(), client);
    public bool TryAdd(Hash publicKeyHash, TClient client)
    {
        lock (_syncRoot)
        {
            if (!_clients.TryAdd(publicKeyHash, client))
                return false;

            Clients = _clients.ToFrozenDictionary();

            return true;
        }
    }
    public void Remove(TClient client) => Remove(client.PublicKey.GetHash());
    public void Remove(Hash publicKeyHash)
    {
        lock (_syncRoot)
        {
            if (!_clients.Remove(publicKeyHash))
                return;

            Clients = _clients.ToFrozenDictionary();
        }
    }
}