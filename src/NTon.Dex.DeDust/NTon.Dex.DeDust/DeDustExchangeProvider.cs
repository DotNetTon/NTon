using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.Dex.DeDust;

public class DeDustExchangeProvider(
    DeDustFactory factory,
    IJettonMaster asset1JettonMaster,
    DeDustVault vault0,
    DeDustVault vault1,
    DeDustPool pool
) : IExchangeProvider
{
    public ITonClient TonClient { get; init; } = factory.TonClient;
    public IWallet Wallet { get; } = vault0.Wallet;
    public DeDustFactory Factory { get; init; } = factory;
    public IJettonMaster Asset1JettonMaster { get; init; } = asset1JettonMaster;
    public DeDustVault Vault0 { get; init; } = vault0;
    public DeDustVault Vault1 { get; init; } = vault1;
    public IDexPoolContract Pool { get; init; } = pool;
    public static async Task<DeDustExchangeProvider> InitAsync(
        IWallet wallet,
        IJettonMaster asset1JettonMaster,
        PoolType poolType,
        CancellationToken cancellationToken = default
    )
    {
        Asset asset0 = Asset.Native;
        Asset asset1 = new JettonAsset(asset1JettonMaster.Address);
        DeDustFactory factory = new(wallet);
        IAddress vault0Address = await factory.GetVaultAddress(asset0, cancellationToken).ConfigureAwait(false);
        IAddress vault1Address = await factory.GetVaultAddress(asset1, cancellationToken).ConfigureAwait(false);
        IAddress poolAddress = await factory.GetPoolAddress(poolType, asset0, asset1, cancellationToken).ConfigureAwait(false);
        DeDustVault vault0 = await DeDustVault.InitAsync(wallet, vault0Address, asset0, cancellationToken).ConfigureAwait(false);
        DeDustVault vault1 = await DeDustVault.InitAsync(wallet, vault1Address, asset1, cancellationToken).ConfigureAwait(false);
        DeDustPool pool = new(wallet, poolAddress);

        if (pool.Status == AccountStatus.Active)
            await pool.GetAssets(cancellationToken).ConfigureAwait(false);

        return new(factory, asset1JettonMaster, vault0, vault1, pool);
    }
    public Task<Message> SwapAsset0(DexSwapParams swapParams, CancellationToken cancellationToken = default)
        => Vault0.Swap(Pool.Address, swapParams, cancellationToken: cancellationToken);
    public Task<Message> SwapAsset1(DexSwapParams swapParams, CancellationToken cancellationToken = default)
        => Vault1.Swap(Pool.Address, swapParams, cancellationToken: cancellationToken);
}