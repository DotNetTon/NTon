using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.TLB;
using NTon.TonClient;

namespace NTon.Wallets;

/// <summary>
/// Represents base functions to interact with an unspecified smart contract via a <see cref="IWallet">wallet</see> contract.
/// </summary>
public class WalletManagedSmartContract : SmartContract, IWalletManagedSmartContract
{
    /// <summary>
    /// Wallet that will be used to send messages to this contract.
    /// <para>If a wallet instance is not passed via the constructor of that contract, an exception will be thrown.</para>
    /// </summary>
    /// <exception cref="InvalidOperationException"/>
    public IWallet Wallet
    {
        get
        {
            if (_wallet is null)
            {
                throw new InvalidOperationException(
                    $"A wallet instance is not provided to {GetType().Name} contract. " +
                    "To interact with the contract via a wallet, " +
                    "pass a wallet instance via the constructor of that contract."
                );
            }

            return _wallet;
        }
    }
    public bool WalletExists => _wallet is not null;

    /// <inheritdoc/>
    /// <remarks>Default is 0.2 TON.</remarks>
    public virtual Grams DefaultGas { get; set; } = DefGas;

    private static readonly Grams DefGas = Grams.FromCoins(0.2M);
    private readonly IWallet? _wallet;

    /// <summary>
    /// Initializes a new instance of the contract to interact with a smart contract without wallet-manageable functions.
    /// </summary>
    /// <inheritdoc cref="SmartContract(ITonClient, IAddress, AccountStatus)"/>
    public WalletManagedSmartContract(ITonClient client, IAddress address, AccountStatus status = AccountStatus.Nonexist)
        : base(client, address, status) { }

    /// <summary>
    /// Initializes a new instance of the contract to interact with a smart contract without wallet-manageable functions.
    /// </summary>
    /// <inheritdoc cref="SmartContract(ITonClient, StateInit, Workchain)"/>
    public WalletManagedSmartContract(ITonClient client, StateInit deployStateInit, Workchain workchain = Workchain.Basechain)
        : base(client, deployStateInit, workchain) { }

    /// <summary>
    /// Initializes a new instance of the contract to interact with a smart contract with wallet-manageable functions.
    /// </summary>
    /// <param name="wallet"><inheritdoc cref="IWalletManagedSmartContract.Wallet" path="/summary"/></param>
    /// <inheritdoc cref="SmartContract(ITonClient, IAddress, AccountStatus)"/>
    public WalletManagedSmartContract(IWallet wallet, IAddress address, AccountStatus status = AccountStatus.Nonexist)
        : base(wallet.TonClient, address, status) => _wallet = wallet;

    /// <summary>
    /// Initializes a new instance of the contract to interact with a smart contract with wallet-manageable functions.
    /// </summary>
    /// <param name="wallet"><inheritdoc cref="IWalletManagedSmartContract.Wallet" path="/summary"/></param>
    /// <inheritdoc cref="SmartContract(ITonClient, StateInit, Workchain)"/>
    public WalletManagedSmartContract(IWallet wallet, StateInit deployStateInit, Workchain workchain = Workchain.Basechain)
        : base(wallet.TonClient, deployStateInit, workchain) => _wallet = wallet;
    public virtual Task<Message> SendMessageViaWallet(
        ITLBSchema body,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return Wallet.Transfer(new WalletTransfer(Address)
        {
            Amount = gas ?? DefaultGas,
            Data = body
        }, cancellationToken);
    }
}