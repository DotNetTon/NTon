using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.DeDust.TLB;
using NTon.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

/// <summary>
/// A DeDust's factory smart contract that creates other contracts (such as various types of pools or vaults).
/// </summary>
/// <seealso href="https://docs.dedust.io/docs/concepts#factory"/>
public class DeDustFactory : WalletManagedSmartContract
{
    public static IAddress ContractAddress { get; } = NTon.Address.FromString("0:5f0564fb5f604783db57031ce1cf668a88d4d4d6da6de4db222b4b920d6fd800");
    public override Grams DefaultGas { get; set; } = Grams.FromCoins(0.1M);

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public DeDustFactory(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public DeDustFactory(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public DeDustFactory(ITonClient client) : base(client, ContractAddress) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public DeDustFactory(IWallet wallet) : base(wallet, ContractAddress) { }

    /// <summary>
    /// Sends message to the blockchain that will create a <see cref="DeDustPool"/> contract from a given input.
    /// </summary>
    /// <param name="asset0">The first asset of a swap pair.</param>
    /// <param name="asset1">The second asset of a swap pair.</param>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    public Task<Message> CreatePool(
        Asset asset0,
        Asset asset1,
        CancellationToken cancellationToken = default
    )
    {
        return SendMessageViaWallet(new CreateVolatilePool
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Asset0 = asset0,
            Asset1 = asset1
        }, null, cancellationToken);
    }

    /// <summary>
    /// Sends message to the blockchain that will create a <see cref="DeDustVault"/> contract from a given input.
    /// </summary>
    /// <param name="asset">The one of the swap assets.</param>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    public Task<Message> CreateVault(Asset asset, CancellationToken cancellationToken = default)
    {
        return SendMessageViaWallet(new CreateVault
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Asset = asset
        }, null, cancellationToken);
    }

    /// <summary>
    /// Calculates an expected address of a <see cref="DeDustVault"/> contract from a given input.
    /// </summary>
    /// <param name="asset">The one of the swap assets.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the address of the Vault contract.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/factory#get_vault_address"/>
    public async Task<IAddress> GetVaultAddress(Asset asset, CancellationToken cancellationToken = default)
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(asset);

        VmStack stack = await RunGetMethod(
            "get_vault_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }

    /// <summary>
    /// Calculates an expected address of a <see cref="DeDustPool"/> contract from a given input.
    /// </summary>
    /// <param name="poolType">The type of the pool.</param>
    /// <param name="asset0">The first asset of a swap pair.</param>
    /// <param name="asset1">The second asset of a swap pair.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the address of the Pool contract.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/factory#get_vault_address"/>
    public async Task<IAddress> GetPoolAddress(
        PoolType poolType,
        Asset asset0,
        Asset asset1,
        CancellationToken cancellationToken = default
    )
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger((long)poolType);
        writer.StoreCellSlice(asset0);
        writer.StoreCellSlice(asset1);

        VmStack stack = await RunGetMethod(
            "get_pool_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }

    /// <summary>
    /// Calculates an expected address of <see cref="DeDustLiquidityDeposit"/> contract from a given input.
    /// </summary>
    /// <param name="ownerAddress">The address of a <see cref="IWallet">wallet</see> smart contract of depositor.</param>
    /// <param name="poolType">The type of the pool.</param>
    /// <param name="asset0">The first asset of a swap pair.</param>
    /// <param name="asset1">The second asset of a swap pair.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the address of the Liquidity Deposit contract.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/factory#get_liquidity_deposit_address"/>
    public async Task<IAddress> GetLiquidityDepositAddress(
        IAddress ownerAddress,
        PoolType poolType,
        Asset asset0,
        Asset asset1,
        CancellationToken cancellationToken = default
    )
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(ownerAddress));
        writer.StoreInteger((long)poolType);
        writer.StoreCellSlice(asset0);
        writer.StoreCellSlice(asset1);

        VmStack stack = await RunGetMethod(
            "get_liquidity_deposit_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }
}