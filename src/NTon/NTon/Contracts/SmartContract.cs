using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.TLB;
using NTon.TonClient;
using NTon.TonClient.DataStreams;

namespace NTon.Contracts;

/// <summary>
/// Represents base functions to interact with an unspecified smart contract.
/// </summary>
public class SmartContract : ISmartContract
{
    public ITonClient TonClient { get; }
    public IAddress Address { get; }
    public AccountStatus Status { get; protected set; }
    public Grams Balance { get; protected set; } = Grams.Zero;
    public StateInit? StateInit { get; protected set; }
    public StateInit? DeployStateInit { get; protected init; }
    public bool NeedToDeploy => Status is AccountStatus.Uninit or AccountStatus.Nonexist;

    private IAccountStream? _transactionsStream;

    /// <summary>
    /// Initializes a new instance of the <see cref="SmartContract"/> class to interact with a smart contract on specified address in the network.
    /// </summary>
    /// <param name="client">The TON client.</param>
    /// <param name="address">The address of the smart contract in the network.</param>
    /// <param name="status">The current status of the smart contract in the network.</param>
    public SmartContract(ITonClient client, IAddress address, AccountStatus status = AccountStatus.Nonexist)
    {
        TonClient = client;
        Address = address;
        Status = status;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SmartContract"/> class to deploy a smart contract to the network.
    /// </summary>
    /// <param name="client">The TON client.</param>
    /// <param name="deployStateInit">The <see cref="Base.TLB.Messages.StateInit">state init</see> for deploy the smart contract.</param>
    /// <param name="workchain">Workchain where smart contract of destination address placed.</param>
    public SmartContract(ITonClient client, StateInit deployStateInit, Workchain workchain = Workchain.Basechain)
    {
        TonClient = client;
        Address = deployStateInit.CalculateAddress(workchain);
        DeployStateInit = deployStateInit;
        Status = AccountStatus.Nonexist;
    }
    public virtual async Task SyncData(CancellationToken cancellationToken = default)
    {
        ShardAccount shardAccount = await TonClient.GetShardAccount(Address, cancellationToken).ConfigureAwait(false);

        ProcessAccountState(shardAccount);
    }

    /// <summary>
    /// Processes account state after <see cref="SyncData(CancellationToken)">synchronization</see>.
    /// </summary>
    /// <param name="shardAccount">Account data received as a result of synchronization.</param>
    protected virtual void ProcessAccountState(ShardAccount shardAccount)
    {
        if (shardAccount.Account is AccountExist account)
        {
            Balance = account.Storage.Balance.Grams;

            switch (account.Storage.State)
            {
                case AccountActive accountActive:
                    StateInit = accountActive.StateInit;
                    Status = AccountStatus.Active;
                    break;
                case AccountFrozen:
                    StateInit = null;
                    Status = AccountStatus.Frozen;
                    break;
                case AccountUninit:
                    StateInit = null;
                    Status = AccountStatus.Uninit;
                    break;
                default:
                    throw new NotSupportedException(account.Storage.State.GetType().Name);
            }
        }
        else
        {
            Balance = Grams.Zero;
            StateInit = null;
            Status = AccountStatus.Nonexist;
        }
    }

    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)" />
    public virtual Task<VmStack> RunGetMethod(
        string method,
        VmStack? @params = null,
        CancellationToken cancellationToken = default
    ) => TonClient.RunSmcMethod(Address, method, @params, cancellationToken);
    public virtual Task<Message> SendMessage(ITLBSchema body, CancellationToken cancellationToken = default)
    {
        StateInit? stateInit = null;

        if (DeployStateInit != null && NeedToDeploy)
            stateInit = DeployStateInit;

        return SendMessage(body, stateInit, cancellationToken);
    }

    /// <inheritdoc cref="SendMessage(ITLBSchema, CancellationToken)"/>
    /// <param name="stateInit">The message <see cref="MessageBase{TMsgInfo}.Init">state init</see>.</param>
    protected virtual Task<Message> SendMessage(
        ITLBSchema body,
        StateInit? stateInit = null,
        CancellationToken cancellationToken = default
    )
    {
        return TonClient.SendMessage(new Message
        {
            Info = new ExtInMsgInfo
            {
                Destination = new MsgAddressStd(Address)
            },
            Init = stateInit,
            Body = body
        }, cancellationToken);
    }
    public Task<Message> Deploy(ITLBSchema body, CancellationToken cancellationToken = default)
    {
        if (!NeedToDeploy)
            throw new InvalidOperationException("Smart contract is already deployed.");

        if (DeployStateInit == null)
            throw new InvalidOperationException($"For deploying smart contract parameter {nameof(DeployStateInit)} should be specified.");

        return SendMessage(body, DeployStateInit, cancellationToken);
    }
    public virtual Task<Message> Deploy(CancellationToken cancellationToken = default)
        => Deploy(GetDeployBody(), cancellationToken);
    public virtual ITLBSchema GetDeployBody() => Any.Empty;
    public virtual IAccountStream GetAccountStream()
    {
        if (_transactionsStream is null)
        {
            _transactionsStream = TonClient.GetAccountStream(Address);
            _transactionsStream.OnAccountState += ProcessAccountState;
        }

        return _transactionsStream;
    }
}