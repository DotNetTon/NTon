using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void AccountStakingInfo(AccountStakingInfo schema)
    {
        Assert.Equal(Address, schema.Pool);
        Assert.Equal(new Coins(10050000000000), schema.Amount);
        Assert.Equal(new Coins(500000000000), schema.PendingDeposit);
        Assert.Equal(new Coins(500000000000), schema.PendingWithdraw);
        Assert.Equal(new Coins(500000000000), schema.ReadyWithdraw);
    }
    public static void PoolImplementation(PoolImplementation schema)
    {
        Assert.Equal("TON Whales", schema.Name);
        Assert.Equal("Oldest pool with minimal staking amount 50 TON", schema.Description);
        Assert.Equal("https://tonvalidators.org/", schema.Url);
        Assert.Single(schema.Socials);
        Assert.Equal("https://t.me/tonwhales", schema.Socials[0]);
    }
    public static void PoolInfo(PoolInfo schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal("Tonkeeper pool", schema.Name);
        Assert.Equal(new Coins(9007199254740991), schema.TotalAmount);
        Assert.Equal(PoolImplementationType.Whales, schema.Implementation);
        Assert.Equal(5.31M, schema.APY);
        Assert.Equal(new Coins(5000000000), schema.MinStake);
        Assert.Equal(1678223064U, schema.CycleStart);
        Assert.Equal(1678223064U, schema.CycleEnd);
        Assert.True(schema.Verified);
        Assert.Equal(10, schema.CurrentNominators);
        Assert.Equal(100, schema.MaxNominators);
        Assert.Equal(JettonAddress, schema.LiquidJettonMaster);
        Assert.Equal(new Coins(5000000000), schema.NominatorsStake);
        Assert.Equal(new Coins(5000000000), schema.ValidatorStake);
        Assert.Equal(1678223064U, schema.CycleLength);
    }
    public static void ApyHistory(ApyHistory schema)
    {
        Assert.Equal(5.31M, schema.Apy);
        Assert.Equal(1678223064U, schema.Time);
    }
}