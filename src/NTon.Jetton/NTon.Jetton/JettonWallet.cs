using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Jetton.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Jetton;

/// <summary>
/// Represents a Jetton wallet smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0074-jettons-standard.md#jetton-wallet-smart-contract"/>
public class JettonWallet :
    WalletManagedSmartContract,
    IJettonWallet
{
    public JettonMaster JettonMaster { get; }
    public Coins JettonBalance { get; private set; } = Coins.Zero;
    public bool WalletIsValid { get; protected set; }

    /// <param name="jettonMaster">The instance of the Jetton master smart contract.</param>
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public JettonWallet(ITonClient client, IAddress address, JettonMaster jettonMaster)
        : base(client, address) => JettonMaster = jettonMaster;

    /// <param name="jettonMaster">The instance of the Jetton master smart contract.</param>
    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public JettonWallet(IWallet wallet, IAddress address, JettonMaster jettonMaster)
        : base(wallet, address) => JettonMaster = jettonMaster;

    /// <summary>
    /// Initializes a new instance of the <see cref="JettonWallet"/> class for specified Jetton master smart contract.
    /// </summary>
    /// <param name="wallet">The instance of the <see cref="IWallet">wallet</see> (v4r2, v5r1 and etc.) smart contract of the owner Jetton wallet.</param>
    /// <param name="jettonMasterAddress">The address of the Jetton master smart contract.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="JettonWallet"/> class.</returns>
    /// <inheritdoc cref="InitAsync(IWallet, JettonMaster, CancellationToken)" path="/exception"/>
    public static async Task<JettonWallet> InitAsync(
        IWallet wallet,
        IAddress jettonMasterAddress,
        CancellationToken cancellationToken = default
    )
    {
        JettonMaster jettonMaster = await JettonMaster.InitAsync(
            wallet.TonClient,
            jettonMasterAddress,
            cancellationToken
        ).ConfigureAwait(false);

        return await InitAsync(wallet, jettonMaster, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="JettonWallet"/> class for specified Jetton master smart contract.
    /// </summary>
    /// <param name="wallet">The instance of the <see cref="IWallet">wallet</see> (v4r2, v5r1 and etc.) smart contract of the owner Jetton wallet.</param>
    /// <param name="jettonMaster">The instance of the <see cref="Jetton.JettonMaster">Jetton master</see> smart contract.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="JettonWallet"/> class.</returns>
    /// <inheritdoc cref="SyncData(CancellationToken)" path="/exception"/>
    public static async Task<JettonWallet> InitAsync(
        IWallet wallet,
        JettonMaster jettonMaster,
        CancellationToken cancellationToken = default
    )
    {
        IAddress jettonWalletAddress = await jettonMaster.GetWalletAddress(
            wallet.Address,
            cancellationToken
        ).ConfigureAwait(false);
        JettonWallet jettonWallet = new(wallet, jettonWalletAddress, jettonMaster);

        await jettonWallet.SyncData(cancellationToken).ConfigureAwait(false);

        return jettonWallet;
    }

    /// <inheritdoc cref="SmartContract.SyncData(CancellationToken)"/>
    /// <inheritdoc cref="GetWalletData(CancellationToken)" path="/exception"/>
    public override async Task SyncData(CancellationToken cancellationToken = default)
    {
        await base.SyncData(cancellationToken).ConfigureAwait(false);

        if (Status == AccountStatus.Active)
        {
            await GetWalletData(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            JettonBalance = Coins.Zero;
            WalletIsValid = false;
        }
    }
    public virtual Task<Message> Transfer(
        IAddress destination,
        Coins amount,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => Wallet.Transfer(CreateTransferRequest(destination, amount, gas), cancellationToken);
    public virtual Task<Message> Transfer(
        JettonTransfer request,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => Wallet.Transfer(CreateTransferRequest(request, gas), cancellationToken);
    public IWalletTransfer CreateTransferRequest(JettonTransfer request, Grams? gas = null)
    {
        return new WalletTransfer(Address)
        {
            Amount = gas ?? DefaultGas,
            Data = request
        };
    }
    public IWalletTransfer CreateTransferRequest(IAddress destination, Coins amount, Grams? gas = null)
    {
        return CreateTransferRequest(new JettonTransfer
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Amount = amount,
            Destination = new MsgAddressStd(destination),
            ResponseDestination = new MsgAddressStd(Wallet.Address),
            ForwardAmount = Grams.OneNano
        }, gas);
    }
    public virtual Task<Message> Burn(Coins amount, Grams? gas = null, CancellationToken cancellationToken = default)
    {
        return Burn(new JettonBurn
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Amount = amount,
            ResponseDestination = new MsgAddressStd(Wallet.Address)
        }, gas, cancellationToken);
    }
    public virtual Task<Message> Burn(JettonBurn request, Grams? gas = null, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(request, gas, cancellationToken);
    public virtual Task<Message> TopUp(Grams amount, CancellationToken cancellationToken = default)
        => TopUp(amount, new JettonTopUp { QueryId = QueryIdGenerator.GetUInt64() }, cancellationToken);
    public virtual Task<Message> TopUp(Grams amount, JettonTopUp request, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(request, amount, cancellationToken);
    public virtual async Task<JettonWalletData> GetWalletData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_wallet_data",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
        JettonWalletData walletData = stack.LoadVmStackSchema<JettonWalletData>();

        walletData.Balance.Decimals = JettonMaster.Decimals;
        JettonBalance = walletData.Balance;
        WalletIsValid = KnownJettonWallets.Contains(walletData.JettonWalletCode.GetHash());

        return walletData;
    }
    public Coins CreateCoins(decimal amount) => JettonMaster.CreateCoins(amount);
    public bool TryCreateCoins(decimal amount, [NotNullWhen(true)] out Coins? coins)
        => JettonMaster.TryCreateCoins(amount, out coins);
}