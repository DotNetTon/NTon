using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton;
using NTon.Jetton.Dex;
using NTon.Jetton.TLB;
using NTon.Wallets;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.DeDust.Tests;

public class JettonVaultTest : WalletTransferAssert
{
    private readonly DeDustJettonVault _vault;
    private readonly JettonMaster _jettonMaster;
    private readonly JettonWallet _jettonWallet;
    private readonly Address _jettonWalletAddress = Address.CreateRandom();
    private readonly Address _poolAddress = Address.CreateRandom();
    public JettonVaultTest()
    {
        _jettonMaster = new(Wallet.Object, Address.CreateRandom());
        _jettonWallet = new(Wallet.Object, _jettonWalletAddress, _jettonMaster);
        SourceContract = _vault = new DeDustJettonVault(_jettonWallet, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.25M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task Swap()
    {
        DexSwapParams swapParams = new()
        {
            Amount = Grams.One,
            MinimumOut = Coins.One,
            QueryId = 123
        };
        Message message = await _vault.Swap(
            _poolAddress,
            swapParams,
            cancellationToken: TestContext.Current.CancellationToken
        );
        JettonTransfer transfer = AssertMessage<JettonTransfer>(
            message,
            destinationAddress: _jettonWalletAddress
        );

        Assert.Equal(swapParams.QueryId, transfer.QueryId);
        Assert.Equal(new JettonTransfer
        {
            QueryId = transfer.QueryId,
            Amount = swapParams.Amount,
            Destination = new MsgAddressStd(_vault.Address),
            ResponseDestination = new MsgAddressStd(Wallet.Object.Address),
            ForwardAmount = Grams.FromCoins(0.15M),
            ForwardPayload = new JettonVaultSwap
            {
                Step = new()
                {
                    PoolAddress = new MsgAddressStd(_poolAddress),
                    Params = new() { Limit = swapParams.MinimumOut }
                },
                Params = new()
                {
                    Deadline = swapParams.GetTxDeadline()
                }
            }
        }, transfer);
    }

    [Fact]
    public void GetDepositLiquidityMessage()
    {
        DepositLiquidityParams @params = new()
        {
            QueryId = 1000,
            Asset0TargetBalance = new Coins(1),
            Asset1TargetBalance = new Coins(2),
            MinLpAmount = new Coins(3),
            PoolParams = new()
            {
                Asset0 = _vault.Asset,
                Asset1 = Asset.Native,
                PoolType = PoolType.Volatile
            },
            FulfillPayload = Any.Empty,
            RejectPayload = Any.Empty,
        };
        WalletTransfer walletTransfer = _vault.GetDepositLiquidityMessage(@params);

        Assert.Equal(new WalletTransfer(_jettonWalletAddress)
        {
            Amount = Grams.FromCoins(0.5M),
            Data = new JettonTransfer
            {
                QueryId = @params.QueryId.Value,
                Amount = @params.Asset1TargetBalance,
                Destination = new MsgAddressStd(_vault.Address),
                ResponseDestination = new MsgAddressStd(Wallet.Object.Address),
                ForwardAmount = Grams.FromCoins(0.4M),
                ForwardPayload = new JettonDepositLiquidity
                {
                    PoolParams = @params.PoolParams,
                    Asset0TargetBalance = @params.Asset0TargetBalance,
                    Asset1TargetBalance = @params.Asset1TargetBalance,
                    MinLpAmount = @params.MinLpAmount,
                    FulfillPayload = @params.FulfillPayload,
                    RejectPayload = @params.RejectPayload
                }
            }
        }, walletTransfer);
    }

    [Fact]
    public async Task GetAsset()
    {
        SetupRunSmcMethod(_vault.Asset.AsValueCellSlice().EndStack());

        Asset asset = await _vault.GetAsset(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_asset");
        Client.VerifyNoOtherCalls();

        Assert.Equal(_vault.Asset, asset);
    }
}