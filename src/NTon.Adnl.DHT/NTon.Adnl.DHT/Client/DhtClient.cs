using System.Net;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;
using NTon.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT;

public class DhtClient(
    DhtServer dhtServer,
    IAdnlNode peerNode,
    IPEndPoint remoteEndPoint,
    AdnlClientType clientType
) : AdnlUdpClient<DhtClient>(dhtServer, peerNode, remoteEndPoint, clientType), IDhtClient
{
    public DhtNode? DhtNode { get; private set; } = peerNode as DhtNode;
    public Task<DhtNodes> FindNodes(
        Hash keyHash,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    )
    {
        DhtFindNode request = new()
        {
            Key = keyHash,
            K = @params.K
        };

        return ExecuteQuery<DhtNodes>(request, cancellationToken: cancellationToken);
    }
    public Task<IDhtValueResult> FindValue(DhtFindValue request, Hash? queryId = null, CancellationToken cancellationToken = default)
        => ExecuteQuery<IDhtValueResult>(request, queryId, cancellationToken);
    public Task StoreValue(DhtValue value, CancellationToken cancellationToken = default)
        => ExecuteQuery<DhtStored>(new DhtStore { Value = value }, cancellationToken: cancellationToken);
    public async Task<DhtNode> GetSignedAddressList(CancellationToken cancellationToken = default)
    {
        DhtNode dhtNode = DhtNode = await ExecuteQuery<DhtNode>(
            DhtGetSignedAddressList.Instance,
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return dhtNode;
    }
    public Task<DhtPong> Ping(DhtPing? ping = null, CancellationToken cancellationToken = default)
        => ExecuteQuery<DhtPong>(ping ?? DhtPing.CreateRandom(), cancellationToken: cancellationToken);
    protected override ITLSchema? HandleQuery(ITLSchema request)
    {
        if (request is not IDhtTLSchema dhtRequest)
        {
            throw new DhtException(
                $"The query contains data with the type of '{request.GetType().Name}' " +
                $"that is not assigned by the '{nameof(IDhtTLSchema)}'."
            );
        }

        return HandleRequest(dhtRequest);
    }
    protected override ITLSchema? HandleCustom(ITLSchema request) => null;
    public ITLSchema? HandleRequest(IDhtTLSchema request)
    {
        return request switch
        {
            DhtQuery query => OnQuery(query),
            DhtGetSignedAddressList => dhtServer.DhtNode,
            DhtPing ping => DhtPong.CreateFromPing(ping),
            DhtFindNode findNode => OnFindNode(findNode),
            DhtFindValue findValue => OnFindValue(findValue),
            DhtStore store => OnStore(store),
            _ => throw new NotSupportedException($"{nameof(IDhtTLSchema)} {request.GetType().Name}")
        };
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    /// <exception cref="DhtException"/>
    private ITLSchema? OnQuery(DhtQuery query)
    {
        if (DhtNode is null && query.Node.VerifySign())
            DhtNode = query.Node;

        return query.Data switch
        {
            DhtQuery => throw new DhtException("Recursive query detected."),
            _ => HandleQuery(query.Data)
        };
    }
    private DhtNodes OnFindNode(DhtFindNode findNode)
    {
        return new DhtNodes
        {
            List = dhtServer.Clients.GetNearestNodes(findNode.Key, findNode.K, x => x.DhtNode)
        };
    }
    private ITLSchema OnFindValue(DhtFindValue findValue)
    {
        if (dhtServer.DataBase.TryGetValue(findValue.Key, out DhtValue? value))
            return new DhtValueFound { Value = value };

#if DEBUG
        Logger?.Debug($"Value '{findValue.Key.ToString(BytesEncoding.Base64)}' not found.");
#endif

        return new DhtValueNotFound
        {
            Nodes = new()
            {
                List = dhtServer.Clients.GetNearestNodes(findValue.Key, findValue.K, x => x.DhtNode)
            }
        };
    }
    private DhtStored? OnStore(DhtStore store)
    {
        DhtValue value = store.Value;

        if (!dhtServer.DataBase.Store(value))
            return null;

#if DEBUG
        Logger?.Debug($"Value '{value.KeyDescription.Key.GetHash().ToString(BytesEncoding.Base64)}' stored.");
#endif

        return DhtStored.Instance;
    }
}