using System.Net;
using NTon.Adnl.Queries;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Connections;

/// <summary>
/// Exposes an ADNL client.
/// </summary>
public interface IAdnlClient : IDisposable
{
    /// <summary>
    /// <see cref="bool">true</see> if the <see cref="IAdnlClient"/> was connected to the remote party;
    /// otherwise, <see cref="bool">false</see>.
    /// </summary>
    bool IsConnected { get; }

    /// <summary>
    /// The type of the client.
    /// </summary>
    AdnlClientType Type { get; }

    /// <summary>
    /// The ADNL public key of the remote peer.
    /// </summary>
    IPubCipherKey PublicKey { get; }

    /// <summary>
    /// The IP endpoint of the remote peer.
    /// </summary>
    IPEndPoint RemoteEndPoint { get; }

    /// <summary>
    /// The creation date (UTC Unix timestamp) of this client.
    /// </summary>
    int CreateDate { get; }

    /// <summary>
    /// A time (UTC) when the last packet was received.
    /// </summary>
    DateTimeOffset LastReceiveTime { get; }

    /// <summary>
    /// A time (UTC) when the last packet was sent.
    /// </summary>
    DateTimeOffset LastSendTime { get; }

    /// <summary>
    /// The list of active queries.
    /// </summary>
    QueryManager QueryManager { get; }

    /// <summary>
    /// Represents the method that will handle the <see cref="OnDisconnect"/> event of an <see cref="IAdnlClient"/>.
    /// </summary>
    /// <param name="client">The ADNL client of the event.</param>
    /// <param name="exception">The thrown exception. If null, the connection was closed manually.</param>
    delegate void DisconnectEvent(IAdnlClient client, Exception? exception);

    /// <summary>
    /// Occurs when the client is disconnected.
    /// </summary>
    event DisconnectEvent OnDisconnect;

    /// <summary>
    /// Executes an ADNL query with awaiting a result.
    /// </summary>
    /// <typeparam name="T">The expected type of the query result.</typeparam>
    /// <param name="request">The request data.</param>
    /// <param name="queryId">The query ID. If it is not specified, a random ID will be generated.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the query result.</returns>
    /// <exception cref="AdnlException"/>
    Task<T> ExecuteQuery<T>(ITLSchema request, Hash? queryId = null, CancellationToken cancellationToken = default)
        where T : IDeserializableTLSchema;

    /// <summary>
    /// It sends custom data wrapped in an <see cref="AdnlCustom"/> message. 
    /// </summary>
    /// <param name="data">The data to send.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SendCustom(ITLSchema data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects from the remote party.
    /// </summary>
    void Disconnect();
}