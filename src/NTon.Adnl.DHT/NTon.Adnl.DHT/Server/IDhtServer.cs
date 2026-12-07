using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.Overlay.TL;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.DHT;

/// <summary>
/// Exposes an ADNL DHT server.
/// </summary>
public interface IDhtServer : IAdnlUdpServer<DhtClient>
{
    /// <summary>
    /// The signed DHT node info of the server.
    /// </summary>
    DhtNode DhtNode { get; }

    /// <summary>
    /// The key-value database of the server.
    /// </summary>
    DhtDataBase DataBase { get; }
    bool StoreAddress(
        AdnlEd25519KeyPair signingKeys,
        AddressList addressList,
        int ttl = DhtValue.MaxTTL,
        bool propagate = true
    );
    bool StoreOverlayNodes(IReadOnlyList<OverlayNodeV1> nodesList, PubOverlay overlayId, bool propagate = true);

    /// <summary>
    /// Looks up overlay nodes by their overlay public key.
    /// </summary>
    /// <param name="overlayPublicKey">The overlay public key.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of overlay nodes.</returns>
    /// <inheritdoc cref="FindValue(Hash, FindValueParams, CancellationToken)"/>
    Task<OverlayNodesV1> FindOverlayNodes(
        PubOverlay overlayPublicKey,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Looks up an ADNL node address by their public key.
    /// </summary>
    /// <param name="publicKey">The public key of an ADNL node.</param>
    /// <inheritdoc cref="FindAdnlAddress(Hash, FindValueParams, CancellationToken)"/>
    Task<AdnlNode> FindAdnlAddress(
        IPublicKey publicKey,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Looks up an ADNL node address by their public key hash.
    /// </summary>
    /// <param name="publicKeyHash">The public key hash of an ADNL node.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the ADNL node.</returns>
    /// <inheritdoc cref="FindValue(Hash, FindValueParams, CancellationToken)"/>
    Task<AdnlNode> FindAdnlAddress(
        Hash publicKeyHash,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    );

    /// <param name="key">The DHT value's key.</param>
    /// <inheritdoc cref="FindValue(Hash, FindValueParams, CancellationToken)"/>
    Task<DhtValue> FindValue(
        DhtKey key,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Looks up a DHT value in the TON DHT or <see cref="DataBase"/>.
    /// </summary>
    /// <param name="keyHash">The hash of a <see cref="DhtKey">DHT value's key</see>.</param>
    /// <param name="params">The parameters of a lookup DHT value.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the found DHT value.</returns>
    /// <exception cref="DhtException"/>
    Task<DhtValue> FindValue(
        Hash keyHash,
        FindValueParams @params = default,
        CancellationToken cancellationToken = default
    );
}