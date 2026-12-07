using NTon.Base.TLB.Blocks;
using NTon.TLB.Cells;
using NTon.TonClient.TonConsole.V2;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class LiteServerTest : BaseTonApiClientTest
{
    protected LiteServerApiInterface ApiInterface { get; }
    public LiteServerTest() => ApiInterface = Api.LiteServer;
    private static readonly TonNodeBlockIdExt BlockId = new()
    {
        Workchain = Workchain.Masterchain,
        SeqNo = 30699640,
        Shard = 1L << 63,
        FileHash = AssertSchema.EventId,
        RootHash = AssertSchema.EventId
    };
    private static readonly string StringBlockId = BlockId.ToApiId(true);

    [Fact]
    public async Task MasterchainInfo()
    {
        HttpHandler.SetupResponse("MasterchainInfo");
        TonApiMasterchainInfo masterchainInfo = await ApiInterface.MasterchainInfo(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_masterchain_info");
        AssertSchema.MasterchainInfo(masterchainInfo);
    }

    [Fact]
    public async Task MasterchainInfoExt()
    {
        HttpHandler.SetupResponse("MasterchainInfoExt");
        TonApiMasterchainInfoExt masterchainInfoExt = await ApiInterface.MasterchainInfoExt(
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_masterchain_info_ext?mode=0");
        AssertSchema.MasterchainInfoExt(masterchainInfoExt);
    }

    [Fact]
    public async Task Time()
    {
        HttpHandler.SetupResponse("LiteServerTime");
        uint time = await ApiInterface.Time(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_time");
        Assert.Equal(1740375657U, time);
    }

    [Fact]
    public async Task Block()
    {
        HttpHandler.SetupResponse("BlockData");
        Block block = await ApiInterface.Block(BlockId, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_block/" + StringBlockId);
        Assert.Equal(NetworkType.Main, block.GlobalId);
    }

    [Fact]
    public async Task BlockState()
    {
        HttpHandler.SetupResponse("BlockchainBlockState");
        BlockchainBlockState blockState = await ApiInterface.BlockState(BlockId, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_state/" + StringBlockId);
        AssertSchema.BlockchainBlockState(blockState);
    }

    [Fact]
    public async Task BlockHeader()
    {
        HttpHandler.SetupResponse("BlockchainBlockHeader");
        TonApiBlockHeader blockHeader = await ApiInterface.BlockHeader(new()
        {
            BlockId = BlockId,
            Mode = BlockHeaderMode.Mode1
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/liteserver/get_block_header/{StringBlockId}?mode=2");
        AssertSchema.BlockchainBlockHeader(blockHeader);
    }

    [Fact]
    public async Task SendMessage()
    {
        HttpHandler.SetupResponse("LiteServerSentMessage");
        await ApiInterface.SendMessage(Cell.Empty.ToBoC(), TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, "/v2/liteserver/send_message", "LiteServerSendMessage");
    }

    [Fact]
    public async Task AccountState()
    {
        HttpHandler.SetupResponse("AccountState");
        RawAccountState accountState = await ApiInterface.AccountState(new()
        {
            Address = AssertSchema.Address
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/liteserver/get_account_state/{AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.RawAccountState(accountState);

        await ApiInterface.AccountState(new()
        {
            Address = AssertSchema.Address,
            TargetBlock = BlockId
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/liteserver/get_account_state/{AssertSchema.Address.ToFriendlyString()}?target_block={StringBlockId}"
        );
    }

    [Fact]
    public async Task ShardInfo()
    {
        HttpHandler.SetupResponse("ShardInfo");
        TonApiShardInfo shardInfo = await ApiInterface.ShardInfo(new()
        {
            BlockId = BlockId,
            Workchain = BlockId.Workchain,
            Shard = BlockId.Shard,
            Exact = true
        }, TestContext.Current.CancellationToken);

        AssertRequest(
            HttpMethod.Get,
            "/v2/liteserver/get_shard_info/" + StringBlockId +
            "?workchain=-1&shard=8000000000000000&exact=true"
        );
        AssertSchema.ShardInfo(shardInfo);
    }

    [Fact]
    public async Task ShardsInfo()
    {
        HttpHandler.SetupResponse("ShardsInfo");
        TonApiShardsInfo shardsInfo = await ApiInterface.ShardsInfo(BlockId, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_all_shards_info/" + StringBlockId);
        AssertSchema.ShardsInfo(shardsInfo);
    }

    [Fact]
    public async Task AccountTransactions()
    {
        HttpHandler.SetupResponse("LiteServerTransactions");
        TonApiAccountTransactions transactions = await ApiInterface.AccountTransactions(new()
        {
            Address = AssertSchema.Address,
            Count = 1,
            Lt = 2,
            Hash = AssertSchema.EventId
        }, TestContext.Current.CancellationToken);

        AssertRequest(
            HttpMethod.Get,
            "/v2/liteserver/get_transactions/" + AssertSchema.Address.ToFriendlyString() +
            "?count=1&lt=2&hash=E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E"
        );
        AssertSchema.AccountTransactions(transactions);
    }

    [Fact]
    public async Task ListBlockTransactions()
    {
        HttpHandler.SetupResponse("ListBlockTransactions");
        TonApiBlockTransaction transactions = await ApiInterface.ListBlockTransactions(new()
        {
            BlockId = BlockId,
            Mode = ListBlockTransactionsMode.Account,
            Count = 2
        }, TestContext.Current.CancellationToken);

        AssertRequest(
            HttpMethod.Get,
            $"/v2/liteserver/list_block_transactions/{StringBlockId}?mode=1&count=2"
        );
        AssertSchema.ListBlockTransactions(transactions);
    }

    [Fact]
    public async Task BlockProof()
    {
        HttpHandler.SetupResponse("LiteServerBlockProof");
        TonApiBlockProof blockProof = await ApiInterface.BlockProof(new()
        {
            KnownBlock = BlockId,
            Mode = BlockProofMode.None
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/liteserver/get_block_proof?known_block={StringBlockId}&mode=0");
        AssertSchema.BlockProof(blockProof);

        await ApiInterface.BlockProof(new()
        {
            KnownBlock = BlockId,
            TargetBlock = BlockId,
            Mode = BlockProofMode.TargetBlock
        }, TestContext.Current.CancellationToken);
        AssertRequest(
            HttpMethod.Get,
            $"/v2/liteserver/get_block_proof?known_block={StringBlockId}&mode=1&target_block={StringBlockId}"
        );
    }

    [Fact]
    public async Task ConfigAll()
    {
        HttpHandler.SetupResponse("LiteServerConfigAll");
        TonApiConfigAll configAll = await ApiInterface.ConfigAll(new()
        {
            BlockId = BlockId,
            Mode = ConfigInfoMode.None
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get,$"/v2/liteserver/get_config_all/{StringBlockId}?mode=0");
        AssertSchema.ConfigAll(configAll);
    }

    [Fact]
    public async Task ShardBlockProof()
    {
        HttpHandler.SetupResponse("ShardBlockProof");
        TonApiShardBlockProof blockProof = await ApiInterface.ShardBlockProof(
            BlockId,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_shard_block_proof/" + StringBlockId);
        AssertSchema.ShardBlockProof(blockProof);
    }

    [Fact]
    public async Task OutMsgQueueSizes()
    {
        HttpHandler.SetupResponse("OutMsgQueueSizes");
        TonApiOutMsgQueueSizes sizes = await ApiInterface.OutMsgQueueSizes(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/liteserver/get_out_msg_queue_sizes");
        AssertSchema.OutMsgQueueSizes(sizes);
    }
}