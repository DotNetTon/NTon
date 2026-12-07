using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton.Dex;
using NTon.Wallets;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.DeDust.Tests;

public class NativeVaultTest : WalletTransferAssert
{
    private readonly DeDustNativeVault _vault;
    private readonly JettonAsset _asset1 = new(Address.CreateRandom());
    private readonly Address _poolAddress = Address.CreateRandom();
    public NativeVaultTest()
    {
        SourceContract = _vault = new DeDustNativeVault(Wallet.Object);

        Assert.Equal(Grams.FromCoins(0.25M), SourceContract.DefaultGas);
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
                Asset1 = _asset1,
                PoolType = PoolType.Volatile
            },
            FulfillPayload = Any.Empty,
            RejectPayload = Any.Empty,
        };
        WalletTransfer walletTransfer = _vault.GetDepositLiquidityMessage(@params);

        Assert.Equal(new WalletTransfer(_vault.Address)
        {
            Amount = @params.Asset0TargetBalance + _vault.DefaultGas,
            Data = new NativeDepositLiquidity
            {
                QueryId = @params.QueryId.Value,
                Amount = @params.Asset0TargetBalance.ToGrams(),
                PoolParams = @params.PoolParams,
                Asset0TargetBalance = @params.Asset0TargetBalance,
                Asset1TargetBalance = @params.Asset1TargetBalance,
                MinLpAmount = @params.MinLpAmount,
                FulfillPayload = @params.FulfillPayload,
                RejectPayload = @params.RejectPayload
            }
        }, walletTransfer);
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
        NativeVaultSwap swap = AssertMessage<NativeVaultSwap>(message, swapParams.Amount + _vault.DefaultGas);

        Assert.Equal(swapParams.QueryId, swap.QueryId);
        Assert.Equal(new NativeVaultSwap
        {
            QueryId = swap.QueryId,
            Amount = swapParams.Amount.ToGrams(),
            Step = new()
            {
                PoolAddress = new MsgAddressStd(_poolAddress),
                Params = new() { Limit = swapParams.MinimumOut }
            },
            Params = new()
            {
                Deadline = swapParams.GetTxDeadline()
            }
        }, swap);
    }

    [Fact]
    public async Task GetAsset()
    {
        SetupRunSmcMethod(Asset.Native.AsValueCellSlice().EndStack());

        Asset asset = await _vault.GetAsset(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_asset");
        Client.VerifyNoOtherCalls();

        Assert.Equal(Asset.Native, asset);
    }
}