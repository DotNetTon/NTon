namespace NTon.Adnl.Connections.Udp;

internal interface IClientChannelStorage
{
    void Add(Hash key);
    void Update(Hash oldKey, Hash newKey);
    void Remove(Hash key);
}