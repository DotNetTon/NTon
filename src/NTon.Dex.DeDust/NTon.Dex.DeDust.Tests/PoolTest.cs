using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Stack;
using NTon.Dex.DeDust.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.DeDust.Tests;

public class PoolTest : WalletTransferAssert
{
    private readonly DeDustPool _pool;
    private readonly NativeAsset _asset0 = Asset.Native;
    private readonly JettonAsset _asset1 = new(Address.CreateRandom());
    public PoolTest()
    {
        SourceContract = _pool = new(Wallet.Object, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.2M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task GetAssets()
    {
        PoolParams result = new()
        {
            Asset0 = _asset0,
            Asset1 = _asset1
        };
        SetupRunSmcMethod(result);

        PoolParams assets = await _pool.GetAssets(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_assets");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, assets);
    }

    [Fact]
    public async Task GetReserves()
    {
        PoolReserves result = new()
        {
            ReserveOfAsset0 = new Coins(1),
            ReserveOfAsset1 = new Coins(2)
        };
        SetupRunSmcMethod(result);

        PoolReserves reserves = await _pool.GetReserves(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_reserves");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, reserves);
    }

    [Fact]
    public async Task IsStable()
    {
        SetupRunSmcMethod(new VmStack(VmValueTinyInt.Zero));

        bool isStable = await _pool.IsStable(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("is_stable");
        Client.VerifyNoOtherCalls();

        Assert.False(isStable);
    }

    [Fact]
    public async Task GetTradeFee()
    {
        PoolTradeFees result = new()
        {
            Numerator = 1,
            Denominator = 2
        };
        SetupRunSmcMethod(result);

        PoolTradeFees tradeFees = await _pool.GetTradeFee(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_trade_fee");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, tradeFees);
    }

    [Fact]
    public async Task GetEstimateSwapOut()
    {
        Coins amountIn = new(1);
        PoolEstimateSwapOut result = new()
        {
            AssetOut = _asset1,
            AmountOut = new Coins(2),
            TradeFee = new Coins(3)
        };
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(_asset0);
        writer.StoreCoins(amountIn);
        VmStack @params = writer.EndStack();

        SetupRunSmcMethod(result);

        PoolEstimateSwapOut estimateSwapOut = await _pool.GetEstimateSwapOut(
            _asset0,
            amountIn,
            TestContext.Current.CancellationToken
        );

        VerifyRunSmcMethod("estimate_swap_out", @params);
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, estimateSwapOut);
    }
}