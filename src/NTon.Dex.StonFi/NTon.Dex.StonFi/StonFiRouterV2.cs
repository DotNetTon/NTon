using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.StonFi;

public class StonFiRouterV2 : WalletManagedSmartContract
{
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public StonFiRouterV2(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public StonFiRouterV2(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <summary>
    /// Returns an address of a vault for a specified asset and user.
    /// </summary>
    /// <param name="userAddress">The address of the Vault's owner.</param>
    /// <param name="tokenWalletAddress">The address of the Router's jetton wallet.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the address of the vault.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/router#get_vault_address"/>
    public async Task<IAddress> GetVaultAddress(IAddress userAddress, IAddress tokenWalletAddress, CancellationToken cancellationToken = default)
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(userAddress));
        writer.StoreCellSlice(new MsgAddressStd(tokenWalletAddress));

        VmStack stack = await RunGetMethod(
            "get_vault_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }

    /// <summary>
    /// <para>Returns an address of a pool for a specified pair of assets.</para>
    /// <para>It's necessary to specify addresses of Jetton wallets of the Router as the arguments of this method.
    /// These addresses can be retrieved with <see cref="JettonMaster.GetWalletAddress(IAddress, CancellationToken)"/> of the JettonMaster.</para>
    /// </summary>
    /// <param name="address1">The address of the Router's wallet of first Jetton.</param>
    /// <param name="address2">The address of the Router's wallet of second Jetton.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the address of the pool.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/router#get_pool_address"/>
    public async Task<IAddress> GetPoolAddress(IAddress address1, IAddress address2, CancellationToken cancellationToken = default)
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(address1));
        writer.StoreCellSlice(new MsgAddressStd(address2));

        VmStack stack = await RunGetMethod(
            "get_pool_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }

    /// <summary>
    /// Returns the current state of the Router.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="RouterV2Data"/> class.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/router#get_router_data"/>
    public async Task<RouterV2Data> GetRouterData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_router_data", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadVmStackSchema<RouterV2Data>();
    }

    /// <summary>
    /// Returns the current Router version.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="RouterV2Version"/> class.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.ston.fi/developer-section/api-reference-v2/router#get_router_version"/>
    public async Task<RouterV2Version> GetRouterVersion(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_router_version", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadVmStackSchema<RouterV2Version>();
    }
}