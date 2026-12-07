using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.Jetton.PTon;
using NTon.Jetton.PTon.TLB;
using NTon.Jetton.TLB;
using NTon.Wallets;

namespace NTon.Dex.StonFi;

public class StonFiExchangeProvider(
    IWallet wallet,
    StonFiRouterV2 router,
    StonFiPoolV2 pool,
    PTonWallet jetton0Wallet,
    IAddress jettonRouterAddress,
    IJettonWallet userJettonWallet
) : IExchangeProvider
{
    public IWallet Wallet { get; } = wallet;
    public StonFiRouterV2 Router { get; } = router;
    public IDexPoolContract Pool { get; } = pool;
    public IJettonMaster Asset1JettonMaster { get; } = userJettonWallet.JettonMaster;
    public PTonWallet Jetton0Wallet { get; } = jetton0Wallet;
    public MsgAddressStd Jetton1WalletAddress { get; } = new(jettonRouterAddress);
    public IJettonWallet UserJetton1Wallet { get; } = userJettonWallet;
    public virtual Grams DefaultGas { get; set; } = Grams.FromCoins(0.3M);

    private readonly MsgAddressStd _walletAddress = new(wallet.Address);
    public static async Task<StonFiExchangeProvider> InitAsync(
        IWallet wallet,
        IAddress routerAddress,
        IJettonMaster jettonMaster
    )
    {
        StonFiRouterV2 router = new(wallet, routerAddress);
        PTonMaster pTonMaster = new(wallet);

        IAddress pTonWalletAddress = await pTonMaster.GetWalletAddress(routerAddress).ConfigureAwait(false);
        PTonWallet pTonWallet = new(wallet, pTonWalletAddress, pTonMaster);
        IAddress jettonRouterAddress = await jettonMaster.GetWalletAddress(routerAddress).ConfigureAwait(false);
        IJettonWallet jettonUserWallet = await jettonMaster.InitJettonWallet(wallet).ConfigureAwait(false);
        IAddress poolAddress = await router.GetPoolAddress(
            pTonWallet.Address,
            jettonRouterAddress
        ).ConfigureAwait(false);
        StonFiPoolV2 pool = new(wallet, poolAddress);

        if (pool.Status == AccountStatus.Active)
            await pool.GetPoolData().ConfigureAwait(false);

        return new(
            wallet,
            router,
            pool,
            pTonWallet,
            jettonRouterAddress,
            jettonUserWallet
        );
    }
    public Task<Message> SwapAsset0(DexSwapParams swapParams, CancellationToken cancellationToken = default)
    {
        return Jetton0Wallet.TonTransfer(new PTonTransfer
        {
            QueryId = swapParams.QueryId,
            TonAmount = swapParams.Amount.ToGrams(),
            RefundAddress = _walletAddress,
            ForwardPayload = new RouterV2Swap
            {
                OtherTokenWallet = Jetton1WalletAddress,
                RefundAddress = _walletAddress,
                ExcessesAddress = _walletAddress,
                TxDeadline = swapParams.GetTxDeadline(),
                Body = new()
                {
                    MinOut = swapParams.MinimumOut,
                    Receiver = _walletAddress
                }
            }
        }, DefaultGas, cancellationToken);
    }
    public Task<Message> SwapAsset1(DexSwapParams swapParams, CancellationToken cancellationToken = default)
    {
        return UserJetton1Wallet.Transfer(new JettonTransfer
        {
            QueryId = swapParams.QueryId,
            Amount = swapParams.Amount,
            Destination = new MsgAddressStd(Router.Address),
            ForwardAmount = DefaultGas - Grams.FromCoins(0.06M),
            ForwardPayload = new RouterV2Swap
            {
                OtherTokenWallet = new MsgAddressStd(Jetton0Wallet.Address),
                RefundAddress = _walletAddress,
                ExcessesAddress = _walletAddress,
                TxDeadline = swapParams.GetTxDeadline(),
                Body = new()
                {
                    MinOut = swapParams.MinimumOut,
                    Receiver = _walletAddress
                }
            }
        }, DefaultGas, cancellationToken);
    }
}