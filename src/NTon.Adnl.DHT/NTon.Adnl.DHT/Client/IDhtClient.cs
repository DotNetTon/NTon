using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.DHT.TL;
using NTon.TL;

namespace NTon.Adnl.DHT;

/// <summary>
/// Exposes an ADNL DHT client to communicate with a remote DHT peer.
/// </summary>
public interface IDhtClient : IAdnlUdpClient
{
    /// <summary>
    /// The DHT node information of the remote DHT peer.
    /// </summary>
    DhtNode? DhtNode { get; }

    /// <summary>
    /// Looks up for nearby DHT nodes that can store the <paramref name="keyHash"/>.
    /// </summary>
    /// <param name="keyHash">The hash of a <see cref="DhtKey">DHT value's key</see>.</param>
    /// <param name="params">The parameters of a lookup DHT value.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the nearby DHT nodes.</returns>
    /// <inheritdoc cref="AdnlClient.ExecuteQuery{T}(ITLSchema, Hash?, CancellationToken)" path="/exception"/>
    public Task<DhtNodes> FindNodes(
        Hash keyHash,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a FIND request to the remote peer to find the DHT value.
    /// </summary>
    /// <param name="request">The find DHT value request.</param>
    /// <param name="queryId">The query ID. If it is not specified, a random ID will be generated.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The result of its task contains the <see cref="DhtValueFound"/> object if value exists in remote peer;
    /// otherwise <see cref="DhtValueNotFound"/> object.
    /// </returns>
    /// <inheritdoc cref="AdnlClient.ExecuteQuery{T}(ITLSchema, Hash?, CancellationToken)" path="/exception"/>
    Task<IDhtValueResult> FindValue(DhtFindValue request, Hash? queryId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a STORE request to the remote peer.
    /// </summary>
    /// <param name="value">The DHT value to store.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="AdnlClient.ExecuteQuery{T}(ITLSchema, Hash?, CancellationToken)" path="/exception"/>
    Task StoreValue(DhtValue value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Requests a signed address list of the remote peer.
    /// </summary>
    /// <remarks>
    /// If this request is successful, the received signed address list will be set to the <see cref="DhtNode"/>.
    /// </remarks>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the signed address list.</returns>
    /// <inheritdoc cref="AdnlClient.ExecuteQuery{T}(ITLSchema, Hash?, CancellationToken)" path="/exception"/>
    Task<DhtNode> GetSignedAddressList(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a PING request to the remote peer.
    /// </summary>
    /// <param name="ping">The PING request. If it is not specified, a random request will be generated.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the PONG response.</returns>
    /// <inheritdoc cref="AdnlClient.ExecuteQuery{T}(ITLSchema, Hash?, CancellationToken)" path="/exception"/>
    Task<DhtPong> Ping(DhtPing? ping = null, CancellationToken cancellationToken = default);
}