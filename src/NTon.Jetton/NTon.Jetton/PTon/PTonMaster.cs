using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Jetton.PTon.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Jetton.PTon;

/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/c9adc9daa034d9b3a2f4efea17bb3721fa2f1388/text/0161-pton-standard.md"/>
public class PTonMaster : JettonMaster
{
    public static Address ContractAddress { get; } = NTon.Address.FromString("0:671963027f7f85659ab55b821671688601cdcf1ee674fc7fbbb1a776a18d34a3");

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public PTonMaster(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public PTonMaster(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public PTonMaster(ITonClient client) : base(client, ContractAddress) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public PTonMaster(IWallet wallet) : base(wallet, ContractAddress) { }
    public new Task<PTonWallet> InitJettonWallet(IWallet wallet, CancellationToken cancellationToken = default)
        => PTonWallet.InitAsync(wallet, this, cancellationToken);
    public virtual Task<Message> DeployWallet(
        IAddress address,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        MsgAddressStd msgAddress = new(address);

        return DeployWallet(new DeployWallet
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            OwnerAddress = msgAddress,
            ExcessesAddress = msgAddress
        }, gas, cancellationToken);
    }
    public virtual Task<Message> DeployWallet(
        DeployWallet request,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => SendMessageViaWallet(request, gas, cancellationToken);

    /// <summary>
    /// Returns the current PTon version.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="PTonVersion"/> class.</returns>
    public virtual async Task<PTonVersion> GetVersion(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_version",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<PTonVersion>();
    }
}