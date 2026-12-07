using NTon.Adnl.Connections.Udp;
using NTon.TonClient;

namespace NTon.Adnl.Http;

public record TonHttpClientConfig : AdnlUdpServerConfig
{
    public required ITonClient TonClient { get; init; }
}