using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.TLB;
using NTon.TonClient.DataStreams;
using NTon.TonNode.TL;
using NTon.TWM;

namespace NTon.TonClient;

/// <summary>
/// Exposes a client to interact with the TON blockchain.
/// </summary>
public interface ITonClient : IDisposable
{
    /// <summary>
    /// Gets the latest masterchain block ID.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the latest masterchain block ID.</returns>
    Task<IBlockIdExt> GetLatestMasterchainInfo(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a specified masterchain block ID by a sequence number.
    /// </summary>
    /// <param name="seqNo">The sequence number of a masterchain block.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the masterchain block ID.</returns>
    Task<IBlockIdExt> GetMasterchainInfo(uint seqNo, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a smart contract information.
    /// </summary>
    /// <param name="address">The address of the smart contract.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the smart contract information.</returns>
    /// <exception cref="TonClientException"/>
    Task<ShardAccount> GetShardAccount(IAddress address, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs a GET method of a smart contract.
    /// </summary>
    /// <param name="address">The address of the smart contract.</param>
    /// <param name="method">The name of the method.</param>
    /// <param name="params">The input params.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the result of executing the GET method.</returns>
    /// <exception cref="TonClientException"/>
    /// <exception cref="TWMException"/>
    Task<VmStack> RunSmcMethod(IAddress address, string method, VmStack? @params = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a message to the blockchain.
    /// </summary>
    /// <param name="message">The message to send.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <exception cref="TonClientException"/>
    Task<Message> SendMessage(Message message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets full blockchain config.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the full blockchain config.</returns>
    /// <exception cref="TonClientException"/>
    Task<IBlockchainConfig> GetConfigAll(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a single blockchain config parameter.
    /// </summary>
    /// <typeparam name="T">The type of the config parameter.</typeparam>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the single blockchain config parameter.</returns>
    /// <exception cref="TonClientException"/>
    Task<T> GetConfigParam<T>(CancellationToken cancellationToken = default)
        where T : IConfigParam, IDeserializableTLBSchema<T>;
    IAccountStream GetAccountStream(IAddress address);
    IMempoolStream GetMempoolStream();
}