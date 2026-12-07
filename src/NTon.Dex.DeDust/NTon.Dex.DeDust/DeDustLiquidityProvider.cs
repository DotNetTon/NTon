using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

public class DeDustLiquidityProvider(
    DeDustFactory factory,
    DeDustVault vault0,
    DeDustVault vault1,
    DeDustPool pool,
    IAddress liquidityDepositAddress,
    IJettonWallet liquidityWallet
)
{
    public ITonClient Client { get; init; } = factory.TonClient;
    public DeDustFactory Factory { get; init; } = factory;
    public IWallet Wallet { get; } = vault0.Wallet;
    public DeDustVault Vault0 { get; } = vault0;
    public DeDustVault Vault1 { get; } = vault1;
    public DeDustPool Pool { get; } = pool;
    public DeDustLiquidityDeposit LiquidityDeposit { get; } = new(vault0.Wallet, liquidityDepositAddress);
    public IJettonWallet LiquidityWallet { get; } = liquidityWallet;
    public static async Task<DeDustLiquidityProvider> InitAsync(
        IWallet wallet,
        Asset asset0,
        Asset asset1,
        PoolType poolType
    )
    {
        DeDustFactory factory = new(wallet.TonClient);
        IAddress vault0Address = await factory.GetVaultAddress(asset0).ConfigureAwait(false);
        IAddress vault1Address = await factory.GetVaultAddress(asset1).ConfigureAwait(false);
        IAddress poolAddress = await factory.GetPoolAddress(poolType, asset0, asset1).ConfigureAwait(false);
        IAddress liquidityDepositAddress = await factory.GetLiquidityDepositAddress(
            wallet.Address,
            poolType,
            asset0,
            asset1
        ).ConfigureAwait(false);
        DeDustVault vault0 = await DeDustVault.InitAsync(wallet, vault0Address, asset0).ConfigureAwait(false);
        DeDustVault vault1 = await DeDustVault.InitAsync(wallet, vault1Address, asset1).ConfigureAwait(false);
        DeDustPool pool = new(wallet.TonClient, poolAddress);
        IJettonWallet liquidityWallet = await pool.InitJettonWallet(wallet).ConfigureAwait(false);

        return new(factory, vault0, vault1, pool, liquidityDepositAddress, liquidityWallet);
    }
    public Task<Message> DepositLiquidity(
        DepositLiquidityParams depositLiquidity,
        CancellationToken cancellationToken = default
    )
    {
        return Wallet.Transfer(
        [
            Vault0.GetDepositLiquidityMessage(depositLiquidity),
            Vault1.GetDepositLiquidityMessage(depositLiquidity)
        ], cancellationToken);
    }
    public Task<Message> CancelPendingDeposits(CancellationToken cancellationToken = default)
        => LiquidityDeposit.CancelPendingDeposits(cancellationToken);
}