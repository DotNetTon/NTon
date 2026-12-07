using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Dex.DeDust.TLB;
using NTon.Dex.DeDust.Utils;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

/// <summary>
/// A DeDust's pool smart contract that handles curve mathematics and tracks its reserves.
/// </summary>
/// <seealso href="https://docs.dedust.io/docs/concepts#pool"/>
public class DeDustPool : JettonMaster, IDexPoolContract
{
    /// <summary>
    /// The type of the pool.
    /// </summary>
    public PoolType PoolType { get; private set; }

    /// <summary>
    /// The first asset of a pool.
    /// </summary>
    public Asset Asset0 { get; private set; } = null!;

    /// <summary>
    /// The second asset of a pool.
    /// </summary>
    public Asset Asset1 { get; private set; } = null!;

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public DeDustPool(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public DeDustPool(IWallet wallet, IAddress address) : base(wallet, address) { }

    /// <summary>
    /// Returns assets of which the pool consists.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the assets of which the pool consists.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/pool#get_assets"/>
    public async Task<PoolParams> GetAssets(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_assets", cancellationToken: cancellationToken).ConfigureAwait(false);
        PoolParams poolParams = stack.LoadVmStackSchema<PoolParams>();

        Asset0 = poolParams.Asset0;
        Asset1 = poolParams.Asset1;

        return poolParams;
    }

    /// <summary>
    /// Returns reserves of the assets in the pool.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the reserves of the assets in the pool.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/pool#get_reserves"/>
    public async Task<PoolReserves> GetReserves(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_reserves", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadVmStackSchema<PoolReserves>();
    }

    /// <summary>
    /// Returns whether the pool is based on stable-swap or not.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the pool is based on stable-swap or not.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/pool#is_stable"/>
    public async Task<bool> IsStable(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("is_stable", cancellationToken: cancellationToken).ConfigureAwait(false);
        bool isStable = stack.LoadBool();

        PoolType = isStable ? PoolType.Stable : PoolType.Volatile;

        return isStable;
    }

    /// <summary>
    /// Returns the trading fee details of the pool.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the trading fee details of the pool.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/pool#get_trade_fee"/>
    public async Task<PoolTradeFees> GetTradeFee(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod("get_trade_fee", cancellationToken: cancellationToken).ConfigureAwait(false);

        return stack.LoadVmStackSchema<PoolTradeFees>();
    }

    /// <summary>
    /// Estimates the expected output from a given input.
    /// </summary>
    /// <param name="assetIn">The input asset of a swap.</param>
    /// <param name="amountIn">The amount of the input asset.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the expected output from a given input.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <seealso href="https://docs.dedust.io/reference/pool#estimate_swap_out"/>
    public async Task<PoolEstimateSwapOut> GetEstimateSwapOut(
        Asset assetIn,
        Coins amountIn,
        CancellationToken cancellationToken = default
    )
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(assetIn);
        writer.StoreCoins(amountIn);

        VmStack stack = await RunGetMethod(
            "estimate_swap_out",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<PoolEstimateSwapOut>();
    }
    public ITradesStream GetTradesStream() => new TradesPoolStream(GetAccountStream(), Asset0, Asset1);
    async Task<(Coins, Coins)> IDexPoolContract.GetReserves(CancellationToken cancellationToken)
    {
        PoolReserves reserves = await GetReserves(cancellationToken).ConfigureAwait(false);

        return (reserves.ReserveOfAsset0, reserves.ReserveOfAsset1);
    }
}