using NTon.Adnl.Config;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Messages;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.Tests.Queries;

public partial class QueriesTest : IAsyncLifetime
{
    private static readonly NetworkConfig Config = NetworkConfig.Get(NetworkType.Main);
    private static readonly TonNodeBlockIdExt TestBlock = new()
    {
        Workchain = Workchain.Basechain,
        SeqNo = 44022264,
        Shard = 0x6000000000000000,
        RootHash = Hash.FromHex("794da68724a8c969f14036ca96fb7a25d54e2d6117164c37ab80d6f2fb6def1b"),
        FileHash = Hash.FromHex("8219f668d00e61061ed9928240b8520d79f484417f4e19753dc3ba19df694540")
    };
    private readonly Address _testAddress = Address.FromString("EQBfBWT7X2BHg9tXAxzhz2aKiNTU1tpt5NsiK0uSDW_YAJ67");
    private readonly TransactionIdent _testIdent = new()
    {
        Hash = Hash.FromHex("264301215897d9fa8ccff84549b5884ef77156c651ab162b251784a434043af1"),
        Lt = 47084698000001
    };
    private static LiteClient _client = null!;
    public async ValueTask InitializeAsync()
    {
        if (_client == null)
        {
            if (!await Config.TryLoadFromFileAsync().ConfigureAwait(false))
                await Config.LoadFromUrlAsync().ConfigureAwait(false);

            _client = new LiteClient(Config.LiteServers[2]);
            await _client.ConnectAsync().ConfigureAwait(false);
        }
    }

    [Fact]
    public async Task GetMasterchainInfo()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertZeroState(info);
    }

    [Fact]
    public async Task GetMasterchainInfoExt()
    {
        MasterchainInfoExtMode mode = MasterchainInfoExtMode.None;
        MasterchainInfoExt info = await _client.GetMasterchainInfoExt(
            new() { Mode = mode },
            cancellationToken: TestContext.Current.CancellationToken
        );

        AssertZeroState(info);
        Assert.Equal(mode, info.Mode);
        Assert.NotEqual(0, info.Version);
        Assert.NotEqual(0, info.Capabilities);
        Assert.NotEqual(0, info.LastUtime);
        Assert.NotEqual(0, info.Now);
    }

    [Fact]
    public async Task GetTime()
    {
        uint time = await _client.GetTime(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEqual(0U, time);
    }

    [Fact]
    public async Task GetVersion()
    {
        LiteServerVersion version = await _client.GetVersion(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(0U, version.Mode);
        Assert.NotEqual(0, version.Version);
        Assert.NotEqual(0, version.Capabilities);
        Assert.NotEqual(0, version.Now);
    }

    [Fact]
    public async Task GetBlock()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        Block block = await _client.GetBlock(
            new() { Id = info.Last },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.NotNull(block);

        await Assert.ThrowsAsync<LiteClientException>(() => _client.GetBlock(new()
        {
            Id = new() { Workchain = Workchain.Masterchain, Shard = 0, SeqNo = 0, FileHash = Hash.Zero, RootHash = Hash.Zero }
        }, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetState()
    {
        TonNodeBlockIdExt zeroState = Config.ValidatorConfig.ZeroState;
        BlockState state = await _client.GetState(
            new() { Id = zeroState },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(zeroState, state.Id);
        Assert.NotNull(state.Data);
        Assert.Equal(zeroState.RootHash, state.RootHash);
        Assert.Equal(zeroState.FileHash, state.FileHash);

        await Assert.ThrowsAsync<LiteClientException>(() => _client.GetState(new()
        {
            Id = new() { Workchain = Workchain.Masterchain, Shard = 0, SeqNo = 0, FileHash = Hash.Zero, RootHash = Hash.Zero }
        }, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetBlockHeader()
    {
        BlockHeaderMode mode = BlockHeaderMode.None;
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        BlockHeader header = await _client.GetBlockHeader(
            new() { Id = info.Last, Mode = mode },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, header.Id);
        Assert.Equal(mode, header.Mode);

        await Assert.ThrowsAsync<LiteClientException>(() => _client.GetBlockHeader(new()
        {
            Mode = BlockHeaderMode.None,
            Id = new() { Workchain = Workchain.Masterchain, Shard = 0, SeqNo = 0, FileHash = Hash.Zero, RootHash = Hash.Zero }
        }, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SendMessage()
    {
        Message message = new()
        {
            Info = new ExtInMsgInfo
            {
                Source = MsgAddress.None,
                Destination = new MsgAddressStd(_testAddress)
            }
        };

        await Assert.ThrowsAsync<LiteClientException>(() => _client.SendMessage(new SendMessage
        {
            Message = new(message)
        }, cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetAccountState()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        TL.AccountState accountState = await _client.GetAccountState(new GetAccountState
        {
            AccountId = new(_testAddress),
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, accountState.Id);
        Assert.IsType<AccountExist>(accountState.Account);

        accountState = await _client.GetAccountState(new GetAccountState
        {
            AccountId = new()
            {
                Workchain = 0,
                Address = info.StateRootHash
            },
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, accountState.Id);
        Assert.IsType<AccountNone>(accountState.Account);
    }

    [Fact]
    public async Task GetAccountStatePrunned()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        TL.AccountState accountState = await _client.GetAccountStatePruned(new()
        {
            AccountId = new(_testAddress),
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, accountState.Id);
        Assert.IsType<AccountExist>(accountState.Account);

        accountState = await _client.GetAccountStatePruned(new()
        {
            AccountId = new()
            {
                Workchain = 0,
                Address = info.StateRootHash
            },
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, accountState.Id);
        Assert.IsType<AccountNone>(accountState.Account);
    }

    [Fact]
    public async Task RunSmcMethod()
    {
        RunMethodMode mode =
            RunMethodMode.Result |
            RunMethodMode.ShardProof |
            RunMethodMode.StateProof |
            RunMethodMode.InitC7 |
            RunMethodMode.LibExtras;
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        RunMethodResult runMethodResult = await _client.RunSmcMethod(new()
        {
            Id = info.Last,
            Account = new(Address.FromString("EQBL2_3lMiyywU17g-or8N7v9hDmPCpttzBPE2isF2GTzpK4")),
            Method = "a2",
            Mode = mode,
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(mode, runMethodResult.Mode);
        Assert.Equal(info.Last, runMethodResult.Id);
        Assert.NotNull(runMethodResult.ShardProof);
        Assert.NotNull(runMethodResult.Proof);
        Assert.NotNull(runMethodResult.StateProof);
        Assert.NotNull(runMethodResult.InitC7);
        Assert.Equal(0, runMethodResult.LibExtras.Length);
        Assert.Equal(0, runMethodResult.ExitCode);
        Assert.NotNull(runMethodResult.Result);
        Assert.Equal(2, runMethodResult.Result.Count);
    }

    [Fact]
    public async Task GetShardInfo()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        ShardInfo shardInfo = await _client.GetShardInfo(new()
        {
            Id = info.Last,
            Workchain = 0,
            Shard = 2305843009213693952,
            Exact = false
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, shardInfo.Id);
    }

    [Fact]
    public async Task GetAllShardsInfo()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        AllShardsInfo allShardsInfo = await _client.GetAllShardsInfo(new()
        {
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, allShardsInfo.Id);
        Assert.NotEmpty(allShardsInfo.Data.Value);
    }

    [Fact]
    public async Task GetOneTransaction()
    {
        GetOneTransaction getOneTransaction = new()
        {
            Id = TestBlock,
            AccountId = new(_testAddress),
            Lt = _testIdent.Lt
        };
        TransactionInfo transactionInfo = await _client.GetOneTransaction(
            getOneTransaction,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(TestBlock, transactionInfo.Id);
        Assert.NotNull(transactionInfo.Transaction);

        transactionInfo = await _client.GetOneTransaction(
            getOneTransaction with { Lt = 1 },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(TestBlock, transactionInfo.Id);
        Assert.Null(transactionInfo.Transaction);
    }

    [Fact]
    public async Task GetTransactions()
    {
        GetTransactions getTransactions = new()
        {
            AccountId = new(_testAddress),
            Hash = _testIdent.Hash,
            Lt = _testIdent.Lt,
            Count = 2
        };
        TransactionList transactionList = await _client.GetTransactions(
            getTransactions,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.NotEmpty(transactionList.Ids);
        Assert.NotEqual(0, transactionList.Transactions.Length);

        transactionList = await _client.GetTransactions(
            getTransactions with { Count = 0 },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Empty(transactionList.Ids);
        Assert.Equal(0, transactionList.Transactions.Length);

        await Assert.ThrowsAsync<LiteClientException>(
            () => _client.GetTransactions(
                getTransactions with { Lt = 1 },
                cancellationToken: TestContext.Current.CancellationToken
            )
        );
    }

    [Fact]
    public async Task LookupBlock()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        BlockHeader header = await _client.GetBlockHeader(
            new() { Id = info.Last, Mode = BlockHeaderMode.None },
            cancellationToken: TestContext.Current.CancellationToken
        );
        LookupBlock lookupBlock = new()
        {
            Mode = LookupBlockMode.None,
            Id = info.Last,
            Lt = (long)header.HeaderProof.Data.Info.StartLt,
            UTime = (int)header.HeaderProof.Data.Info.GenUTime
        };
        BlockHeader lockedUpBlock = await _client.LookupBlock(
            lookupBlock,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, lockedUpBlock.Id);
        Assert.Equal(BlockHeaderMode.None, lockedUpBlock.Mode);

        lockedUpBlock = await _client.LookupBlock(
            lookupBlock with { Mode = LookupBlockMode.ByLt },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, lockedUpBlock.Id);
        Assert.Equal(BlockHeaderMode.None, lockedUpBlock.Mode);

        header = await _client.LookupBlock(
            lookupBlock with { Mode = LookupBlockMode.ByUTime },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, header.Id);
        Assert.Equal(BlockHeaderMode.None, header.Mode);
    }

    [Fact]
    public async Task LookupBlockWithProof()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        BlockHeader header = await _client.GetBlockHeader(
            new() { Id = info.Last, Mode = BlockHeaderMode.None },
            cancellationToken: TestContext.Current.CancellationToken
        );
        LookupBlockWithProof lookupBlock = new()
        {
            Mode = LookupBlockMode.None,
            McBlockId = info.Last,
            Id = info.Last,
            Lt = (long)header.HeaderProof.Data.Info.StartLt,
            UTime = (int)header.HeaderProof.Data.Info.GenUTime
        };
        LookupBlockResult lockedUpBlock = await _client.LookupBlockWithProof(
            lookupBlock,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, lockedUpBlock.Id);
        Assert.Equal(LookupBlockMode.None, lockedUpBlock.Mode);

        lockedUpBlock = await _client.LookupBlockWithProof(
            lookupBlock with { Mode = LookupBlockMode.ByLt },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, lockedUpBlock.Id);
        Assert.Equal(LookupBlockMode.ByLt, lockedUpBlock.Mode);

        lockedUpBlock = await _client.LookupBlockWithProof(
            lookupBlock with { Mode = LookupBlockMode.ByUTime },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(info.Last, lockedUpBlock.Id);
        Assert.Equal(LookupBlockMode.ByUTime, lockedUpBlock.Mode);
    }

    [Fact]
    public async Task GetConfigAll()
    {
        ConfigInfoMode mode = ConfigInfoMode.None;
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        BlockchainConfig config = await _client.GetConfigAll(new GetConfigAll
        {
            Mode = mode,
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(config.ConfigAddress);
        Assert.NotNull(config.ElectorAddress);
    }

    [Fact]
    public async Task GetConfigParams()
    {
        ConfigInfoMode mode = ConfigInfoMode.None;
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        BlockchainConfig config = await _client.GetConfigParams(new GetConfigParams
        {
            Mode = mode,
            Id = info.Last,
            ParamList = [1, 4]
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(config.ConfigAddress);
        Assert.NotNull(config.ElectorAddress);
        Assert.Null(config.FeeCollectorAddress);
        Assert.NotNull(config.DnsRootAddress);

        config = await _client.GetConfigParams(new()
        {
            Mode = ConfigInfoMode.None,
            Id = info.Last,
            ParamList = []
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotNull(config.ConfigAddress);
        Assert.Null(config.ElectorAddress);
        Assert.Null(config.FeeCollectorAddress);
        Assert.Null(config.DnsRootAddress);
    }

    [Fact]
    public async Task GetLibraries()
    {
        LibraryResult libraryResult = await _client.GetLibraries(new()
        {
            LibraryList = [Hash.Zero]
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(libraryResult.Result);

        libraryResult = await _client.GetLibraries(new()
        {
            LibraryList = [Hash.FromHex("6305a8061c856c2ccf05dcb0df5815c71475870567cab5f049e340bcf59251f3")]
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Single(libraryResult.Result);
    }

    [Fact]
    public async Task GetLibrariesWithProof()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        LibraryResultWithProof libraryResultWithProof = await _client.GetLibrariesWithProof(new()
        {
            Id = info.Last,
            Mode = LibraryWithProofMode.None,
            LibraryList = [Hash.Zero]
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, libraryResultWithProof.Id);
        Assert.Equal(LibraryWithProofMode.None, libraryResultWithProof.Mode);
        Assert.Empty(libraryResultWithProof.Result);
        Assert.NotNull(libraryResultWithProof.StateProof);
        Assert.NotNull(libraryResultWithProof.DataProof);

        libraryResultWithProof = await _client.GetLibrariesWithProof(new()
        {
            Id = info.Last,
            Mode = LibraryWithProofMode.None,
            LibraryList =
            [
                Hash.FromHex("6305a8061c856c2ccf05dcb0df5815c71475870567cab5f049e340bcf59251f3")
            ]
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, libraryResultWithProof.Id);
        Assert.Equal(LibraryWithProofMode.None, libraryResultWithProof.Mode);
        Assert.Single(libraryResultWithProof.Result);
        Assert.NotNull(libraryResultWithProof.StateProof);
        Assert.NotNull(libraryResultWithProof.DataProof);
    }

    [Fact]
    public async Task GetShardBlockProof()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        ShardBlockProof shardBlockProof = await _client.GetShardBlockProof(new()
        {
            Id = info.Last
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(info.Last, shardBlockProof.MasterchainId);
        Assert.Empty(shardBlockProof.Links);

        shardBlockProof = await _client.GetShardBlockProof(new()
        {
            Id = TestBlock
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEmpty(shardBlockProof.Links);
        Assert.Equal(TestBlock, shardBlockProof.Links[0].Id);
    }

    [Fact]
    public async Task GetOutMsgQueueSizes()
    {
        OutMsgQueueSizes sizes = await _client.GetOutMsgQueueSizes(
            new() { Mode = OutMsgQueueSizesMode.None },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.NotEqual(0, sizes.ExtMsgQueueSizeLimit);
        Assert.NotEmpty(sizes.Shards);

        TonNodeBlockIdExt blockId = sizes.Shards[0].Id;

        sizes = await _client.GetOutMsgQueueSizes(new()
        {
            Mode = OutMsgQueueSizesMode.Mode0,
            Workchain = blockId.Workchain,
            Shard = blockId.Shard
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEqual(0, sizes.ExtMsgQueueSizeLimit);
        Assert.Single(sizes.Shards);
    }

    [Fact]
    public async Task GetBlockOutMsgQueueSize()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        BlockOutMsgQueueSize sizes = await _client.GetBlockOutMsgQueueSize(new()
        {
            Id = info.Last,
            Mode = BlockOutMsgQueueSizeMode.None
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BlockOutMsgQueueSizeMode.None, sizes.Mode);
        Assert.Equal(info.Last, sizes.Id);
        Assert.Equal(0, sizes.Size);
        Assert.Null(sizes.Proof);

        sizes = await _client.GetBlockOutMsgQueueSize(new()
        {
            Id = info.Last,
            Mode = BlockOutMsgQueueSizeMode.WantProof
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BlockOutMsgQueueSizeMode.WantProof, sizes.Mode);
        Assert.Equal(info.Last, sizes.Id);
        Assert.Equal(0, sizes.Size);
        Assert.NotNull(sizes.Proof);
    }

    [Fact]
    public async Task GetDispatchQueueInfo()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo(cancellationToken: TestContext.Current.CancellationToken);
        DispatchQueueInfo dispatchQueueInfo = await _client.GetDispatchQueueInfo(new()
        {
            Id = info.Last,
            Mode = DispatchQueueInfoMode.None,
            MaxAccounts = 100
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(DispatchQueueInfoMode.None, dispatchQueueInfo.Mode);
        Assert.Equal(info.Last, dispatchQueueInfo.Id);
        Assert.Empty(dispatchQueueInfo.Queues);
        Assert.True(dispatchQueueInfo.Complete);
        Assert.Null(dispatchQueueInfo.Proof);

        dispatchQueueInfo = await _client.GetDispatchQueueInfo(new()
        {
            Id = info.Last,
            Mode = DispatchQueueInfoMode.WantProof,
            MaxAccounts = 100
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(DispatchQueueInfoMode.WantProof, dispatchQueueInfo.Mode);
        Assert.Equal(info.Last, dispatchQueueInfo.Id);
        Assert.Empty(dispatchQueueInfo.Queues);
        Assert.True(dispatchQueueInfo.Complete);
        Assert.NotNull(dispatchQueueInfo.Proof);

        dispatchQueueInfo = await _client.GetDispatchQueueInfo(new()
        {
            Id = info.Last,
            Mode = DispatchQueueInfoMode.AfterAddress,
            AfterAddress = Hash.Zero,
            MaxAccounts = 100
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(DispatchQueueInfoMode.AfterAddress, dispatchQueueInfo.Mode);
        Assert.Equal(info.Last, dispatchQueueInfo.Id);
        Assert.Empty(dispatchQueueInfo.Queues);
        Assert.True(dispatchQueueInfo.Complete);
        Assert.Null(dispatchQueueInfo.Proof);
    }

    [Fact]
    public async Task GetDispatchQueueMessages()
    {
        DispatchQueueMessages queueMessages = await _client.GetDispatchQueueMessages(new()
        {
            Id = TestBlock,
            Mode = DispatchQueueMessagesMode.None,
            MaxMessages = 10,
            Address = Hash.Zero,
            AfterLt = 0
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(DispatchQueueMessagesMode.None, queueMessages.Mode);
        Assert.Equal(TestBlock, queueMessages.Id);
        Assert.Empty(queueMessages.Messages);
        Assert.Null(queueMessages.Proof);

        queueMessages = await _client.GetDispatchQueueMessages(new()
        {
            Id = TestBlock,
            Mode = DispatchQueueMessagesMode.WantProof,
            MaxMessages = 10,
            Address = Hash.Zero,
            AfterLt = 0
        }, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(DispatchQueueMessagesMode.WantProof, queueMessages.Mode);
        Assert.Equal(TestBlock, queueMessages.Id);
        Assert.Empty(queueMessages.Messages);
        Assert.NotNull(queueMessages.Proof);
    }

    /*[Fact]
    public async Task WaitMasterchainSeqno()
    {
        MasterchainInfo info = await _client.GetMasterchainInfo();
        await _client.WaitMasterchainSeqno(info.Last.SeqNo + 1, TimeSpan.FromSeconds(10));

        await Assert.ThrowsAsync<LiteClientException>(() =>
            _client.WaitMasterchainSeqno(info.Last.SeqNo + 2, TimeSpan.FromMilliseconds(10))
        );
    }*/
    protected static void AssertZeroState(IMasterchainInfo info)
    {
        TonNodeBlockIdExt zeroState = Config.ValidatorConfig.ZeroState;

        Assert.Equal(zeroState.Workchain, info.Last.Workchain);
        Assert.Equal(zeroState.Shard, info.Last.Shard);
        Assert.NotEqual(0U, info.Last.SeqNo);
        Assert.NotEqual(info.Last.RootHash, Hash.Zero);
        Assert.NotEqual(info.Last.FileHash, Hash.Zero);

        Assert.NotEqual(info.StateRootHash, Hash.Zero);

        Assert.Equal(zeroState.Workchain, info.Init.Workchain);
        Assert.Equal(zeroState.RootHash, info.Init.RootHash);
        Assert.Equal(zeroState.FileHash, info.Init.FileHash);
    }
    public ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);

        return ValueTask.CompletedTask;
    }
}