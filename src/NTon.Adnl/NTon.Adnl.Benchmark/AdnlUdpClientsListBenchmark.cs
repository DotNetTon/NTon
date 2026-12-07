using System.Net;
using System.Security.Cryptography;
using BenchmarkDotNet.Attributes;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.TL;
using NTon.TL;

namespace NTon.Adnl.Benchmark;

[MemoryDiagnoser]
public class AdnlUdpClientsListBenchmark
{
    private static readonly AdnlUdpClientsList<ClientMock> ClientsList = new(ClientFactory);
    private static readonly Hash[] Clients = new Hash[1000];
    static AdnlUdpClientsListBenchmark()
    {
        for (int i = 0; i < Clients.Length; i++)
        {
            Hash key = Hash.CreateRandom();
            Clients[i] = key;
            ClientsList.TryAddChannel(key, null!);
        }

        RandomNumberGenerator.Shuffle(Clients.AsSpan());
    }

    [IterationCount(100)]
    [Benchmark]
    public void TryGetByChannel()
    {
        for (int i = 0; i < Clients.Length; i++)
            ClientsList.TryGetByChannel(Clients[i], out _);
    }
    public static ClientMock ClientFactory(IAdnlNode peerNode, IPEndPoint remoteEndPoint, AdnlClientType clientType)
    {
        return new(null!, peerNode, remoteEndPoint, clientType);
    }
}
public class ClientMock(AdnlUdpServer<ClientMock> udpServer, IAdnlNode peerNode, IPEndPoint remoteEndPoint, AdnlClientType clientType)
    : AdnlUdpClient<ClientMock>(udpServer, peerNode, remoteEndPoint, clientType)
{
    protected override ITLSchema HandleCustom(ITLSchema request) => throw new NotSupportedException();
    protected override ITLSchema HandleQuery(ITLSchema request) => throw new NotSupportedException();
}