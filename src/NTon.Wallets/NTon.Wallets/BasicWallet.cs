using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.TonClient;

namespace NTon.Wallets;

/// <summary>
/// Represents an abstraction of a basic wallet smart contract.
/// </summary>
/// <inheritdoc/>
/// <typeparam name="TMessage">The type of <see cref="IMessage.Body">message body</see> that the wallet smart contract uses for transfers.</typeparam>
/// <typeparam name="TStorage">The type of <see cref="ITLBSchema">TL-B</see> schema that the wallet smart contract uses for storing data.</typeparam>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#basic-wallets"/>
public abstract class BasicWallet<TMessage, TStorage> : Wallet<TMessage>
    where TMessage : ITLBSchema
    where TStorage : IBasicWalletStorage, IDeserializableTLBSchema<TStorage>
{
    /// <summary>
    /// The current sequence number value in the wallet smart contract that is stored in <see cref="IBasicWalletStorage.SeqNo">data</see>.
    /// </summary>
    public uint SeqNo { get; protected set; }

    /// <summary>
    /// The parameter which is used to set a time limit for a transaction in case you don't want it to be confirmed too late.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    public TimeSpan ValidTimeout
    {
        get;
        set
        {
            double totalSeconds = value.TotalSeconds;

            if (totalSeconds is < 1 or > uint.MaxValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(ValidTimeout),
                    $"Should be between 1 and {uint.MaxValue} seconds."
                );
            }

            field = value;
            ValidTimeoutSeconds = (uint)totalSeconds;
        }
    }

    /// <summary>
    /// Readonly alias of the parameter <see cref="ValidTimeout"/> represented in seconds.
    /// </summary>
    public uint ValidTimeoutSeconds { get; private set; }

    private static readonly TimeSpan DefaultValidTimeout = TimeSpan.FromSeconds(30);
    public BasicWallet(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId)
        : base(client, address, keyPair, walletId) => ValidTimeout = DefaultValidTimeout;
    protected override void ProcessAccountState(ShardAccount shardAccount)
    {
        base.ProcessAccountState(shardAccount);

        if (StateInit is { Data: not null })
        {
            TStorage contractData = StateInit.Data.Load<TStorage>();
            SeqNo = contractData.SeqNo;
        }
        else
        {
            SeqNo = 0;
        }
    }
    public override async Task<Message> Transfer(TMessage body, CancellationToken cancellationToken = default)
    {
        Message message = await base.Transfer(body, cancellationToken).ConfigureAwait(false);
        SeqNo++;

        return message;
    }

    /// <summary>
    /// Executes the GET method of the contract to get the <see cref="SeqNo">sequence number</see>.
    /// <para>After successful execution, parameter <see cref="SeqNo"/> will be updated to the received value.</para>
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the the <see cref="SeqNo">sequence number</see>.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    public virtual async Task<uint> GetSeqNo(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("seqno", cancellationToken: cancellationToken).ConfigureAwait(false);
        SeqNo = stack.LoadInteger<uint>();

        return SeqNo;
    }

    /// <summary>
    /// Executes the GET method of the contract to get the <see cref="IBasicWalletStorage.PublicKey">public key</see>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the the <see cref="IBasicWalletStorage.PublicKey">public key</see>.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    public virtual async Task<Hash> GetPublicKey(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_public_key",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadHash();
    }
}