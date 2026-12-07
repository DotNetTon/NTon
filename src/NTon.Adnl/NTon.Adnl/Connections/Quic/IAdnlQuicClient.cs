using System.Net;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Connections.Quic;

/// <summary>
/// Exposes an ADNL QUIC client to communicate with a remote peer.
/// </summary>
public interface IAdnlQuicClient : IAsyncDisposable
{
    /// <summary>
    /// <see cref="bool">true</see> if the <see cref="IAdnlQuicClient"/> was connected to the remote party;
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
    /// Executes an ADNL query with awaiting a result.
    /// </summary>
    /// <typeparam name="T">The expected type of the query result.</typeparam>
    /// <param name="request">The request data.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the query result.</returns>
    /// <exception cref="AdnlException"/>
    Task<T> ExecuteQuery<T>(ITLSchema request, CancellationToken cancellationToken = default)
        where T : IDeserializableTLSchema;
    Task AcceptRequest(CancellationToken cancellationToken = default);
}