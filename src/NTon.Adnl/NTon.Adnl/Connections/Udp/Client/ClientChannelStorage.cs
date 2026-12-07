namespace NTon.Adnl.Connections.Udp;

internal class ClientChannelStorage<TClient>(AdnlUdpClient<TClient> client) : IClientChannelStorage
    where TClient : AdnlUdpClient<TClient>
{
    public void Add(Hash key)
        => client.UdpServer.Clients.TryAddChannel(key, client);
    public void Update(Hash oldKey, Hash newKey)
        => client.UdpServer.Clients.TryUpdateChannel(oldKey, newKey);
    public void Remove(Hash key)
        => client.UdpServer.Clients.TryRemoveChannel(key);
}