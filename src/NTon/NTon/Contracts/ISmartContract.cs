using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TonClient;
using NTon.TonClient.DataStreams;

namespace NTon.Contracts;

/// <summary>
/// Exposes an interface to interact with a smart contract in the network.
/// </summary>
public interface ISmartContract
{
    /// <summary>
    /// The TON client.
    /// </summary>
    ITonClient TonClient { get; }

    /// <summary>
    /// The address of the smart contract in the network.
    /// </summary>
    IAddress Address { get; }

    /// <summary>
    /// The current status of the smart contract in the network.
    /// </summary>
    AccountStatus Status { get; }

    /// <summary>
    /// The TON balance of the smart contract in the network.
    /// </summary>
    Grams Balance { get; }

    /// <summary>
    /// Current <see cref="Base.TLB.Messages.StateInit">state init</see> of the smart contract in the network.
    /// </summary>
    StateInit? StateInit { get; }

    /// <summary>
    /// The <see cref="Base.TLB.Messages.StateInit">state init</see> for deploy the smart contract to the network.
    /// </summary>
    StateInit? DeployStateInit { get; }

    /// <summary>
    /// This parameter indicates the need to deploy a contract to the network.
    /// </summary>
    bool NeedToDeploy { get; }

    /// <summary>
    /// Sync the smart contract data.
    /// The smart contract data includes TON's balance, <see cref="Base.TLB.Messages.StateInit"/>,
    /// <see cref="Status"/> and other derived parameters.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="ITonClient.GetShardAccount" path="/exception"/>
    Task SyncData(CancellationToken cancellationToken = default);

    /// <summary>
    /// Directly sends an <see cref="ExtInMsgInfo">external message</see> to this smart contract in the network.
    /// <para>Before using this method, make sure the smart contract address has a positive TON balance to pay for gas.</para>
    /// </summary>
    /// <param name="body">The external message <see cref="MessageBase{TMsgInfo}.Body">body</see>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> SendMessage(ITLBSchema body, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deploys this smart contract to the network.
    /// <remarks>
    /// <para>An init state for the smart contract will be taken from the <see cref="DeployStateInit"/>.</para>
    /// <para>Before using this method, make sure the smart contract address has a positive TON balance to pay for gas.</para>
    /// </remarks>
    /// </summary>
    /// <param name="body">The message <see cref="MessageBase{TMsgInfo}.Body">body</see>. If the smart contract does not need input data, specify <see cref="Any.Empty"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <exception cref="InvalidOperationException"/>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> Deploy(ITLBSchema body, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deploys this smart contract to the network.
    /// <remarks>
    /// <para>It's an alias for the <see cref="Deploy(ITLBSchema, CancellationToken)"/> method, which gets the parameter <b>body</b> using the <see cref="GetDeployBody"/> method.</para>
    /// <para>An init state for the smart contract will be taken from the <see cref="DeployStateInit"/>.</para>
    /// <para>Before using this method, make sure the smart contract address has a positive TON balance to pay for gas.</para>
    /// </remarks>
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <exception cref="InvalidOperationException"/>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> Deploy(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the message <see cref="MessageBase{TMsgInfo}.Body">body</see> for deploying this smart contract.
    /// </summary>
    /// <returns>The message <see cref="MessageBase{TMsgInfo}.Body">body</see>.</returns>
    ITLBSchema GetDeployBody();
    IAccountStream GetAccountStream();
}