using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton;
using NTon.Jetton.PTon;
using NTon.Jetton.PTon.TLB;
using NTon.Jetton.TLB;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Dex.StonFi;

public class StonFiLiquidityProvider(
    IWallet wallet,
    StonFiRouterV2 router,
    IAddress jettonRouterAddress,
    PTonWallet jetton0Wallet,
    IJettonWallet jettonUserWallet,
    IJettonWallet lpWallet,
    StonFiLpAccount lpAccount
)
{
    public IWallet Wallet { get; } = wallet;
    public StonFiRouterV2 Router { get; } = router;
    public PTonWallet Jetton0Wallet { get; } = jetton0Wallet;
    public IJettonWallet LpWallet { get; } = lpWallet;
    public StonFiLpAccount LpAccount { get; } = lpAccount;

    private readonly MsgAddressStd _walletAddress = new(wallet.Address);
    private readonly MsgAddressStd _jettonRouterAddress = new(jettonRouterAddress);
    public static async Task<StonFiLiquidityProvider> InitAsync(
        IWallet wallet,
        IAddress routerAddress,
        JettonMaster jettonMaster
    )
    {
        StonFiRouterV2 router = new(wallet.TonClient, routerAddress);
        PTonMaster pTonMaster = new(wallet);

        IAddress pTonWalletAddress = await pTonMaster.GetWalletAddress(routerAddress).ConfigureAwait(false);
        PTonWallet pTonWallet = new(wallet, pTonWalletAddress, pTonMaster);
        IAddress jettonRouterAddress = await jettonMaster.GetWalletAddress(routerAddress).ConfigureAwait(false);
        IJettonWallet jettonUserWallet = await jettonMaster.InitJettonWallet(wallet).ConfigureAwait(false);
        IAddress poolAddress = await router.GetPoolAddress(pTonWalletAddress, jettonRouterAddress).ConfigureAwait(false);

        StonFiPoolV2 pool = new(wallet.TonClient, poolAddress);
        IAddress lpWalletAddress = await pool.GetWalletAddress(wallet.Address).ConfigureAwait(false);
        IAddress lpAccountAddress = await pool.GetLpAccountAddress(wallet.Address).ConfigureAwait(false);

        JettonWallet lpWallet = new(wallet, lpWalletAddress, pool);
        StonFiLpAccount lpAccount = new(wallet, lpAccountAddress);
        StonFiLiquidityProvider provider = new(
            wallet,
            router,
            jettonRouterAddress,
            pTonWallet,
            jettonUserWallet,
            lpWallet,
            lpAccount
        );

        try
        {
            await provider.LpWallet.SyncData().ConfigureAwait(false);
        }
        catch { }

        return provider;
    }
    public Task<Message> DepositLiquidity(Grams tonAmount, Coins jettonAmount)
    {
        ulong queryId = QueryIdGenerator.GetUInt64();
        ulong txDeadline = (ulong)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 120;

        return Wallet.Transfer([
            Jetton0Wallet.CreateTonTransferRequest(new PTonTransfer
            {
                QueryId = queryId,
                TonAmount = tonAmount,
                RefundAddress = _walletAddress,
                ForwardPayload = new RouterV2ProvideLiquidity
                {
                    OtherTokenWallet = _jettonRouterAddress,
                    RefundAddress = _walletAddress,
                    ExcessesAddress = _walletAddress,
                    TxDeadline = txDeadline,
                    Body = new()
                    {
                        MinLpOut = 1,
                        ToUser = _walletAddress,
                        BothPositive = true
                    }
                }
            }),
            jettonUserWallet.CreateTransferRequest(new JettonTransfer
            {
                QueryId = queryId,
                Amount = jettonAmount,
                Destination = new MsgAddressStd(Router.Address),
                ResponseDestination = _walletAddress,
                ForwardAmount = Grams.FromCoins(0.235M),
                ForwardPayload = new RouterV2ProvideLiquidity
                {
                    OtherTokenWallet = new MsgAddressStd(Jetton0Wallet.Address),
                    RefundAddress = _walletAddress,
                    ExcessesAddress = _walletAddress,
                    TxDeadline = txDeadline,
                    Body = new()
                    {
                        MinLpOut = 1,
                        ToUser = _walletAddress,
                        BothPositive = true
                    }
                }
            }, Grams.FromCoins(0.3M))
        ]);
    }
    public Task<Message> WithdrawLiquidity(Coins amount)
    {
        return LpWallet.Burn(new JettonBurn
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Amount = amount
        }, Grams.FromCoins(0.8M));
    }
    /*public Task<Message> RefundLiquidity()
    {

    }*/
}