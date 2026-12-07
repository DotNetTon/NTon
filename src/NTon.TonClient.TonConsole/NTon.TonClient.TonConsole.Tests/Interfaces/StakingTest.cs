using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class StakingTest : BaseTonApiClientTest
{
    protected StakingApiInterface ApiInterface { get; }
    public StakingTest() => ApiInterface = Api.Staking;

    [Fact]
    public async Task AccountNominatorsPools()
    {
        HttpHandler.SetupResponse("AccountStaking");
        IReadOnlyList<AccountStakingInfo> pools = await ApiInterface.AccountNominatorsPools(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/staking/nominator/{AssertSchema.Address.ToFriendlyString()}/pools");
        Assert.Single(pools);
        AssertSchema.AccountStakingInfo(pools[0]);
    }

    [Fact]
    public async Task PoolInfo()
    {
        HttpHandler.SetupResponse("StakingPool");
        StakingPool pool = await ApiInterface.PoolInfo(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/staking/pool/{AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.PoolImplementation(pool.Implementation);
        AssertSchema.PoolInfo(pool.Pool);

        await ApiInterface.PoolInfo(new()
        {
            Address = AssertSchema.Address,
            AcceptLanguage = "ru-RU; q=0.5",
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/staking/pool/{AssertSchema.Address.ToFriendlyString()}",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }

    [Fact]
    public async Task PoolHistory()
    {
        HttpHandler.SetupResponse("StakingPoolHistory");
        IReadOnlyList<ApyHistory> history = await ApiInterface.PoolHistory(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/staking/pool/{AssertSchema.Address.ToFriendlyString()}/history");
        Assert.Equal(2, history.Count);
        AssertSchema.ApyHistory(history[0]);
        Assert.Null(history[1].Apy);
    }

    [Fact]
    public async Task Pools()
    {
        HttpHandler.SetupResponse("StakingPools");
        StakingPools pools = await ApiInterface.Pools(
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/staking/pools");
        Assert.Single(pools.Pools);
        Assert.Single(pools.Implementations);
        AssertSchema.PoolInfo(pools.Pools[0]);
        AssertSchema.PoolImplementation(pools.Implementations[PoolImplementationType.LiquidTF]);

        await ApiInterface.Pools(new()
        {
            AvailableFor = AssertSchema.Address,
            IncludeUnverified = true,
            AcceptLanguage = "ru-RU; q=0.5",
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/staking/pools?available_for={AssertSchema.Address.ToFriendlyString()}&include_unverified=true",
            headers: new()
            {
                { HttpExtensions.HeaderAcceptLanguage, "ru-RU; q=0.5" }
            }
        );
    }
}