using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class BlockchainTest : BaseTonApiClientTest
{
    protected BlockchainApiInterface ApiInterface { get; }
    public BlockchainTest() => ApiInterface = Api.Blockchain;

    private static readonly TonNodeBlockId BlockId = new()
    {
        Workchain = Workchain.Masterchain,
        Shard = 1L << 63,
        SeqNo = 4234234
    };
    private static readonly string StringBlockId = BlockId.ToApiId(true);

    [Fact]
    public async Task ReducedBlocks()
    {
        HttpHandler.SetupResponse("ReducedBlocks");
        IReadOnlyList<ReducedBlock> blocks = await ApiInterface.ReducedBlocks(new()
        {
            From = 1,
            To = 2
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/blockchain/reduced/blocks?from=1&to=2");
        Assert.Single(blocks);
        AssertSchema.ReducedBlock(blocks[0]);
    }

    [Fact]
    public async Task Block()
    {
        HttpHandler.SetupResponse("BlockchainBlock");
        BlockchainBlock block = await ApiInterface.Block(BlockId, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/blocks/{StringBlockId}");
        AssertSchema.BlockchainBlock(block);
    }

    [Fact]
    public async Task MasterchainShards()
    {
        HttpHandler.SetupResponse("BlockchainBlockShards");
        IReadOnlyList<BlockShard> blocks = await ApiInterface.MasterchainShards(
            1,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/blockchain/masterchain/1/shards");
        Assert.Single(blocks);
        AssertSchema.BlockShard(blocks[0]);
    }

    [Fact]
    public async Task MasterchainBlocks()
    {
        HttpHandler.SetupResponse("BlockchainBlocks");
        IReadOnlyList<BlockchainBlock> blocks = await ApiInterface.MasterchainBlocks(
            1,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/blockchain/masterchain/1/blocks");
        Assert.Single(blocks);
        AssertSchema.BlockchainBlock(blocks[0]);
    }

    [Fact]
    public async Task MasterchainTransactions()
    {
        HttpHandler.SetupResponse("Transactions");
        IReadOnlyList<TonApiTransaction> transactions = await ApiInterface.MasterchainTransactions(
            1,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/masterchain/1/transactions");
        Assert.Single(transactions);
        AssertSchema.Transaction(transactions[0]);
    }

    [Fact]
    public async Task ConfigFromBlock()
    {
        HttpHandler.SetupResponse("BlockchainConfig");
        ConfigParams config = await ApiInterface.ConfigFromBlock(1, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/masterchain/1/config");
        Assert.NotEmpty(config.Config);
    }

    [Fact]
    public async Task RawConfigFromBlock()
    {
        HttpHandler.SetupResponse("RawBlockchainConfig");
        await using Stream stream = await ApiInterface.RawConfigFromBlock(1, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/blockchain/masterchain/1/config/raw");
        Assert.Equal(15, stream.Length);
    }

    [Fact]
    public async Task BlockTransactions()
    {
        HttpHandler.SetupResponse("Transactions");
        IReadOnlyList<TonApiTransaction> transactions = await ApiInterface.BlockTransactions(
            BlockId,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/blocks/{StringBlockId}/transactions");
        Assert.Single(transactions);
        AssertSchema.Transaction(transactions[0]);
    }

    [Fact]
    public async Task Transaction()
    {
        HttpHandler.SetupResponse("Transaction");
        TonApiTransaction transaction = await ApiInterface.Transaction(
            AssertSchema.EventId,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/transactions/{AssertSchema.EventId}");
        AssertSchema.Transaction(transaction);
    }

    [Fact]
    public async Task TransactionByMessageHash()
    {
        HttpHandler.SetupResponse("Transaction");
        TonApiTransaction transaction = await ApiInterface.TransactionByMessageHash(
            AssertSchema.EventId,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/messages/{AssertSchema.EventId}/transaction");
        AssertSchema.Transaction(transaction);
    }

    [Fact]
    public async Task Validators()
    {
        HttpHandler.SetupResponse("Validators");
        TonApiValidators validators = await ApiInterface.Validators(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/blockchain/validators");
        AssertSchema.Validators(validators);
    }

    [Fact]
    public async Task MasterchainHead()
    {
        HttpHandler.SetupResponse("BlockchainBlock");
        BlockchainBlock block = await ApiInterface.MasterchainHead(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/blockchain/masterchain-head");
        AssertSchema.BlockchainBlock(block);
    }

    [Fact]
    public async Task RawAccount()
    {
        HttpHandler.SetupResponse("BlockchainRawAccount");
        BlockchainRawAccount account = await ApiInterface.RawAccount(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/accounts/{AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.BlockchainRawAccount(account);
    }

    [Fact]
    public async Task AccountTransactions()
    {
        HttpHandler.SetupResponse("Transactions");
        IReadOnlyList<TonApiTransaction> transactions = await ApiInterface.AccountTransactions(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/accounts/{AssertSchema.Address.ToFriendlyString()}/transactions");
        Assert.Single(transactions);
        AssertSchema.Transaction(transactions[0]);

        await ApiInterface.AccountTransactions(new()
        {
            Address = AssertSchema.Address,
            AfterLt = 1,
            BeforeLt = 2,
            Limit = 3,
            SortOrder = SortOrder.Asc
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/blockchain/accounts/{AssertSchema.Address.ToFriendlyString()}/transactions?after_lt=1&before_lt=2&limit=3&sort_order=asc"
        );
    }

    [Fact]
    public async Task ExecGetMethod()
    {
        HttpHandler.SetupResponse("MethodExecutionResult");
        MethodExecutionResult result = await ApiInterface.ExecGetMethod(new()
        {
            Address = AssertSchema.Address,
            MethodName = "method"
        }, TestContext.Current.CancellationToken);
        AssertRequest(HttpMethod.Get, $"/v2/blockchain/accounts/{AssertSchema.Address.ToFriendlyString()}/methods/method");
        AssertSchema.MethodExecutionResult(result);

        await ApiInterface.ExecGetMethod(new()
        {
            Address = AssertSchema.Address,
            MethodName = "method",
            ArgsStack = new VmStackValueCollection([
                VmValueTinyInt.Zero,
                new VmValueCellSlice(new MsgAddressStd(AssertSchema.Address).ToCell())
            ])
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/blockchain/accounts/{AssertSchema.Address.ToFriendlyString()}/methods/method?" +
            "args=0x0&" +
            "args=B5EE9C72010101010024000043801B4D636CCC741C9A31990AE999B3B6A52DC6CFBB2648E0DE777B3D639A595E17F0"
        );
    }

    [Fact]
    public async Task SendMessage()
    {
        HttpHandler.SetupResponseData(string.Empty);
        await ApiInterface.SendMessage(new BatchBoc
        {
            BoC = Cell.Empty.ToBoC(),
            Batch = [Cell.Empty.ToBoC()],
            Meta = new Dictionary<string, object> { { "key", "value" } }
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/blockchain/message", "BatchBoc");
    }

    [Fact]
    public async Task Config()
    {
        HttpHandler.SetupResponse("BlockchainConfig");
        ConfigParams config = await ApiInterface.Config(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/config");
        Assert.NotEmpty(config.Config);
    }

    [Fact]
    public async Task RawConfig()
    {
        HttpHandler.SetupResponse("RawBlockchainConfig");
        await using Stream stream = await ApiInterface.RawConfig(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/blockchain/config/raw");
        Assert.Equal(15, stream.Length);
    }

    [Fact]
    public async Task AccountInspect()
    {
        HttpHandler.SetupResponse("BlockchainAccountInspect");
        BlockchainAccountInspect accountInspect = await ApiInterface.AccountInspect(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/blockchain/accounts/{AssertSchema.Address.ToFriendlyString()}/inspect");
        AssertSchema.BlockchainAccountInspect(accountInspect);
    }
}