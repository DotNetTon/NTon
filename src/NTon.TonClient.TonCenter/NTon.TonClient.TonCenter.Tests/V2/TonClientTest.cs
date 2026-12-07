using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.TonNode.TL;
using NTon.TWM;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class TonClientTest : BaseTonCenterClientV2Test
{
    public ITonClient TonClient { get; }
    public TonClientTest() => TonClient = Api;

    [Fact]
    public async Task GetMasterchainInfo()
    {
        HttpHandler.SetupResponse("MasterchainInfo");

        IBlockIdExt schema = await TonClient.GetLatestMasterchainInfo(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/api/v2/getMasterchainInfo");
        AssertSchema.BlockRaw(schema);
    }

    [Fact]
    public Task GetMasterchainInfoBySeqNo()
    {
        return Assert.ThrowsAsync<NotImplementedException>(
            () => TonClient.GetMasterchainInfo(1, TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task GetAccountState()
    {
        HttpHandler.SetupResponse("ShardAccountCell");

        ShardAccount shardAccount = await TonClient.GetShardAccount(Address.Zero, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/api/v2/getShardAccountCell?address={Address.Zero.ToFriendlyString()}");
        Assert.Equal(AccountNone.Instance, shardAccount.Account);
        Assert.Equal(Hash.Zero, shardAccount.LastTransactionHash);
        Assert.Equal(0UL, shardAccount.LastTransactionLt);
    }

    [Fact]
    public async Task SendMessage()
    {
        HttpHandler.SetupResponse("SendBoCResponse");

        Message message = new()
        {
            Info = new ExtInMsgInfo
            {
                Destination = new MsgAddressStd(Address.Zero)
            }
        };
        Assert.Equal(message, await TonClient.SendMessage(message, TestContext.Current.CancellationToken));

        AssertRequest(HttpMethod.Post, "/api/v2/sendBoc", "SendMessageRequest");
    }

    [Fact]
    public async Task RunGetMethod()
    {
        HttpHandler.SetupResponse("RunGetMethodResponse");

        VmStack stack = await TonClient.RunSmcMethod(
            AssertSchema.Address,
            "method",
            null,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Post, "/api/v2/runGetMethod", "RunGetMethodEmpty");
        RunGetMethodsTest.AssertStack(stack);
    }

    [Fact]
    public async Task RunGetMethodWithArgs()
    {
        HttpHandler.SetupResponse("RunGetMethodResponse");

        VmStack stack = await TonClient.RunSmcMethod(
            AssertSchema.Address,
            "method",
            RunGetMethodsTest.GetArgs(),
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Post, "/api/v2/runGetMethod", "RunGetMethodWithArgs");
        RunGetMethodsTest.AssertStack(stack);
    }

    [Fact]
    public async Task RunGetMethodExecutionError()
    {
        HttpHandler.SetupResponse("RunGetMethodExecutionError");

        TWMException ex = await Assert.ThrowsAsync<TWMException>(() => TonClient.RunSmcMethod(
            AssertSchema.Address,
            "method",
            RunGetMethodsTest.GetArgs(),
            TestContext.Current.CancellationToken
        ));
        Assert.Equal("The method 'method' execution failed with code 2.", ex.Message);
        Assert.Equal(ExitCode.StackUnderflow, ex.ExitCode);
    }

    [Fact]
    public async Task GetConfigParam()
    {
        HttpHandler.SetupResponse("GetConfigParam");

        ElectorAddress electorAddress = await TonClient.GetConfigParam<ElectorAddress>(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/api/v2/getConfigParam?config_id=1");
        Assert.Equal(GetConfigMethodsTest.ElectorAddressString, electorAddress.ToFriendlyString());
    }

    [Fact]
    public async Task GetNonExistConfigParam()
    {
        HttpHandler.SetupResponse("GetConfigParamEmpty");

        TonCenterException ex = await Assert.ThrowsAsync<TonCenterException>(
            () => TonClient.GetConfigParam<DNSRootAddress>(TestContext.Current.CancellationToken)
        );
        Assert.Equal(
            $"The config parameter with ID '{DNSRootAddress.Key}' does not exist in the blockchain config.",
            ex.Message
        );
    }

    [Fact]
    public async Task GetConfigAll()
    {
        HttpHandler.SetupResponse("GetConfigAll");

        IBlockchainConfig config = await TonClient.GetConfigAll(TestContext.Current.CancellationToken);
        ElectorAddress electorAddress = config.GetParam<ElectorAddress>();

        AssertRequest(HttpMethod.Get, "/api/v2/getConfigAll");
        Assert.Equal(GetConfigMethodsTest.ElectorAddressString, electorAddress.ToFriendlyString());
    }

    [Fact]
    public void GetAccountStream()
    {
        Assert.Throws<NotSupportedException>(() => TonClient.GetAccountStream(Address.Zero));
    }

    [Fact]
    public void GetMempoolStream()
    {
        Assert.Throws<NotSupportedException>(TonClient.GetMempoolStream);
    }
}