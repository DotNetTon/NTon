using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.StonFi.TLB;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.Jetton.PTon.TLB;
using NTon.Jetton.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.StonFi.Tests;

public class ExchangeProviderTest : WalletTransferAssert
{
    private readonly StonFiExchangeProvider _provider;
    public ExchangeProviderTest()
    {
        _provider = new(
            Wallet.Object,
            new(Client.Object, Address.CreateRandom()),
            new(Client.Object, Address.CreateRandom()),
            new(Wallet.Object, Address.CreateRandom(), new(Wallet.Object, Address.CreateRandom())),
            Address.CreateRandom(),
            new JettonWallet(Wallet.Object, Address.CreateRandom(), new(Wallet.Object, Address.CreateRandom()))
        );
    }

    [Fact]
    public async Task SwapAsset0()
    {
        SourceContract = _provider.Jetton0Wallet;

        DexSwapParams swapParams = new()
        {
            Amount = Grams.One,
            MinimumOut = Coins.One,
            QueryId = 123
        };
        Message message = await _provider.SwapAsset0(swapParams, TestContext.Current.CancellationToken);
        PTonTransfer transfer = AssertMessage<PTonTransfer>(
            message,
            swapParams.Amount.ToGrams() + _provider.DefaultGas
        );
        MsgAddressStd walletAddress = new(Wallet.Object.Address);

        Assert.Equal(swapParams.QueryId, transfer.QueryId);
        Assert.Equal(new PTonTransfer
        {
            QueryId = transfer.QueryId,
            TonAmount = swapParams.Amount.ToGrams(),
            RefundAddress = walletAddress,
            ForwardPayload = new RouterV2Swap
            {
                OtherTokenWallet = _provider.Jetton1WalletAddress,
                RefundAddress = walletAddress,
                ExcessesAddress = walletAddress,
                TxDeadline = swapParams.GetTxDeadline(),
                Body = new()
                {
                    MinOut = swapParams.MinimumOut,
                    Receiver = walletAddress
                }
            }
        }, transfer);
    }

    [Fact]
    public async Task SwapAsset1()
    {
        SourceContract = _provider.UserJetton1Wallet;

        DexSwapParams swapParams = new()
        {
            Amount = Grams.One,
            MinimumOut = Coins.One,
            QueryId = 123
        };
        Message message = await _provider.SwapAsset1(swapParams, TestContext.Current.CancellationToken);
        JettonTransfer transfer = AssertMessage<JettonTransfer>(
            message,
            _provider.DefaultGas
        );
        MsgAddressStd walletAddress = new(Wallet.Object.Address);

        Assert.Equal(swapParams.QueryId, transfer.QueryId);
        Assert.Equal(new JettonTransfer
        {
            QueryId = transfer.QueryId,
            Amount = swapParams.Amount,
            Destination = new MsgAddressStd(_provider.Router.Address),
            ForwardAmount = _provider.DefaultGas - Grams.FromCoins(0.06M),
            ForwardPayload = new RouterV2Swap
            {
                OtherTokenWallet = new MsgAddressStd(_provider.Jetton0Wallet.Address),
                RefundAddress = walletAddress,
                ExcessesAddress = walletAddress,
                TxDeadline = swapParams.GetTxDeadline(),
                Body = new()
                {
                    MinOut = swapParams.MinimumOut,
                    Receiver = walletAddress
                }
            }
        }, transfer);
    }
}