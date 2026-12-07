using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Base.TLB.Stack;
using NTon.Wallets.V4;
using NTon.Wallets.V4.TLB;

namespace NTon.Wallets.Tests.V4Wallet;

public abstract class WalletV4BaseTest<TWallet> : BaseWalletTest
    where TWallet : WalletV4
{
    protected Func<WalletCreationOptions, CancellationToken, Task<TWallet>> InitFunc { get; init; } = null!;

    private readonly uint _walletId = 123;
    private readonly uint _seqNo = 100;

    [Fact]
    public async Task InitActive()
    {
        SetupActive();

        TWallet wallet = await InitWallet();

        Assert.Equal(_walletId, wallet.WalletId);
        Assert.Equal(_seqNo, wallet.SeqNo);
        Assert.False(wallet.NeedToDeploy);
        Assert.NotNull(wallet.DeployStateInit);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => wallet.Deploy(Any.Empty, TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task SingleTransfer()
    {
        SetupActive();

        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        WalletTransfer walletTransfer = new(Destination);
        TWallet wallet = await InitWallet();
        Message message = await wallet.Transfer(walletTransfer, TestContext.Current.CancellationToken);
        ExternalInMsgBody body = AssertMessage<ExternalInMsgBody>(message);

        Assert.Equal(_seqNo + 1, wallet.SeqNo);
        Assert.True(body.Verify(KeyPair.PublicKey.Span));

        MsgInner msgInner = body.Data;
        Assert.Equal(_walletId, msgInner.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= msgInner.ValidUntil);
        Assert.Equal(_seqNo, msgInner.SeqNo);

        SimpleTransfer simpleTransfer = Assert.IsType<SimpleTransfer>(msgInner.Operation);
        SimpleTransfer.Transfer transfer = simpleTransfer.Transfers[0];
        Assert.Equal(walletTransfer.Mode, transfer.Mode);
        Assert.True(transfer.Data.Info.CreatedAt >= now);
    }

    [Fact]
    public async Task MultipleTransfer()
    {
        SetupActive();

        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        WalletTransfer[] walletTransfers = [new(Destination), new(Destination)];
        TWallet wallet = await InitWallet();
        Message message = await wallet.Transfer(walletTransfers, TestContext.Current.CancellationToken);
        ExternalInMsgBody body = AssertMessage<ExternalInMsgBody>(message);

        Assert.Equal(_seqNo + 1, wallet.SeqNo);
        Assert.True(body.Verify(KeyPair.PublicKey.Span));

        MsgInner msgInner = body.Data;
        Assert.Equal(_walletId, msgInner.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= msgInner.ValidUntil);
        Assert.Equal(_seqNo, msgInner.SeqNo);
        SimpleTransfer simpleTransfer = Assert.IsType<SimpleTransfer>(msgInner.Operation);

        for (int i = 0; i < walletTransfers.Length; i++)
        {
            SimpleTransfer.Transfer transfer = simpleTransfer.Transfers[i];
            WalletTransfer walletTransfer = walletTransfers[i];

            Assert.Equal(walletTransfer.Mode, transfer.Mode);
            Assert.True(transfer.Data.Info.CreatedAt >= now);
        }
    }

    [Fact]
    public async Task TransferWithDeploy()
    {
        SetupInactive();

        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        TWallet wallet = await InitWallet();
        WalletTransfer walletTransfer = new(Destination);
        Message message = await wallet.Transfer(walletTransfer, TestContext.Current.CancellationToken);
        ExternalInMsgBody body = AssertMessage<ExternalInMsgBody>(message, Grams.Zero, wallet.DeployStateInit);

        Assert.Equal(1U, wallet.SeqNo);
        Assert.True(body.Verify(KeyPair.PublicKey.Span));

        MsgInner msgInner = body.Data;
        Assert.Equal(_walletId, msgInner.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= msgInner.ValidUntil);
        Assert.Equal(0U, msgInner.SeqNo);

        SimpleTransfer simpleTransfer = Assert.IsType<SimpleTransfer>(msgInner.Operation);
        SimpleTransfer.Transfer transfer = simpleTransfer.Transfers[0];
        Assert.Equal(walletTransfer.Mode, transfer.Mode);
        Assert.True(transfer.Data.Info.CreatedAt >= now);
    }

    [Fact]
    public async Task Deploy()
    {
        SetupInactive();

        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        TWallet wallet = await InitWallet();
        Message message = await wallet.Deploy(TestContext.Current.CancellationToken);
        ExternalInMsgBody body = AssertMessage<ExternalInMsgBody>(message, Grams.Zero, wallet.DeployStateInit);

        Assert.Equal(0U, wallet.SeqNo);
        Assert.True(body.Verify(KeyPair.PublicKey.Span));

        MsgInner msgInner = body.Data;
        Assert.Equal(_walletId, msgInner.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= msgInner.ValidUntil);
        Assert.Equal(0U, msgInner.SeqNo);

        SimpleTransfer simpleTransfer = Assert.IsType<SimpleTransfer>(msgInner.Operation);
        Assert.Empty(simpleTransfer.Transfers);
    }

    [Fact]
    public async Task GetSubWalletId()
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(IWallet.DefaultId);

        SetupRunSmcMethod(writer.EndStack());
        SetupActive();

        TWallet wallet = await InitWallet();
        uint data = await wallet.GetSubWalletId(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_subwallet_id");
        Client.VerifyNoOtherCalls();

        Assert.Equal(IWallet.DefaultId, data);
    }

    [Fact]
    public async Task IsPluginInstalled()
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreBool(true);

        SetupRunSmcMethod(writer.EndStack());
        SetupActive();

        PluginAddress result = new(Destination);
        TWallet wallet = await InitWallet();
        bool data = await wallet.IsPluginInstalled(result, TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("is_plugin_installed", result.ToVmStack());
        Client.VerifyNoOtherCalls();

        Assert.True(data);
    }

    [Fact]
    public async Task GetPluginListEmpty()
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreStackValue(VmValueNull.Instance);

        SetupRunSmcMethod(writer.EndStack());
        SetupActive();

        IReadOnlyList<PluginAddress> result = [];
        TWallet wallet = await InitWallet();
        IReadOnlyList<PluginAddress> data = await wallet.GetPluginList(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_plugin_list");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }

    [Fact]
    public async Task GetPluginListNotEmpty()
    {
        IReadOnlyList<PluginAddress> result = [new(Destination)];
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreStackValue(new VmValueTuple([result[0].ToVmStackTuple().CloneReverse()]));

        SetupRunSmcMethod(writer.EndStack());
        SetupActive();

        TWallet wallet = await InitWallet();
        IReadOnlyList<PluginAddress> data = await wallet.GetPluginList(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_plugin_list");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }
    protected async Task<TWallet> InitWallet()
    {
        TWallet wallet = await InitFunc(new()
        {
            Client = Client.Object,
            KeyPair = KeyPair,
            WalletId = _walletId
        }, CancellationToken.None).ConfigureAwait(false);
        Wallet = wallet;

        Client.Verify(x => x.GetShardAccount(wallet.Address, It.IsAny<CancellationToken>()));

        return wallet;
    }
    protected void SetupActive()
    {
        Client
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount
            {
                Account = new AccountExist
                {
                    Addr = null!,
                    StorageStat = null!,
                    Storage = new()
                    {
                        Balance = new CurrencyCollection { Grams = Grams.One },
                        State = new AccountActive
                        {
                            StateInit = new()
                            {
                                Data = new WalletStorage
                                {
                                    PublicKey = new(KeyPair.PublicKey),
                                    SeqNo = _seqNo,
                                    WalletId = _walletId
                                }.ToCell()
                            }
                        }
                    }
                }
            });
    }
    protected void SetupInactive()
    {
        Client
            .Setup(x => x.GetShardAccount(It.IsAny<IAddress>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ShardAccount
            {
                Account = new AccountExist
                {
                    Addr = null!,
                    StorageStat = null!,
                    Storage = new()
                    {
                        Balance = new CurrencyCollection { Grams = Grams.One },
                        State = new AccountUninit()
                    }
                }
            });
    }
}