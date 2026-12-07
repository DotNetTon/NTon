using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Dex.DeDust.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.Tests.TLBSchemas;

public class DepositLiquidityTest
{
    private static readonly Address JettonMasterAddress = new(Hash.FromHex("3333333333333333333333333333333333333333333333333333333333333333"));
    private static readonly DepositLiquidityParams DepositLiquidityParams = new()
    {
        QueryId = 123,
        PoolParams = new PoolParams
        {
            PoolType = PoolType.Volatile,
            Asset0 = Asset.Native,
            Asset1 = new JettonAsset(JettonMasterAddress)
        },
        Asset0TargetBalance = Coins.FromCoins(1),
        Asset1TargetBalance = Coins.FromCoins(2),
        MinLpAmount = new Coins(1),
        FulfillPayload = new Any(new Coins(123456789)),
        RejectPayload = new Any(new Coins(987654321)),
    };

    [Fact]
    public void NativeDepositLiquidity()
    {
        NativeDepositLiquidity nativeDepositLiquidity = new()
        {
            QueryId = DepositLiquidityParams.QueryId!.Value,
            Amount = new Grams(DepositLiquidityParams.Asset0TargetBalance.Value),
            PoolParams = DepositLiquidityParams.PoolParams,
            Asset0TargetBalance = DepositLiquidityParams.Asset0TargetBalance,
            Asset1TargetBalance = DepositLiquidityParams.Asset1TargetBalance,
            MinLpAmount = DepositLiquidityParams.MinLpAmount,
            FulfillPayload = DepositLiquidityParams.FulfillPayload,
            RejectPayload = DepositLiquidityParams.RejectPayload
        };

        Cell cell = nativeDepositLiquidity.ToCell();
        Hash hash = Hash.FromHex("CE02F05C37AD15902EE30063CF2D500CCAC3AFB49A61C95A217710D7F49C9C6A");

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(nativeDepositLiquidity, cell.Load<NativeDepositLiquidity>());
    }

    [Fact]
    public void JettonDepositLiquidity()
    {
        JettonDepositLiquidity jettonDepositLiquidity = new()
        {
            PoolParams = DepositLiquidityParams.PoolParams,
            Asset0TargetBalance = DepositLiquidityParams.Asset0TargetBalance,
            Asset1TargetBalance = DepositLiquidityParams.Asset1TargetBalance,
            MinLpAmount = DepositLiquidityParams.MinLpAmount,
            FulfillPayload = DepositLiquidityParams.FulfillPayload,
            RejectPayload = DepositLiquidityParams.RejectPayload
        };

        Cell cell = jettonDepositLiquidity.ToCell();
        Hash hash = Hash.FromHex("3D3271D7B15DFF4AB51F108AEB92E0E198DC75DAB836FF9AC85784AA9A12092C");

        Assert.Equal(hash, cell.GetHash());
        Assert.Equal(jettonDepositLiquidity, cell.Load<JettonDepositLiquidity>());
    }
}