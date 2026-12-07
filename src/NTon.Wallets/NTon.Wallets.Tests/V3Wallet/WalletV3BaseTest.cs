using Moq;
using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Shard;
using NTon.Wallets.V3;
using NTon.Wallets.V3.TLB;

namespace NTon.Wallets.Tests.V3Wallet;

public abstract class WalletV3BaseTest<TWallet> : BaseWalletTest
    where TWallet : WalletV3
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

        SimpleTransfer simpleTransfer = body.Data;
        Assert.Single(simpleTransfer.Transfers);
        Assert.Equal(_walletId, simpleTransfer.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= simpleTransfer.ValidUntil);
        Assert.Equal(_seqNo, simpleTransfer.SeqNo);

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

        SimpleTransfer simpleTransfer = body.Data;
        Assert.Equal(walletTransfers.Length, simpleTransfer.Transfers.Count);
        Assert.Equal(_walletId, simpleTransfer.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= simpleTransfer.ValidUntil);
        Assert.Equal(_seqNo, simpleTransfer.SeqNo);

        for (int i = 0; i < walletTransfers.Length; i++)
        {
            SimpleTransfer.Transfer transfer = simpleTransfer.Transfers[i];
            WalletTransfer walletTransfer = walletTransfers[i];

            Assert.Equal(walletTransfer.Mode, transfer.Mode);
            Assert.True(transfer.Data.Info.CreatedAt >= now);
        }
    }

    [Fact]
    public async Task OverflowTransfer()
    {
        TWallet wallet = await InitWallet();
        WalletTransfer[] walletTransfers = new WalletTransfer[wallet.MaxMultipleTransfers + 1];

        await Assert.ThrowsAsync<ArgumentException>(
            () => wallet.Transfer(walletTransfers, TestContext.Current.CancellationToken)
        );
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

        SimpleTransfer simpleTransfer = body.Data;
        Assert.Single(simpleTransfer.Transfers);
        Assert.Equal(_walletId, simpleTransfer.WalletId);
        Assert.True(now + wallet.ValidTimeoutSeconds <= simpleTransfer.ValidUntil);
        Assert.Equal(0U, simpleTransfer.SeqNo);

        SimpleTransfer.Transfer transfer = simpleTransfer.Transfers[0];
        Assert.Equal(walletTransfer.Mode, transfer.Mode);
        Assert.True(transfer.Data.Info.CreatedAt >= now);
    }

    [Fact]
    public async Task Deploy()
    {
        SetupInactive();

        TWallet wallet = await InitWallet();
        Message message = await wallet.Deploy(TestContext.Current.CancellationToken);
        ExternalInMsgBody body = AssertMessage<ExternalInMsgBody>(message, Grams.Zero, wallet.DeployStateInit);

        Assert.Equal(0U, wallet.SeqNo);
        Assert.True(body.Verify(KeyPair.PublicKey.Span));

        SimpleTransfer simpleTransfer = body.Data;
        Assert.Empty(simpleTransfer.Transfers);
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